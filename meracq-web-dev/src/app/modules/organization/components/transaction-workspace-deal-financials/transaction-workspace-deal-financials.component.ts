import { ChangeDetectionStrategy, Component, effect, inject, input, output, signal } from '@angular/core';

import { firstValueFrom } from 'rxjs';

import { DealApi } from '@meracq/apis';
import { GetDealDto } from '@meracq/common/dtos';
import { DealValidator } from '@meracq/common/dtos/monolith/deal/deal.validators';
import { DealPermissions, MessageTypes, OrganizationCompanyRoles } from '@meracq/common/enums';
import { IMessage } from '@meracq/common/interfaces';
import { Validator } from '@meracq/common/utils';
import { Deal, DealAccess } from '@meracq/models';
import { State } from '@meracq/state';

@Component({
   selector: 'meracq-transaction-workspace-deal-financials',
   standalone: false,
   templateUrl: './transaction-workspace-deal-financials.component.html',
   styleUrl: './transaction-workspace-deal-financials.component.less',
   changeDetection: ChangeDetectionStrategy.OnPush
})
export class TransactionWorkspaceDealFinancialsComponent {
   public readonly deal = input.required<Deal>();
   public readonly dealAccess = input.required<DealAccess>();
   public readonly dealEditable = input.required<boolean>();
   public readonly dealChange = output<Deal>();

   public readonly dealEvRangeLow = signal<number>(null);
   public readonly dealEvRangeHigh = signal<number>(null);
   public readonly dealPotentialEvRangeLow = signal<number>(null);
   public readonly dealPotentialEvRangeHigh = signal<number>(null);
   public readonly dealEstimatedRevenue = signal<number>(null);
   public readonly dealEstimatedEbitda = signal<number>(null);
   public readonly dealFinancialsValidations = signal<Record<string, IMessage[]>>({});
   public readonly updateModalOpen = signal(false);
   public readonly loading = signal(false);

   public readonly DealPermissions = DealPermissions;
   public readonly OrganizationCompanyRoles = OrganizationCompanyRoles;

   private readonly organizationId: number;

   private readonly state = inject(State);
   private readonly dealApi = inject(DealApi);
   public constructor() {
      this.organizationId = this.state.activeOrganization.value.id;

      effect(() => {
         this.resetFormValues();
      });
   }

   public async handleCreateDealModalSubmit(): Promise<void> {
      if (this.loading()) {
         return;
      }

      try {
         this.loading.set(true);
         const data = {
            evRangeLow: this.dealEvRangeLow(),
            evRangeHigh: this.dealEvRangeHigh(),
            potentialEvRangeLow: this.dealPotentialEvRangeLow(),
            potentialEvRangeHigh: this.dealPotentialEvRangeHigh(),
            estimatedRevenue: this.dealEstimatedRevenue(),
            estimatedEbitda: this.dealEstimatedEbitda()
         };

         const validations = DealValidator.validateUpdateFinancials(data);
         if (!Validator.isValid(validations)) {
            this.dealFinancialsValidations.set(validations);
            return null;
         }

         const response = await firstValueFrom(
            this.dealApi.updateDealFinancials(this.organizationId, this.deal().id, data)
         );

         if (!response.success) {
            this.dealFinancialsValidations.set(Validator.responseToMessages(response.messages));
            this.state.siteMessage.value = {
               text: 'Financial memory could not be updated. Check the validation messages on each field',
               type: MessageTypes.Warning
            };
            return null;
         }

         const deal = new Deal(response.data as GetDealDto);
         this.dealChange.emit(deal);
         this.updateModalOpen.set(false);
         this.state.siteMessage.value = {
            text: 'Financial memory updated successfully',
            type: MessageTypes.Success
         };
      } finally {
         this.loading.set(false);
      }
   }

   public cleanValidation(key: string): void {
      Validator.cleanSignal(key, this.dealFinancialsValidations);
   }

   public resetFormValues(): void {
      const deal = this.deal();
      if (deal == null) {
         return;
      }

      this.dealEvRangeLow.set(deal.evRangeLow);
      this.dealEvRangeHigh.set(deal.evRangeHigh);
      this.dealPotentialEvRangeLow.set(deal.potentialEvRangeLow);
      this.dealPotentialEvRangeHigh.set(deal.potentialEvRangeHigh);
      this.dealEstimatedRevenue.set(deal.estimatedRevenue);
      this.dealEstimatedEbitda.set(deal.estimatedEbitda);
      this.dealFinancialsValidations.set({});
   }
}
