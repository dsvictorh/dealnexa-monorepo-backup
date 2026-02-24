import { ChangeDetectionStrategy, Component, effect, inject, input, signal, untracked } from '@angular/core';

import { firstValueFrom } from 'rxjs';

import { OrganizationCompanyMemberApi, OrganizationMemberApi } from '@meracq/apis';
import { Pagination } from '@meracq/common/constants';
import {
   GetOrganizationCompanyMemberDto,
   GetOrganizationMemberDto,
   GetPaginatedDto,
   OrganizationCompanyMemberValidator
} from '@meracq/common/dtos';
import { MessageTypes, organizationCompanyRoleOptions, OrganizationCompanyRoles } from '@meracq/common/enums';
import { IMessage } from '@meracq/common/interfaces';
import { Validator } from '@meracq/common/utils';
import { OrganizationCompany, OrganizationCompanyMember, OrganizationMember, Page } from '@meracq/models';
import { State } from '@meracq/state';

@Component({
   selector: 'meracq-company-members',
   standalone: false,
   templateUrl: './company-members.component.html',
   styleUrl: './company-members.component.less',
   changeDetection: ChangeDetectionStrategy.OnPush
})
export class CompanyMembersComponent {
   public readonly company = input.required<OrganizationCompany>();

   public readonly members = signal<OrganizationCompanyMember[]>([]);
   public readonly member = signal<OrganizationCompanyMember>(null);
   public readonly memberSearch = signal('');
   public readonly memberDeleteId = signal<number>(null);
   public readonly memberOrganizationMember = signal<OrganizationMember>(null);
   public readonly memberCompanyRoleId = signal<OrganizationCompanyRoles>(null);
   public readonly memberValidations = signal<Record<string, IMessage[]>>({});
   public readonly page = signal<Page>(new Page(Pagination.DEFAULT_PAGE));
   public readonly createUpdateMemberModalOpen = signal(false);
   public readonly deleteMemberModalOpen = signal(false);
   public readonly loading = signal(false);
   public readonly searchingUsers = signal(false);

   public readonly organizationId: number;
   public readonly organizationCompanyRoleOptions = organizationCompanyRoleOptions;

   private readonly state = inject(State);
   private readonly organizationCompanyMemberApi = inject(OrganizationCompanyMemberApi);
   private readonly organizationMemberApi = inject(OrganizationMemberApi);
   public constructor() {
      this.organizationId = this.state.activeOrganization.value.id;

      effect(() => {
         if (this.company() != null) {
            this.searchMembers();
         }
      });
   }

   public async searchOrganizationMembers(search: string): Promise<OrganizationMember[]> {
      if (this.company() == null) {
         return [];
      }

      try {
         this.searchingUsers.set(true);
         const response = await firstValueFrom(
            this.organizationMemberApi.listOrganizationMembers(this.organizationId, {
               search,
               isSuspended: false,
               excludedCompanyId: this.company().id
            })
         );

         const paginatedResult = response.data as GetPaginatedDto<GetOrganizationMemberDto>;
         return paginatedResult.items.map((item) => new OrganizationMember(item));
      } finally {
         this.searchingUsers.set(false);
      }
   }

   public async searchMembers(): Promise<void> {
      if (this.company() == null) {
         return;
      }

      try {
         this.loading.set(true);

         const page = untracked(this.page);
         const search = untracked(this.memberSearch);
         const response = await firstValueFrom(
            this.organizationCompanyMemberApi.listOrganizationCompanyMembers(this.organizationId, this.company().id, {
               search,
               page: page.current,
               size: page.size
            })
         );

         if (response.success) {
            const paginatedResult = response.data as GetPaginatedDto<GetOrganizationCompanyMemberDto>;
            this.members.set(paginatedResult.items.map((item) => new OrganizationCompanyMember(item)));
            this.page.set(new Page(paginatedResult.page));
         }
      } finally {
         this.loading.set(false);
      }
   }

   public handlePageChange(page: Page): void {
      this.page.set(page);
      this.searchMembers();
   }

