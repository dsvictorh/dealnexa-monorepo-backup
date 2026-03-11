import { ChangeDetectionStrategy, Component, computed, inject, OnDestroy, signal } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';

import { firstValueFrom, Subject, takeUntil } from 'rxjs';

import { DealApi } from '@meracq/apis';
import { Deals } from '@meracq/common/constants';
import { GetWorkspaceDealDto } from '@meracq/common/dtos';
import { dealProgressOptions, DealStatuses, MessageTypes, OrganizationCompanyRoles } from '@meracq/common/enums';
import { Deal, DealAccess } from '@meracq/models';
import { State } from '@meracq/state';

@Component({
   selector: 'meracq-transaction-workspace-deal',
   standalone: false,
   templateUrl: './transaction-workspace-deal.page.html',
   styleUrl: './transaction-workspace-deal.page.less',
   changeDetection: ChangeDetectionStrategy.OnPush,
   host: {
      '[class.discontinued]': 'this.deal()?.dealStatus.id == DealStatuses.Discontinued'
   }
})
export class TransactionWorkspaceDealPage implements OnDestroy {
   public readonly deal = signal<Deal>(null);
   public readonly dealAccess = signal<DealAccess>(null);
   public readonly dealMenuOpen = signal<boolean>(false);
   public readonly activeTab = signal<string>('overview');
   public readonly dealEditable = computed(() => !Deals.NonUpdateStatuses.includes(this.deal().dealStatus.id));
   public readonly dealFinished = computed(() => this.deal().dealProgress.id == dealProgressOptions.length);

   public readonly OrganizationCompanyRoles = OrganizationCompanyRoles;
   public readonly DealStatuses = DealStatuses;
   public readonly MessageTypes = MessageTypes;

   private readonly organizationId: number;
   private readonly unsubscribe: Subject<void>;

   private readonly route = inject(ActivatedRoute);
   private readonly router = inject(Router);
   private readonly state = inject(State);
   private readonly dealApi = inject(DealApi);
   public constructor() {
      this.organizationId = this.state.activeOrganization.value.id;
      this.unsubscribe = new Subject();

      this.route.paramMap.pipe(takeUntil(this.unsubscribe)).subscribe((params) => {
         this.loadDeal(parseInt(params.get('dealId')));
      });
   }

   public ngOnDestroy(): void {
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

      this.handleDealChange(deal);
      this.dealAccess.set(dealAccess);
   }

   public handleDealChange(deal: Deal): void {
      this.deal.set(deal);
      this.state.siteTitle.value = deal.name;
   }
}
