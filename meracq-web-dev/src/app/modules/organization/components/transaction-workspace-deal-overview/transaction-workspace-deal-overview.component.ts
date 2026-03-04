import { ChangeDetectionStrategy, Component, computed, inject, input, output, signal } from '@angular/core';

import { firstValueFrom } from 'rxjs';

import { DealApi } from '@meracq/apis';
import { Deals } from '@meracq/common/constants';
import { GetDealProgressDto } from '@meracq/common/dtos';
import { DealPermissions, dealProgressOptions, OrganizationCompanyRoles } from '@meracq/common/enums';
import { Deal, DealAccess, DealProgress } from '@meracq/models';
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
   public readonly canUpdate = input.required<boolean>();
   public readonly dealFinished = input.required<boolean>();
   public readonly dealChange = output<Deal>();
   public readonly canMoveToPreviousStage = computed(
      () => this.deal().dealProgress.id > 1 && !Deals.NonReversibleProgresses.includes(this.deal().dealProgress.id)
   );
   public readonly canMoveToNextStage = computed(() => this.deal().dealProgress.id <= dealProgressOptions.length);

   public readonly moveStageModalOpen = signal<'next' | 'previous'>(null);
   public readonly loading = signal(false);

   public readonly DealPermissions = DealPermissions;
   public readonly OrganizationCompanyRoles = OrganizationCompanyRoles;
   public dealProgressOptions = dealProgressOptions;

   public readonly organizationId: number;

   public state = inject(State);
   public dealApi = inject(DealApi);
   public constructor() {
      this.organizationId = this.state.activeOrganization.value.id;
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

         if (!response.success) {
            return;
         }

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

         if (!response.success) {
            return;
         }

         const dealProgress = new DealProgress(response.data as GetDealProgressDto);
         this.dealChange.emit(new Deal({ ...this.deal(), dealProgress }));
      } finally {
         this.loading.set(false);
         this.moveStageModalOpen.set(null);
      }
   }
}