   public openCreateUpdateMemberModal(organizationCompanyMember?: OrganizationCompanyMember): void {
      const member =
         organizationCompanyMember ??
         new OrganizationCompanyMember({ organizationCompanyRole: { id: OrganizationCompanyRoles.Read } });

      this.member.set(member);
      this.memberOrganizationMember.set(member.organizationMember);
      this.memberCompanyRoleId.set(member.organizationCompanyRole.id);

      this.createUpdateMemberModalOpen.set(true);
   }

   public openDeleteMemberModal(organizationCompanyMember: OrganizationCompanyMember): void {
      this.memberDeleteId.set(organizationCompanyMember.id);
      this.deleteMemberModalOpen.set(true);
   }

   public handleCreateUpdateMemberModalClose(): void {
      this.member.set(null);
      this.memberOrganizationMember.set(null);
      this.memberCompanyRoleId.set(null);
      this.memberValidations.set({});
   }

   public handleDeleteMemberModalClose(): void {
      this.memberDeleteId.set(null);
   }

   public async handleCreateUpdateMemberModalSubmit(): Promise<void> {
      if (this.loading()) {
         return;
      }

      try {
         this.loading.set(true);

         const save = (this.member()?.id == null ? this.createMember : this.updateMember).bind(this);
         if (await save()) {
            this.createUpdateMemberModalOpen.set(false);
            this.searchMembers();
         }
      } finally {
         this.loading.set(false);
      }
   }

   public cleanValidation(key: string): void {
      Validator.cleanSignal(key, this.memberValidations);
   }

   public async deleteMember(): Promise<void> {
      if (this.loading() || this.company() == null) {
         return;
      }

      try {
         this.loading.set(true);

         const response = await firstValueFrom(
            this.organizationCompanyMemberApi.deleteOrganizationCompanyMember(
               this.organizationId,
               this.company().id,
               this.memberDeleteId()
            )
         );

         if (response.success) {
            this.searchMembers();
            this.deleteMemberModalOpen.set(false);
            this.state.siteMessage.value = {
               text: 'Member removed successfully from team',
               type: MessageTypes.Success
            };
         }
      } finally {
         this.loading.set(false);
      }
   }

   private async createMember(): Promise<boolean> {
      if (this.company() == null) {
         return false;
      }

      const data = {
         organizationMemberId: this.memberOrganizationMember()?.id,
         organizationCompanyRoleId: this.memberCompanyRoleId()
      };

      const validations = OrganizationCompanyMemberValidator.validateInsert(data);
      if (!Validator.isValid(validations)) {
         this.memberValidations.set(validations);
         return false;
      }

      const response = await firstValueFrom(
         this.organizationCompanyMemberApi.insertOrganizationCompanyMember(this.organizationId, this.company().id, data)
      );

      if (!response.success) {
         this.memberValidations.set(Validator.responseToMessages(response.messages));
         this.state.siteMessage.value = {
            text: 'Member could not be added. Check the validation messages on each field',
            type: MessageTypes.Warning
         };
         return false;
      }

      this.state.siteMessage.value = {
         text: 'Member added successfully',
         type: MessageTypes.Success
      };

      return true;
   }

   private async updateMember(): Promise<boolean> {
      if (this.company() == null) {
         return false;
      }

      const data = {
         organizationCompanyRoleId: this.memberCompanyRoleId()
      };

      const validations = OrganizationCompanyMemberValidator.validateUpdate(data);
      if (!Validator.isValid(validations)) {
         this.memberValidations.set(validations);
         return false;
      }

      const response = await firstValueFrom(
         this.organizationCompanyMemberApi.updateOrganizationCompanyMember(
            this.organizationId,
            this.company().id,
            this.member().id,
            data
         )
      );

      if (!response.success) {
         this.memberValidations.set(Validator.responseToMessages(response.messages));
         this.state.siteMessage.value = {
            text: 'Member could not be updated. Check the validation messages on each field',
            type: MessageTypes.Warning
         };
         return false;
      }

      this.state.siteMessage.value = {
         text: 'Member updated successfully',
         type: MessageTypes.Success
      };

      return true;
   }
}
