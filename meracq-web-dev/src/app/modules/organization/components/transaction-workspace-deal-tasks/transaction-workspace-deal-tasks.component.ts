import { ChangeDetectionStrategy, Component, computed, inject, input, output, signal } from '@angular/core';

import { firstValueFrom } from 'rxjs';

import { DealTaskApi } from '@meracq/apis';
import { DealTaskValidator } from '@meracq/common/dtos';
import {
   DealPermissions,
   dealTaskStatusColors,
   DealTaskStatuses,
   dealTaskStatusOptions,
   MessageTypes
} from '@meracq/common/enums';
import { IMessage } from '@meracq/common/interfaces';
import { Validator } from '@meracq/common/utils';
import { Deal, DealTask } from '@meracq/models';
import { State } from '@meracq/state';

@Component({
   selector: 'meracq-transaction-workspace-deal-tasks',
   standalone: false,
   templateUrl: './transaction-workspace-deal-tasks.component.html',
   styleUrl: './transaction-workspace-deal-tasks.component.less',
   changeDetection: ChangeDetectionStrategy.OnPush
})
export class TransactionWorkspaceDealTasksComponent {
   public readonly deal = input.required<Deal>();
   public readonly userCanCreateEditTasks = input.required<boolean>();
   public readonly userCanDeleteTasks = input.required<boolean>();
   public readonly tasks = input.required<DealTask[]>();
   public readonly tasksUpdated = output<void>();

   public readonly taskView = signal<DealTask>(null);
   public readonly taskDeleteId = signal<number>(null);
   public readonly taskId = signal<number>(null);
   public readonly taskName = signal('');
   public readonly taskNotes = signal('');
   public readonly taskDueDate = signal<Date>(null);
   public readonly taskStatusId = signal<DealTaskStatuses>(DealTaskStatuses.NotStarted);
   public readonly taskValidations = signal<Record<string, IMessage[]>>({});
   public readonly viewTaskModalOpen = signal(false);
   public readonly createUpdateTaskModalOpen = signal(false);
   public readonly deleteTaskModalOpen = signal(false);
   public readonly loading = signal(false);
   public readonly completedTasks = computed(
      () => this.tasks().filter((item) => item.dealTaskStatus.id == DealTaskStatuses.Done).length
   );
   public readonly nonCanceledTasks = computed(
      () => this.tasks().filter((item) => item.dealTaskStatus.id != DealTaskStatuses.Canceled).length
   );

   public readonly dealTaskStatusOptions = dealTaskStatusOptions;
   public readonly dealTaskStatusColors = dealTaskStatusColors;
   public readonly DealPermissions = DealPermissions;
   public readonly DealTaskStatuses = DealTaskStatuses;

   private readonly state = inject(State);
   private readonly dealTaskApi = inject(DealTaskApi);

   public openViewTaskModal(dealTask: DealTask): void {
      this.taskView.set(dealTask);
      this.viewTaskModalOpen.set(true);
   }

   public openCreateUpdateTaskModal(dealTask?: DealTask): void {
      this.createUpdateTaskModalOpen.set(true);

      if (dealTask == null) {
         return;
      }

      this.taskId.set(dealTask.id);
      this.taskName.set(dealTask.name);
      this.taskNotes.set(dealTask.notes);
      this.taskDueDate.set(dealTask.dueDate);
      this.taskStatusId.set(dealTask.dealTaskStatus.id);
   }

   public openDeleteTaskModal(dealTask: DealTask): void {
      this.taskDeleteId.set(dealTask.id);
      this.deleteTaskModalOpen.set(true);
   }

   public handleViewTaskModalClose(): void {
      setTimeout(() => {
         this.taskView.set(null);
      }, 300);
   }

   public handleCreateUpdateTaskModalClose(): void {
      this.taskId.set(null);
      this.taskName.set('');
      this.taskNotes.set('');
      this.taskDueDate.set(null);
      this.taskStatusId.set(DealTaskStatuses.NotStarted);
      this.taskValidations.set({});
   }

   public handleDeleteTaskModalClose(): void {
      this.taskDeleteId.set(null);
   }

   public async deleteTask(): Promise<void> {
      if (this.loading()) {
         return;
      }

      try {
         this.loading.set(true);

         const response = await firstValueFrom(this.dealTaskApi.deleteDealTask(this.deal().id, this.taskDeleteId()));

         if (!response.success) {
            return;
         }

         this.tasksUpdated.emit();
         this.deleteTaskModalOpen.set(false);
         this.state.siteMessage.value = {
            text: 'Task deleted successfully',
            type: MessageTypes.Success
         };
      } finally {
         this.loading.set(false);
      }
   }

   public async handleCreateUpdateTaskModalSubmit(): Promise<void> {
      if (this.loading()) {
         return;
      }

      try {
         this.loading.set(true);

         const isNew = this.taskId() == null;
         const data = {
            name: this.taskName(),
            notes: this.taskNotes(),
            dueDate: this.taskDueDate()?.toDateOnlyDto(),
            dealTaskStatusId: this.taskStatusId()
         };

         const validations = DealTaskValidator.validateInsertUpdate(data);
         if (!Validator.isValid(validations)) {
            this.taskValidations.set(validations);
            return;
         }

         const response = await firstValueFrom(
            isNew
               ? this.dealTaskApi.insertDealTask(this.deal().id, data)
               : this.dealTaskApi.updateDealTask(this.deal().id, this.taskId(), data)
         );

         if (!response.success) {
            this.taskValidations.set(Validator.responseToMessages(response.messages));
            this.state.siteMessage.value = {
               text: `Task could not be ${isNew ? 'created' : 'updated'}. Check the validation messages on each field`,
               type: MessageTypes.Warning
            };
            return;
         }

         this.tasksUpdated.emit();
         this.createUpdateTaskModalOpen.set(false);
         this.state.siteMessage.value = {
            text: `Task ${isNew ? 'created' : 'updated'} successfully`,
            type: MessageTypes.Success
         };
      } finally {
         this.loading.set(false);
      }
   }

   public cleanValidation(key: string): void {
      Validator.cleanSignal(key, this.taskValidations);
   }
}
