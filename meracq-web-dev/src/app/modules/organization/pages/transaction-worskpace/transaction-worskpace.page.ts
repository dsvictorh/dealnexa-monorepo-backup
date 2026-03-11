import { ChangeDetectionStrategy, Component, inject, OnInit, signal } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';

import { firstValueFrom } from 'rxjs';

import { DealApi } from '@meracq/apis';
import { GetUserDealDto } from '@meracq/common/dtos';
import { DealStatuses, OrganizationRoles } from '@meracq/common/enums';
import { Deal, UserOrganization } from '@meracq/models';
import { State } from '@meracq/state';

@Component({
   selector: 'meracq-transaction-worskpace',
   standalone: false,
   templateUrl: './transaction-worskpace.page.html',
   styleUrl: './transaction-worskpace.page.less',
   changeDetection: ChangeDetectionStrategy.OnPush
})
export class TransactionWorskpacePage implements OnInit {
   public readonly deals = signal<Deal[]>([]);
   public readonly createDealModalOpen = signal(false);
   public readonly loading = signal(false);

   public readonly activeOrganization: UserOrganization;
   public readonly DealStatuses = DealStatuses;
   public readonly OrganizationRoles = OrganizationRoles;

   private readonly route = inject(ActivatedRoute);
   private readonly router = inject(Router);
   private readonly state = inject(State);
   private readonly dealApi = inject(DealApi);
   public constructor() {
      this.activeOrganization = this.state.activeOrganization.value;
   }

   public ngOnInit(): void {
      this.loadDeals();
   }

   public goToDeal(deal: Deal): void {
      this.router.navigate([deal.id], { relativeTo: this.route });
   }

   private async loadDeals(): Promise<void> {
      try {
         this.loading.set(true);

         const response = await firstValueFrom(
            this.dealApi.listUserDeals(this.activeOrganization.id, {
               dealStatusId: [DealStatuses.Active, DealStatuses.Paused]
            })
         );

         const deals = (response.data as GetUserDealDto[]).map((item) => new Deal(item));
         this.deals.set(deals);
      } finally {
         this.loading.set(false);
      }
   }
}
