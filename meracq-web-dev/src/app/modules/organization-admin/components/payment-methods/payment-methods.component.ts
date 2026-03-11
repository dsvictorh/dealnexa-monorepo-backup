import {
   ChangeDetectionStrategy,
   Component,
   computed,
   inject,
   input,
   signal,
   ViewChild,
   viewChild
} from '@angular/core';

import { StripeInstance } from 'ngx-stripe';
import { firstValueFrom } from 'rxjs';

import { PaymentApi } from '@meracq/apis';
import { MessageTypes } from '@meracq/common/enums';
import { PaymentMethod } from '@meracq/common/interfaces';
import { PaymentCardComponent } from '@meracq/shared/components/form-control/payment-card/payment-card.component';
import { State } from '@meracq/state';

@Component({
   selector: 'meracq-payment-methods',
   standalone: false,
   templateUrl: './payment-methods.component.html',
   styleUrl: './payment-methods.component.less',
   changeDetection: ChangeDetectionStrategy.OnPush
})
export class PaymentMethodsComponent {
   public readonly stripe = input.required<StripeInstance>();

   // Payment methods list
   public readonly paymentMethods = signal<PaymentMethod[]>([]);
   public readonly loadingMethods = signal(false);
   public readonly selectedMethod = signal<PaymentMethod | null>(null);
   public readonly canAddPaymentMethod = computed(() => this.paymentMethods().length < 3);

   // Add card
   public readonly addingCard = signal(false);

   // Inline replace
   public readonly replacingMethodId = signal<string | null>(null);
   public readonly replacing = signal(false);

   // Update expiry modal
   public readonly updateExpiryModalOpen = signal(false);
   public readonly updatingExpiry = signal(false);
   public readonly expiryMonth = signal('');
   public readonly expiryYear = signal('');

   // Delete modal
   public readonly deleteModalOpen = signal(false);
   public readonly deleting = signal(false);

   // Set default
   public readonly settingDefault = signal(false);

   public readonly paymentCardComponent = viewChild(PaymentCardComponent);
   @ViewChild('replaceCard') public replaceCard: PaymentCardComponent;

   private readonly paymentApi = inject(PaymentApi);
   private readonly state = inject(State);
   private readonly organizationId: number;

   public constructor() {
      this.organizationId = this.state.activeOrganization.value.id;
      this.loadPaymentMethods();
   }

   public async loadPaymentMethods(): Promise<void> {
      try {
         this.loadingMethods.set(true);
         const response = await firstValueFrom(this.paymentApi.listPaymentMethods(this.organizationId));
         if (response.success && response.data) {
            this.paymentMethods.set(response.data as PaymentMethod[]);
         }
      } catch {
         this.state.siteMessage.value = {
            text: 'Failed to load payment methods',
            type: MessageTypes.Danger
         };
      } finally {
         this.loadingMethods.set(false);
      }
   }

   // Add

   public async addPaymentMethod(): Promise<void> {
      if (this.addingCard() || !this.canAddPaymentMethod()) {
         return;
      }

      const card = this.paymentCardComponent();
      if (card == null) {
         return;
      }

      try {
         this.addingCard.set(true);

         const paymentMethodId = await card.createPaymentMethod();
         const response = await firstValueFrom(
            this.paymentApi.createPaymentMethod(this.organizationId, { paymentMethodId })
         );

         if (!response.success) {
            return;
         }

         this.state.siteMessage.value = {
            text: 'Payment method added successfully',
            type: MessageTypes.Success
         };
         this.loadPaymentMethods();
         card.stripeCard()?.element.clear();
      } catch (error) {
         this.state.siteMessage.value = {
            text: error instanceof Error ? error.message : 'Failed to add payment method',
            type: MessageTypes.Danger
         };
      } finally {
         this.addingCard.set(false);
      }
   }

   // Delete

   public openDeleteModal(method: PaymentMethod): void {
      this.selectedMethod.set(method);
      this.deleteModalOpen.set(true);
   }

