import { ChangeDetectionStrategy, Component, computed, effect, inject, input, output, signal } from '@angular/core';

import { firstValueFrom } from 'rxjs';

import { CustomerApi } from '@meracq/apis';
import { MessageTypes } from '@meracq/common/enums';
import { IMessage } from '@meracq/common/interfaces';
import { Validator } from '@meracq/common/utils';
import { State } from '@meracq/state';

@Component({
   selector: 'meracq-billing-customer',
   standalone: false,
   templateUrl: './billing-customer.component.html',
   styleUrl: './billing-customer.component.less',
   changeDetection: ChangeDetectionStrategy.OnPush
})
export class BillingCustomerComponent {
   public readonly initialEmail = input<string>('');
   public readonly hasCustomer = input<boolean>(false);

   public readonly customerSaved = output<{ email: string }>();

   public readonly customerEmail = signal('');
   public readonly savedEmail = signal('');
   public readonly savingCustomer = signal(false);
   public readonly customerValidations = signal<Record<string, IMessage[]>>({});
   public readonly emailChanged = computed(() => this.hasCustomer() && this.customerEmail() !== this.savedEmail());

   private readonly customerApi = inject(CustomerApi);
   private readonly state = inject(State);

   public constructor() {
      effect(() => {
         const email = this.initialEmail();
         if (email) {
            this.customerEmail.set(email);
            this.savedEmail.set(email);
         }
      });
   }

   public async saveCustomer(): Promise<void> {
      if (this.savingCustomer()) {
         return;
      }

      const orgId = this.state.activeOrganization.value?.id;
      if (!orgId) {
         return;
      }

      try {
         this.savingCustomer.set(true);

         const isUpdate = this.hasCustomer();
         const email = this.customerEmail();
         const response = isUpdate
            ? await firstValueFrom(this.customerApi.updateCustomer(orgId, { email }))
            : await firstValueFrom(this.customerApi.createCustomer(orgId, { email }));

         if (!response.success) {
            this.customerValidations.set(Validator.responseToMessages(response.messages));
            return;
         }

         this.savedEmail.set(email);
         this.customerSaved.emit({ email });
         this.state.siteMessage.value = {
            text: isUpdate ? 'Billing email updated successfully' : 'Billing customer created successfully',
            type: MessageTypes.Success
         };
      } catch {
         this.state.siteMessage.value = {
            text: 'An error occurred while saving the billing email',
            type: MessageTypes.Danger
         };
      } finally {
         this.savingCustomer.set(false);
      }
   }

   public cleanCustomerValidation(key: string): void {
      Validator.cleanSignal(key, this.customerValidations);
   }
}
