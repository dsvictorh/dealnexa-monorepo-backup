import { ChangeDetectionStrategy, Component, effect, inject, input, signal, untracked } from '@angular/core';

import { firstValueFrom } from 'rxjs';
import { DealUser } from 'src/app/models/deal-user.model';

import { AppUserApi, DealApi } from '@meracq/apis';
import { Pagination } from '@meracq/common/constants';
import { GetAppUserDto, GetDealUserDto, GetPaginatedDto } from '@meracq/common/dtos';
import { DealValidator } from '@meracq/common/dtos/monolith/deal/deal.validators';
import { DealPermissions, MessageTypes, OrganizationCompanyRoles } from '@meracq/common/enums';
import { IMessage } from '@meracq/common/interfaces';
import { Validator } from '@meracq/common/utils';
import { AppUser, Deal, DealAccess, Page } from '@meracq/models';
import { State } from '@meracq/state';

@Component({
   selector: 'meracq-transaction-workspace-deal-users',
   standalone: false,
   templateUrl: './transaction-workspace-deal-users.component.html',
   styleUrl: './transaction-workspace-deal-users.component.less',
   changeDetection: ChangeDetectionStrategy.OnPush
})
export class TransactionWorkspaceDealUsersComponent {
   public readonly deal = input.required<Deal>();
   public readonly dealAccess = input.required<DealAccess>();
   public readonly userSearch = signal('');
   public readonly deleteUserId = signal<number>(null);
   public readonly users = signal<DealUser[]>([]);
   public readonly dealUser = signal<AppUser>(null);
   public readonly page = signal<Page>(new Page(Pagination.DEFAULT_PAGE));
   public readonly loading = signal(false);
   public readonly createUserModalOpen = signal(false);
   public readonly deleteUserModalOpen = signal(false);
   public readonly userValidations = signal<Record<string, IMessage[]>>({});
   
   public readonly OrganizationCompanyRoles = OrganizationCompanyRoles;
   public readonly DealPermissions = DealPermissions;

   private readonly organizationId: number;
   private readonly dealApi = inject(DealApi);
   private readonly state = inject(State);
   private readonly appUserApi = inject(AppUserApi);
   public constructor() {
      this.organizationId = this.state.activeOrganization.value.id;

      effect(() => {
         const deal = this.deal();
         if (deal == null) return;
         void this.loadDealUsers();
      });
   }
   public async searchUsers(search: string): Promise<AppUser[]> {
      const response = await firstValueFrom(
         this.appUserApi.listAppUsers({
            search,
            excludedDealId: this.deal().id
         })
      );

      const paginatedResult = response.data as GetPaginatedDto<GetAppUserDto>;
      return paginatedResult.items.map((item) => new AppUser(item));
   }

   public async loadDealUsers(): Promise<void> {
      try {
         this.loading.set(true);

         const search = untracked(this.userSearch);
         const page = untracked(this.page);
         const response = await firstValueFrom(
            this.dealApi.listDealUsers(this.organizationId, this.deal().id, {
               search,
               page: page.current,
               size: page.size
            })
         );

         if (response.success) {
            const paginatedResult = response.data as GetPaginatedDto<GetDealUserDto>;
            this.users.set(paginatedResult.items.map((item) => new DealUser(item)));
            this.page.set(new Page(paginatedResult.page));
         }
      } finally {
         this.loading.set(false);
      }
   }

   public openCreateUserModal(): void {
      this.createUserModalOpen.set(true);
   }

   public handleCreateUserModalClose(): void {
      this.dealUser.set(null);
      this.userValidations.set({});
   }

   public openDeleteUserModal(dealUser: DealUser): void {
      this.deleteUserId.set(dealUser.dealUserId);
      this.deleteUserModalOpen.set(true);
   }

   public handleDeleteUserModalClose(): void {
      this.deleteUserId.set(null);
   }

   public async handleCreateUserModalSubmit(): Promise<void> {
      if (this.loading()) {
         return;
      }

      try {
         this.loading.set(true);

         if (!(await this.createDealUser())) {
            return;
         }

         this.createUserModalOpen.set(false);
         void this.loadDealUsers();
      } finally {
         this.loading.set(false);
      }
   }

   public handlePageChange(page: Page): void {
      this.page.set(page);
      void this.loadDealUsers();
   }

   public cleanValidation(key: string): void {
      Validator.cleanSignal(key, this.userValidations);
   }

   private async createDealUser(): Promise<boolean> {
      const data = {
         appUserId: this.dealUser()?.id
      };

      const validations = DealValidator.validateUserInsert(data);
      if (!Validator.isValid(validations)) {
         this.userValidations.set(validations);
         return false;
      }

      const response = await firstValueFrom(this.dealApi.insertDealUser(this.organizationId, this.deal().id, data));

      if (!response.success) {
         this.userValidations.set(Validator.responseToMessages(response.messages));
         this.state.siteMessage.value = {
            text: 'Stakeholder could not be added. Check the validation messages on each field',
            type: MessageTypes.Warning
         };
         return false;
      }

      this.state.siteMessage.value = {
         text: 'Stakeholder added successfully',
         type: MessageTypes.Success
      };

      return true;
   }

   public async deleteUser(): Promise<void> {
      if (this.loading()) {
         return;
      }

      try {
         this.loading.set(true);

         await firstValueFrom(this.dealApi.deleteDealUser(this.organizationId, this.deal().id, this.deleteUserId()));

         void this.loadDealUsers();
         this.deleteUserModalOpen.set(false);
         this.state.siteMessage.value = {
            text: 'Stakeholder removed successfully',
            type: MessageTypes.Success
         };
      } finally {
         this.loading.set(false);
      }
   }
}
