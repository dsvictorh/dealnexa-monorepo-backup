import { ChangeDetectionStrategy, Component, computed, inject, signal } from '@angular/core';

import { StripeFactoryService, StripeInstance } from 'ngx-stripe';
import { firstValueFrom } from 'rxjs';
import { environment } from 'src/environments/environment';

import { CustomerApi } from '@meracq/apis';
import { SeatSummary } from '@meracq/common/interfaces';
import { State } from '@meracq/state';

@Component({
   selector: 'meracq-payments',
   standalone: false,
   templateUrl: './payments.page.html',
   styleUrl: './payments.page.less',
   changeDetection: ChangeDetectionStrategy.OnPush
})
export class PaymentsPage {
   public readonly stripe = signal<StripeInstance>(null);
   public readonly stripeReady = computed(() => this.stripe() != null);
   public readonly hasCustomer = signal(false);
   public readonly customerEmail = signal('');
   public readonly seatSummary = signal<SeatSummary>({
      activeSeats: 5,
      usedSeats: 3,
      inactiveSeats: 5,
      totalSeats: 10,
      nextRenewalDate: '2026-04-15'
   });

   private readonly customerApi = inject(CustomerApi);
   private readonly stripeFactory = inject(StripeFactoryService);
   private readonly state = inject(State);

   public constructor() {
      const key = environment.stripePublishableKey;
      if (key) {
         this.stripe.set(this.stripeFactory.create(key));
         this.loadCustomer();
      }
   }

   public onCustomerSaved(): void {
      this.hasCustomer.set(true);
   }

   private async loadCustomer(): Promise<void> {
      const orgId = this.state.activeOrganization.value?.id;
      if (!orgId) {
         return;
      }

      try {
         const response = await firstValueFrom(this.customerApi.getCustomer(orgId));
         if (response.success && response.data) {
            const email = (response.data as { email: string }).email;
            this.customerEmail.set(email);
            this.hasCustomer.set(true);
         }
      } catch {
         // Customer does not exist yet
      }
   }
}
