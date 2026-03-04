import { ChangeDetectionStrategy, Component, inject, input, output, signal } from '@angular/core';

import { firstValueFrom } from 'rxjs';

import { DealMilestoneApi } from '@meracq/apis';
import { DealMilestoneValidator } from '@meracq/common/dtos';
import { DealMilestoneStatuses, dealMilestoneStatusOptions, MessageTypes } from '@meracq/common/enums';
import { IMessage } from '@meracq/common/interfaces';
import { Validator } from '@meracq/common/utils';
import { Deal, DealAccess, DealMilestone } from '@meracq/models';
import { State } from '@meracq/state';

@Component({
   selector: 'meracq-transaction-workspace-deal-milestones',
   standalone: false,
   templateUrl: './transaction-workspace-deal-milestones.component.html',
   styleUrl: './transaction-workspace-deal-milestones.component.less',
   changeDetection: ChangeDetectionStrategy.OnPush
})
export class TransactionWorkspaceDealMilestonesComponent {
   public readonly deal = input.required<Deal>();
   public readonly dealAccess = input.required<DealAccess>();
   public readonly milestones = input.required<number[]>();
   public readonly dealFinished = input.required<boolean>();
   public readonly milestonesUpdated = output<void>();

   public readonly createUpdateMilestoneModalOpen = signal(false);
   public readonly milestoneId = signal<number>(null);
   public readonly milestoneName = signal('');
   public readonly milestoneNotes = signal('');
   public readonly milestoneDueDate = signal<Date>(null);
   public readonly milestoneStatusId = signal<DealMilestoneStatuses>(DealMilestoneStatuses.NotStarted);
   public readonly milestoneValidations = signal<Record<string, IMessage[]>>({});
   public readonly loading = signal(false);

   public dealMilestoneStatusOptions = dealMilestoneStatusOptions;

   private readonly state = inject(State);
   private readonly dealMilestoneApi = inject(DealMilestoneApi);

   public openCreateUpdateMilestoneModal(dealMilestone?: DealMilestone): void {
      this.createUpdateMilestoneModalOpen.set(true);

      if (dealMilestone == null) {
         return;
      }

      this.milestoneId.set(dealMilestone.id);
      this.milestoneName.set(dealMilestone.name);
      this.milestoneNotes.set(dealMilestone.notes);
      this.milestoneDueDate.set(dealMilestone.dueDate);
      this.milestoneStatusId.set(dealMilestone.dealMilestoneStatus.id);
   }

   public handleCreateUpdateMilestoneModalClose(): void {
      this.milestoneId.set(null);
      this.milestoneName.set('');
      this.milestoneNotes.set('');
      this.milestoneDueDate.set(null);
      this.milestoneStatusId.set(DealMilestoneStatuses.NotStarted);
      this.milestoneValidations.set({});
   }

   public async handleCreateUpdateMilestoneModalSubmit(): Promise<void> {
      if (this.loading()) {
         return;
      }

      try {
         this.loading.set(true);

         const isNew = this.milestoneId() == null;
         const data = {
            name: this.milestoneName(),
            notes: this.milestoneNotes(),
            dueDate: this.milestoneDueDate()?.toDateOnlyDto(),
            dealMilestoneStatusId: this.milestoneStatusId()
         };

         const validations = DealMilestoneValidator.validateInsertUpdate(data);
         if (!Validator.isValid(validations)) {
            this.milestoneValidations.set(validations);
            return;
         }

         const response = await firstValueFrom(
            isNew
               ? this.dealMilestoneApi.insertDealMilestone(this.deal().id, data)
               : this.dealMilestoneApi.updateDealMilestone(this.deal().id, this.milestoneId(), data)
         );

         if (!response.success) {
            this.milestoneValidations.set(Validator.responseToMessages(response.messages));
            this.state.siteMessage.value = {
               text: `Milestone could not be ${isNew ? 'created' : 'updated'}. Check the validation messages on each field`,
               type: MessageTypes.Warning
            };
            return;
         }

         this.milestonesUpdated.emit();
         this.createUpdateMilestoneModalOpen.set(false);
         this.state.siteMessage.value = {
            text: `Milestone ${isNew ? 'created' : 'updated'} successfully`,
            type: MessageTypes.Success
         };
      } finally {
         this.loading.set(false);
      }
   }

   public cleanValidation(key: string): void {
      Validator.cleanSignal(key, this.milestoneValidations);
   }
}
