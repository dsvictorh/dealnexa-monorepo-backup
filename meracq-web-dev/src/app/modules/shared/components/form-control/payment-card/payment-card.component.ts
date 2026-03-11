import { ChangeDetectionStrategy, Component, input, viewChild } from '@angular/core';

import { StripeCardElementOptions, StripeElementsOptions } from '@stripe/stripe-js';
import { StripeCardComponent, StripeInstance } from 'ngx-stripe';
import { firstValueFrom } from 'rxjs';

import { FormControlBase } from '../form-control.base';

@Component({
   selector: 'meracq-payment-card',
   standalone: false,
   templateUrl: './payment-card.component.html',
   styleUrl: './payment-card.component.less',
   changeDetection: ChangeDetectionStrategy.OnPush
})
export class PaymentCardComponent extends FormControlBase<string> {
   public readonly stripe = input.required<StripeInstance>();

   public readonly elementsOptions = input<StripeElementsOptions>({
      locale: 'en',
      fonts: [
         {
            cssSrc:
               'https://fonts.googleapis.com/css2?family=Nunito+Sans:ital,opsz,wght@0,6..12,200..800;1,6..12,200..800&display=swap'
         }
      ]
   });
   public readonly cardOptions = input<StripeCardElementOptions>({
      style: {
         base: {
            iconColor: '#717171',
            color: '#000000',
            fontWeight: '300',
            fontFamily: '"Nunito Sans", Helvetica, sans-serif',
            fontSize: '14px',
            '::placeholder': { color: '#717171' }
         }
      }
   });

   public readonly stripeCard = viewChild(StripeCardComponent);

   public override getEventValue(): string | null {
      return null;
   }

   public async createPaymentMethod(): Promise<string> {
      const card = this.stripeCard();
      if (!this.stripe() || !card) {
         throw new Error('Stripe is not initialized');
      }

      const result = (await firstValueFrom(
         this.stripe().createPaymentMethod({
            type: 'card',
            card: card.element
         })
      )) as { error?: { message: string }; paymentMethod?: { id: string } };

      if (result.error) {
         throw new Error(result.error.message);
      }

      const paymentMethodId = result.paymentMethod!.id;
      this.valueChange.emit(paymentMethodId);
      return paymentMethodId;
   }
}