   public async deletePaymentMethod(): Promise<void> {
      if (this.deleting()) {
         return;
      }

      const method = this.selectedMethod();
      if (method == null) {
         return;
      }

      try {
         this.deleting.set(true);
         const response = await firstValueFrom(
            this.paymentApi.deletePaymentMethod(this.organizationId, method.stripePaymentMethodId)
         );

         if (!response.success) {
            return;
         }

         this.deleteModalOpen.set(false);
         this.state.siteMessage.value = {
            text: 'Payment method deleted successfully',
            type: MessageTypes.Success
         };
         this.loadPaymentMethods();
      } catch {
         this.state.siteMessage.value = {
            text: 'Failed to delete payment method',
            type: MessageTypes.Danger
         };
      } finally {
         this.deleting.set(false);
      }
   }

   // Set Default

   public async setDefaultPaymentMethod(method: PaymentMethod): Promise<void> {
      if (this.settingDefault()) {
         return;
      }

      try {
         this.settingDefault.set(true);
         const response = await firstValueFrom(
            this.paymentApi.setDefaultPaymentMethod(this.organizationId, method.stripePaymentMethodId)
         );
         if (!response.success) {
            return;
         }

         this.state.siteMessage.value = {
            text: 'Default payment method updated',
            type: MessageTypes.Success
         };
         this.loadPaymentMethods();
      } catch {
         this.state.siteMessage.value = {
            text: 'Failed to set default payment method',
            type: MessageTypes.Danger
         };
      } finally {
         this.settingDefault.set(false);
      }
   }

   // Inline replace

   public startReplace(method: PaymentMethod): void {
      this.selectedMethod.set(method);
      this.replacingMethodId.set(method.stripePaymentMethodId);
   }

   public cancelReplace(): void {
      this.replacingMethodId.set(null);
      this.selectedMethod.set(null);
   }

   public async replacePaymentMethod(): Promise<void> {
      if (this.replacing()) {
         return;
      }

      const method = this.selectedMethod();
      if (method == null || this.replaceCard == null) {
         return;
      }

      try {
         this.replacing.set(true);
         const newPaymentMethodId = await this.replaceCard.createPaymentMethod();
         const response = await firstValueFrom(
            this.paymentApi.replacePaymentMethod(this.organizationId, method.stripePaymentMethodId, {
               newPaymentMethodId
            })
         );
         if (!response.success) {
            return;
         }

         this.cancelReplace();
         this.state.siteMessage.value = {
            text: 'Payment method replaced successfully',
            type: MessageTypes.Success
         };
         this.loadPaymentMethods();
      } catch (error) {
         this.state.siteMessage.value = {
            text: error instanceof Error ? error.message : 'Failed to replace payment method',
            type: MessageTypes.Danger
         };
      } finally {
         this.replacing.set(false);
      }
   }

   // Update Expiry

   public openUpdateExpiryModal(method: PaymentMethod): void {
      this.selectedMethod.set(method);
      this.expiryMonth.set(String(method.expMonth ?? ''));
      this.expiryYear.set(String(method.expYear ?? ''));
      this.updateExpiryModalOpen.set(true);
   }

   public async updateExpiry(): Promise<void> {
      if (this.updatingExpiry()) {
         return;
      }

      const method = this.selectedMethod();
      const expMonth = parseInt(this.expiryMonth(), 10);
      const expYear = parseInt(this.expiryYear(), 10);
      if (method == null || isNaN(expMonth) || isNaN(expYear)) {
         return;
      }

      try {
         this.updatingExpiry.set(true);
         const response = await firstValueFrom(
            this.paymentApi.editPaymentMethod(this.organizationId, method.stripePaymentMethodId, {
               expMonth,
               expYear
            })
         );

         if (!response.success) {
            return;
         }

         this.updateExpiryModalOpen.set(false);
         this.state.siteMessage.value = {
            text: 'Expiration date updated successfully',
            type: MessageTypes.Success
         };
         this.loadPaymentMethods();
      } catch {
         this.state.siteMessage.value = {
            text: 'Failed to update expiration date',
            type: MessageTypes.Danger
         };
      } finally {
         this.updatingExpiry.set(false);
      }
   }
}
