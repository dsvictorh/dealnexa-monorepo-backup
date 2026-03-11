import { ChangeDetectionStrategy, Component, computed, inject, input } from '@angular/core';

import { MessageTypes } from '@meracq/common/enums';
import { SeatSummary } from '@meracq/common/interfaces';
import { State } from '@meracq/state';

@Component({
   selector: 'meracq-subscription-seats',
   standalone: false,
   templateUrl: './subscription-seats.component.html',
   styleUrl: './subscription-seats.component.less',
   changeDetection: ChangeDetectionStrategy.OnPush
})
export class SubscriptionSeatsComponent {
   public readonly seatSummary = input.required<SeatSummary>();

   public readonly renewalDateFormatted = computed(() => {
      const date = this.seatSummary().nextRenewalDate;
      if (!date) {
         return '';
      }
      return new Date(date).toLocaleDateString('en-US', {
         year: 'numeric',
         month: 'long',
         day: 'numeric'
      });
   });

   private readonly state = inject(State);

   public cancelSubscription(): void {
      this.state.siteMessage.value = {
         text: 'Subscription cancellation is not available yet',
         type: MessageTypes.Warning
      };
   }

   public addSeats(): void {
      this.state.siteMessage.value = {
         text: 'Adding seats is not available yet',
         type: MessageTypes.Warning
      };
   }

   public removeSeats(): void {
      this.state.siteMessage.value = {
         text: 'Removing seats is not available yet',
         type: MessageTypes.Warning
      };
   }
}
