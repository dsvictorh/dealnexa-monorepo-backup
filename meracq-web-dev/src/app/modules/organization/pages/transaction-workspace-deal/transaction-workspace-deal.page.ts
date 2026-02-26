import {
   ChangeDetectionStrategy,
   Component,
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
import { GetWorkspaceDealDto } from '@meracq/common/dtos';
import { DealProgresses, dealProgressLabels, DealStatusses, MessageTypes } from '@meracq/common/enums';
import { handleWheelScroll } from '@meracq/common/utils';
import { Deal } from '@meracq/models';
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
   public readonly dealPermissions = signal<number[]>([]);
   public readonly dealMenuOpen = signal<boolean>(false);
   public readonly activeTab = signal<string>('overview');
   public readonly tabsContainerIsLeft = signal<boolean>(false);
   public readonly tabsContainerIsRight = signal<boolean>(false);

   public readonly tabsContainerRef = viewChild<ElementRef>('tabsContainer');

   public readonly organizationId: number;
   public readonly toggleMenu: Record<string, string>;
   public readonly tabs: { id: string; title: string; blockedUntil?: DealProgresses }[];
   public readonly DealStatusses = DealStatusses;
   public readonly DealProgresses = DealProgresses;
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
            title: 'Overview'
         },
         {
            id: 'approvals',
            title: 'Approvals'
         },
         {
            id: 'dilligence',
            title: 'Due Dilligence',
            blockedUntil: DealProgresses.LOIExclusivity
         },
         {
            id: 'documents',
            title: 'Documents'
         },
         {
            id: 'financial',
            title: 'Financials'
         },
         {
            id: 'communication',
            title: 'Communication'
         },
         {
            id: 'postclose',
            title: 'Post-Close Integration',
            blockedUntil: DealProgresses.PostCloseIntegration
         },
         {
            id: 'stakeholders',
            title: 'Stakeholders',
            blockedUntil: DealProgresses.LOIExclusivity
         },
         {
            id: 'members',
            title: 'Members'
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

      this.state.siteTitle.value = deal.name;
      this.deal.set(deal);
      this.dealPermissions.set(dealData.dealPermissions);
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
}
