import { ChangeDetectionStrategy, Component, computed, effect, inject, input, output, signal } from '@angular/core';

import { firstValueFrom } from 'rxjs';

import { DealApi, DealTaskApi } from '@meracq/apis';
import { Deals } from '@meracq/common/constants';
import { GetDealProgressDto,GetDealTaskDto } from '@meracq/common/dtos';
import { DealPermissions, dealProgressOptions, DealTaskStatuses, OrganizationCompanyRoles } from '@meracq/common/enums';
import { Deal, DealAccess, DealProgress,DealTask } from '@meracq/models';
import { State } from '@meracq/state';

@Component({
   selector: 'meracq-transaction-workspace-deal-overview',
   standalone: false,
   templateUrl: './transaction-workspace-deal-overview.component.html',
   styleUrl: './transaction-workspace-deal-overview.component.less',
   changeDetection: ChangeDetectionStrategy.OnPush
})
export class TransactionWorkspaceDealOverviewComponent {
   public readonly deal = input.required<Deal>();
   public readonly dealAccess = input.required<DealAccess>();
   public readonly dealFinished = input.required<boolean>();
   public readonly dealEditable = input.required<boolean>();
   public readonly userCanWrite = input.required<boolean>();
   public readonly dealChange = output<Deal>();

   public readonly moveStageModalOpen = signal<'next' | 'previous'>(null);
   public readonly dealTasks = signal<DealTask[]>([]);
   public readonly loading = signal(false);

   public readonly canMoveToPreviousStage = computed(
      () => this.deal().dealProgress.id > 1 && !Deals.NonReversibleProgresses.includes(this.deal().dealProgress.id)
   );
   public readonly canMoveToNextStage = computed(() => this.deal().dealProgress.id <= dealProgressOptions.length);
   public readonly completedTasks = computed(
      () => this.dealTasks().filter((item) => item.dealTaskStatus.id == DealTaskStatuses.Done).length
   );
   public readonly pendingTasks = computed(() =>
      this.dealTasks().filter(
         (item) => ![DealTaskStatuses.Done, DealTaskStatuses.Canceled].includes(item.dealTaskStatus.id)
      )
   );
   public readonly overdueTasks = computed(
      () => this.pendingTasks().filter((item) => item.dueDate < new Date()).length
   );

   public readonly DealPermissions = DealPermissions;
   public readonly OrganizationCompanyRoles = OrganizationCompanyRoles;
   public readonly dealProgressOptions = dealProgressOptions;

   private readonly organizationId: number;

   private readonly state = inject(State);
   private readonly dealApi = inject(DealApi);
   private readonly dealTaskApi = inject(DealTaskApi);
   public constructor() {
      this.organizationId = this.state.activeOrganization.value.id;

      effect(() => {
         const deal = this.deal();
         if (deal == null) {
            return;
         }

         this.loadTasks();
      });
   }

   public async loadTasks(): Promise<void> {
      const response = await firstValueFrom(this.dealTaskApi.listDealTasks(this.deal().id));

      const dealTasks = (response.data as GetDealTaskDto[]).map((item) => new DealTask(item));
      this.dealTasks.set(dealTasks);
   }

   public handleMoveStageClicked(to: 'next' | 'previous'): void {
      if (to == 'next' && Deals.NonReversibleProgresses.includes(this.deal().dealProgress.id + 1)) {
         this.moveStageModalOpen.set(to);
         return;
      }

      this.moveStage(to);
   }

   public moveStage(to: 'next' | 'previous'): void {
      switch (to) {
         case 'next':
            this.moveDealToNextStage();
            break;
         case 'previous':
            this.moveDealToPreviousStage();
            break;
      }
   }

   private async moveDealToNextStage(): Promise<void> {
      if (this.loading()) {
         return;
      }

      try {
         this.loading.set(true);
         const response = await firstValueFrom(this.dealApi.moveDealToNextStage(this.organizationId, this.deal().id));

         const dealProgress = new DealProgress(response.data as GetDealProgressDto);
         this.dealChange.emit(new Deal({ ...this.deal(), dealProgress }));
      } finally {
         this.loading.set(false);
         this.moveStageModalOpen.set(null);
      }
   }

   private async moveDealToPreviousStage(): Promise<void> {
      if (this.loading()) {
         return;
      }

      try {
         this.loading.set(true);
         const response = await firstValueFrom(
            this.dealApi.moveDealToPreviousStage(this.organizationId, this.deal().id)
         );

         const dealProgress = new DealProgress(response.data as GetDealProgressDto);
         this.dealChange.emit(new Deal({ ...this.deal(), dealProgress }));
      } finally {
         this.loading.set(false);
         this.moveStageModalOpen.set(null);
      }
   }
}
