import {
   ChangeDetectionStrategy,
   Component,
   computed,
   effect,
   ElementRef,
   inject,
   OnDestroy,
   signal,
   viewChild
} from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';

import { firstValueFrom, Subject, takeUntil } from 'rxjs';

import { DealApi } from '@meracq/apis';
import { GetDealStatusDto, GetWorkspaceDealDto } from '@meracq/common/dtos';
import {
   DealPermissions,
   DealProgresses,
   dealProgressLabels,
   DealStatusses,
   MessageTypes,
   OrganizationCompanyRoles
} from '@meracq/common/enums';
import { handleWheelScroll } from '@meracq/common/utils';
import { Deal, DealAccess, DealStatus } from '@meracq/models';
import { State } from '@meracq/state';

@Component({
   selector: 'meracq-transaction-workspace-deal',
   standalone: false,
   templateUrl: './transaction-workspace-deal.page.html',
   styleUrl: './transaction-workspace-deal.page.less',
   changeDetection: ChangeDetectionStrategy.OnPush
})
export class TransactionWorkspaceDealPage implements OnDestroy {
   public readonly deal = signal<Deal>(null);
   public readonly dealAccess = signal<DealAccess>(null);
   public readonly dealMenuOpen = signal<boolean>(false);
   public readonly activeTab = signal<string>('overview');
   public readonly tabsContainerIsLeft = signal<boolean>(false);
   public readonly tabsContainerIsRight = signal<boolean>(false);
   public readonly editDealModalOpen = signal(false);
   public readonly loading = signal(false);
   public readonly canEdit = computed(() => this.deal().dealStatus.id == DealStatusses.Active);

   public readonly tabsContainerRef = viewChild<ElementRef>('tabsContainer');

   public readonly organizationId: number;
   public readonly toggleMenu: Record<string, string>;
   public readonly tabs: {
      id: string;
      title: string;
      dealPermission: DealPermissions;
      blockedUntil?: DealProgresses;
   }[];
   public readonly DealStatusses = DealStatusses;
   public readonly DealProgresses = DealProgresses;
   public readonly DealPermissions = DealPermissions;
   public readonly OrganizationCompanyRoles = OrganizationCompanyRoles;
   public readonly MessageTypes = MessageTypes;
   public readonly dealProgressLabels = dealProgressLabels;

   private readonly unsubscribe: Subject<void>;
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

      this.unsubscribe = new Subject();
      this.resizeObserver = new ResizeObserver(() => {
         this.calculateTabsContainerLeftRight();
      });

      this.route.paramMap.pipe(takeUntil(this.unsubscribe)).subscribe((params) => {
         this.loadDeal(parseInt(params.get('dealId')));
      });

      effect(() => {
         if (this.tabsContainerRef() != null) {
            this.resizeObserver.observe(this.tabsContainerRef().nativeElement);
         }
      });
   }

   public ngOnDestroy(): void {
      this.resizeObserver.disconnect();
      this.unsubscribe.next();
      this.unsubscribe.complete();
   }

   public async loadDeal(dealId: number): Promise<void> {
      const response = await firstValueFrom(this.dealApi.getWorkspaceSpace(this.organizationId, dealId));

      if (!response.success) {
         this.state.siteMessage.value = {
            text: 'Failed to load deal. Returning to transaction workspace',
            type: MessageTypes.Danger
         };

         this.router.navigate(['..'], { relativeTo: this.route });
         return;
      }

      const dealData = response.data as GetWorkspaceDealDto;
      const deal = new Deal(dealData);
      const dealAccess = new DealAccess({
         ...dealData,
         organizationRole: this.state.activeOrganization.value.organizationRole
      });

      this.state.siteTitle.value = deal.name;
      this.dealAccess.set(dealAccess);
      this.deal.set(deal);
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
      this.discontinueDeal();
      this.dealMenuOpen.set(false);
   }

   public handleArchiveDealClick(): void {
      this.archiveDeal();
      this.dealMenuOpen.set(false);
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

   public handleDealChange(deal: Deal): void {
      this.deal.set(deal);
      this.state.siteTitle.value = deal.name;
   }

   private calculateTabsContainerLeftRight(): void {
      setTimeout(() => {
         const element = this.tabsContainerRef().nativeElement as HTMLElement;
         this.tabsContainerIsLeft.set(element.scrollLeft < 5);
         this.tabsContainerIsRight.set(element.scrollLeft + element.clientWidth >= element.scrollWidth - 5);
      }, 250);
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

         this.state.siteMessage.value = { text: 'Deal has been paused. Editting disabled', type: MessageTypes.Warning };
         const dealStatus = new DealStatus(response.data as GetDealStatusDto);

         this.deal.update((prev) => new Deal({ ...prev, dealStatus }));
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
         this.deal.update((prev) => new Deal({ ...prev, dealStatus }));
         this.state.siteMessage.value = { text: 'Deal has been resumed. Editting enabled', type: MessageTypes.Success };
      } finally {
         this.loading.set(false);
      }
   }

   private async discontinueDeal(): Promise<void> {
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
         this.deal.update((prev) => new Deal({ ...prev, dealStatus }));
      } finally {
         this.loading.set(false);
      }
   }

   private async archiveDeal(): Promise<void> {
      if (this.loading()) {
         return;
      }

      try {
         this.loading.set(true);
         const response = await firstValueFrom(this.dealApi.archiveDeal(this.organizationId, this.deal().id));

         if (!response.success) {
            return;
         }

         const dealStatus = new DealStatus(response.data as GetDealStatusDto);
         this.deal.update((prev) => new Deal({ ...prev, dealStatus }));
      } finally {
         this.loading.set(false);
      }
   }
}
