import { ChangeDetectionStrategy, Component, inject, OnInit, signal } from '@angular/core';
import { Router } from '@angular/router';

import { firstValueFrom } from 'rxjs';

import { DealApi } from '@meracq/apis';
import { GetUserDealDto } from '@meracq/common/dtos';
import { DealStatusses } from '@meracq/common/enums';
import { IMessage } from '@meracq/common/interfaces';
import { Deal } from '@meracq/models';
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
   public readonly dealName = signal('');
   public readonly dealValidations = signal<Record<string, IMessage[]>>({});
   public readonly openCreateDealModal = signal(false);
   public readonly loading = signal(false);

   public readonly organizationId: number;

   private readonly router = inject(Router);
   private readonly state = inject(State);
   private readonly dealApi = inject(DealApi);
   public constructor() {
      this.organizationId = this.state.activeOrganization.value.id;
   }

   public ngOnInit(): void {
      this.loadDeals();
   }

   public goToDeal(deal: Deal): void {
      this.router.navigate(['deal', deal.id]);
   }

   private async loadDeals(): Promise<void> {
      if (!this.loading()) {
         return;
      }

      try {
         this.loading.set(true);

         const response = await firstValueFrom(
            this.dealApi.listUserDeals(this.organizationId, {
               dealStatusId: [DealStatusses.Active, DealStatusses.Discontinued]
            })
         );

         const deals = (response.data as GetUserDealDto[]).map((item) => new Deal(item));
         this.deals.set(deals);
      } finally {
         this.loading.set(false);
      }
   }
}
