import {
   ChangeDetectionStrategy,
   Component,
   computed,
   effect,
   ElementRef,
   inject,
   input,
   OnDestroy,
   output,
   signal,
   viewChild
} from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';

import { firstValueFrom } from 'rxjs';

import { DealApi } from '@meracq/apis';
import { Deals } from '@meracq/common/constants';
import { GetDealStatusDto } from '@meracq/common/dtos';
import {
   DealPermissions,
   DealProgresses,
   dealProgressLabels,
   DealStatuses,
   MessageTypes,
   OrganizationCompanyRoles
} from '@meracq/common/enums';
import { handleWheelScroll } from '@meracq/common/utils';
import { Deal, DealAccess, DealStatus } from '@meracq/models';
import { State } from '@meracq/state';

@Component({
   selector: 'meracq-transaction-workspace-deal-header',
   standalone: false,
   templateUrl: './transaction-workspace-deal-header.component.html',
   styleUrl: './transaction-workspace-deal-header.component.less',
   changeDetection: ChangeDetectionStrategy.OnPush
})
export class TransactionWorkspaceDealHeaderComponent implements OnDestroy {
   public readonly deal = input.required<Deal>();
   public readonly dealAccess = input.required<DealAccess>();
   public readonly activeTab = input.required<string>();
   public readonly dealFinished = input.required<boolean>();
   public readonly dealChange = output<Deal>();
   public readonly activeTabChange = output<string>();

   public readonly dealMenuOpen = signal<boolean>(false);
   public readonly tabsContainerIsLeft = signal<boolean>(false);
   public readonly tabsContainerIsRight = signal<boolean>(false);
   public readonly editDealModalOpen = signal(false);
   public readonly discontinueDealConfirm = signal('');
   public readonly discontinueDealModalOpen = signal(false);
   public readonly archiveDealConfirm = signal('');
   public readonly archiveDealModalOpen = signal(false);
   public readonly loading = signal(false);
   public readonly canUpdate = computed(
      () => !this.dealFinished() && !Deals.NonUpdateStatuses.includes(this.deal().dealStatus.id)
   );
   public readonly canPauseResume = computed(
      () => !this.dealFinished() && !Deals.NonPauseResumeStatuses.includes(this.deal().dealStatus.id)
   );
   public readonly canDiscontinue = computed(
      () => !this.dealFinished() && !Deals.NonDiscontinueStatuses.includes(this.deal().dealStatus.id)
   );
   public readonly canArchive = computed(
      () => this.dealFinished() || !Deals.NonArchiveStatuses.includes(this.deal().dealStatus.id)
   );

   public readonly tabsContainerRef = viewChild<ElementRef>('tabsContainer');

   public readonly organizationId: number;
   public readonly toggleMenu: Record<string, string>;
   public readonly tabs: {
      id: string;
      title: string;
      dealPermission: DealPermissions;
      blockedUntil?: DealProgresses;
   }[];
   public readonly DealStatuses = DealStatuses;
   public readonly DealProgresses = DealProgresses;
   public readonly DealPermissions = DealPermissions;
   public readonly OrganizationCompanyRoles = OrganizationCompanyRoles;
   public readonly MessageTypes = MessageTypes;
   public readonly dealProgressLabels = dealProgressLabels;

   private readonly resizeObserver: ResizeObserver;

   private readonly route = inject(ActivatedRoute);
   private readonly router = inject(Router);
   private readonly state = inject(State);
   private readonly dealApi = inject(DealApi);
   public constructor() {
      this.organizationId = this.state.activeOrganization.value.id;
      this.toggleMenu = {
         true: 'keyboard_arrow_up',
         false: 'keyboard_arrow_down'
      };

      this.tabs = [
         {
            id: 'overview',
            title: 'Overview',
            dealPermission: DealPermissions.OverviewView
         },
         {
            id: 'approvals',
            title: 'Approvals',
            dealPermission: DealPermissions.ApprovalsView
         },
         {
            id: 'dilligence',
            title: 'Due Dilligence',
            dealPermission: DealPermissions.DueDiligenceView,
            blockedUntil: DealProgresses.LOIExclusivity
         },
         {
            id: 'documents',
            title: 'Documents',
            dealPermission: DealPermissions.DocumentsView
         },
         {
            id: 'financial',
            title: 'Financials',
            dealPermission: DealPermissions.FinancialView
         },
         {
            id: 'communication',
            title: 'Communication',
            dealPermission: DealPermissions.CommunicationView
         },
         {
            id: 'postclose',
            title: 'Post-Close Integration',
            blockedUntil: DealProgresses.PostCloseIntegration,
            dealPermission: DealPermissions.PostCloseView
         },
         {
            id: 'stakeholders',
            title: 'Stakeholders',
            dealPermission: DealPermissions.None,
            blockedUntil: DealProgresses.LOIExclusivity
         },
         {
            id: 'members',
            title: 'Members',
            dealPermission: DealPermissions.None
         }
      ];

      this.resizeObserver = new ResizeObserver(() => {
         this.calculateTabsContainerLeftRight();
      });

      effect(() => {
         if (this.tabsContainerRef() != null) {
            this.resizeObserver.observe(this.tabsContainerRef().nativeElement);
         }
      });
   }

   public ngOnDestroy(): void {
      this.resizeObserver.disconnect();
   }

   public handleEditDealClick(): void {
      this.editDealModalOpen.set(true);
      this.dealMenuOpen.set(false);
   }

   public handlePauseDealClick(): void {
      this.pauseDeal();
      this.dealMenuOpen.set(false);
   }

   public handleResumeDealClick(): void {
      this.resumeDeal();
      this.dealMenuOpen.set(false);
   }

   public handleMarkDiscontinuedClick(): void {
      this.discontinueDealModalOpen.set(true);
      this.dealMenuOpen.set(false);
   }

   public handleArchiveDealClick(): void {
      this.archiveDealModalOpen.set(true);
      this.dealMenuOpen.set(false);
   }

   public handleDealChange(deal: Deal): void {
      this.dealChange.emit(deal);
      this.state.siteTitle.value = deal.name;
   }

   public handleWheelScroll(e: WheelEvent): void {
      handleWheelScroll(e);
      this.calculateTabsContainerLeftRight();
   }

   public handleTabArrowsClick(direction: number): void {
      const element = this.tabsContainerRef().nativeElement as HTMLElement;
      const scroll = element.clientWidth * direction;
      element.scrollLeft += scroll;
      this.calculateTabsContainerLeftRight();
   }

   private calculateTabsContainerLeftRight(): void {
      setTimeout(() => {
         const element = this.tabsContainerRef().nativeElement as HTMLElement;
         this.tabsContainerIsLeft.set(element.scrollLeft < 5);
         this.tabsContainerIsRight.set(element.scrollLeft + element.clientWidth >= element.scrollWidth - 5);
      }, 250);
   }

   public async discontinueDeal(): Promise<void> {
      if (this.loading()) {
         return;
      }

      try {
         this.loading.set(true);
         const response = await firstValueFrom(this.dealApi.discontinueDeal(this.organizationId, this.deal().id));

         if (!response.success) {
            return;
         }

         const dealStatus = new DealStatus(response.data as GetDealStatusDto);
         this.dealChange.emit(new Deal({ ...this.deal(), dealStatus }));
         this.discontinueDealModalOpen.set(false);
         this.state.siteMessage.value = {
            text: 'Deal has been discontinued. Users can still see all information, archive this deal to remove it from the pipeline',
            type: MessageTypes.Info
         };
      } finally {
         this.loading.set(false);
      }
   }

   public async archiveDeal(): Promise<void> {
      if (this.loading()) {
         return;
      }

      try {
         this.loading.set(true);
         const response = await firstValueFrom(this.dealApi.archiveDeal(this.organizationId, this.deal().id));

         if (!response.success) {
            return;
         }

         this.router.navigate(['..'], { relativeTo: this.route });
         this.state.siteMessage.value = {
            text: 'Deal has been archived. Returning to transaction workspace...',
            type: MessageTypes.Success
         };
      } finally {
         this.loading.set(false);
      }
   }

   private async pauseDeal(): Promise<void> {
      if (this.loading()) {
         return;
      }

      try {
         this.loading.set(true);
         const response = await firstValueFrom(this.dealApi.pauseDeal(this.organizationId, this.deal().id));

         if (!response.success) {
            return;
         }

         const dealStatus = new DealStatus(response.data as GetDealStatusDto);
         this.dealChange.emit(new Deal({ ...this.deal(), dealStatus }));
         this.state.siteMessage.value = { text: 'Deal has been paused. Editting disabled', type: MessageTypes.Warning };
      } finally {
         this.loading.set(false);
      }
   }

   private async resumeDeal(): Promise<void> {
      if (this.loading()) {
         return;
      }

      try {
         this.loading.set(true);
         const response = await firstValueFrom(this.dealApi.resumeDeal(this.organizationId, this.deal().id));

         if (!response.success) {
            return;
         }

         const dealStatus = new DealStatus(response.data as GetDealStatusDto);
         this.dealChange.emit(new Deal({ ...this.deal(), dealStatus }));
         this.state.siteMessage.value = { text: 'Deal has been resumed. Editting enabled', type: MessageTypes.Success };
      } finally {
         this.loading.set(false);
      }
   }
}
