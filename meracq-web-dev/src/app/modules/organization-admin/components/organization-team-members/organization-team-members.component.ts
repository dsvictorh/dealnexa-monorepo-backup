import { ChangeDetectionStrategy, Component, effect, inject, input, signal, untracked } from '@angular/core';

import { firstValueFrom } from 'rxjs';

import { OrganizationMemberApi, OrganizationTeamMemberApi } from '@meracq/apis';
import { Pagination } from '@meracq/common/constants';
import {
   GetOrganizationMemberDto,
   GetOrganizationTeamMemberDto,
   GetPaginatedDto,
   OrganizationTeamMemberValidator
} from '@meracq/common/dtos';
import { MessageTypes, organizationCompanyRoleOptions, OrganizationCompanyRoles } from '@meracq/common/enums';
import { IMessage } from '@meracq/common/interfaces';
import { Validator } from '@meracq/common/utils';
import { OrganizationMember, OrganizationTeam, OrganizationTeamMember, Page } from '@meracq/models';
import { State } from '@meracq/state';
@Component({
   selector: 'meracq-organization-team-members',
   standalone: false,
   templateUrl: './organization-team-members.component.html',
   styleUrl: './organization-team-members.component.less',
   changeDetection: ChangeDetectionStrategy.OnPush
})
export class OrganizationTeamMembersComponent {
   public readonly team = input.required<OrganizationTeam>();

   public readonly members = signal<OrganizationTeamMember[]>([]);
   public readonly member = signal<OrganizationTeamMember>(null);
   public readonly memberSearch = signal('');
   public readonly memberDeleteId = signal<number>(null);
   public readonly memberOrganizationMember = signal<OrganizationMember>(null);
   public readonly memberCompanyRoleId = signal<OrganizationCompanyRoles>(null);
   public readonly memberValidations = signal<Record<string, IMessage[]>>({});
   public readonly page = signal<Page>(new Page(Pagination.DEFAULT_PAGE));
   public readonly createUpdateTeamMemberModalOpen = signal(false);
   public readonly deleteTeamMemberModalOpen = signal(false);
   public readonly loading = signal(false);

   public readonly organizationId: number;
   public readonly organizationCompanyRoleOptions = organizationCompanyRoleOptions;

   private readonly state = inject(State);
   private readonly organizationTeamMemberApi = inject(OrganizationTeamMemberApi);
   private readonly organizationMemberApi = inject(OrganizationMemberApi);

   public constructor() {
      this.organizationId = this.state.activeOrganization.value.id;

      effect(() => {
         if (this.team() != null) {
            this.searchTeamMembers();
         }
      });
   }

   public async searchOrganizationMembers(search: string): Promise<OrganizationMember[]> {
      if (this.team() == null) {
         return [];
      }

      const response = await firstValueFrom(
         this.organizationMemberApi.listOrganizationMembers(this.organizationId, {
            search,
            isSuspended: false
         })
      );

      const paginatedResult = response.data as GetPaginatedDto<GetOrganizationMemberDto>;
      return paginatedResult.items.map((item) => new OrganizationMember(item));
   }

   public async searchTeamMembers(): Promise<void> {
      if (this.team() == null) {
         return;
      }

      try {
         this.loading.set(true);

         const page = untracked(this.page);
         const search = untracked(this.memberSearch);
         const response = await firstValueFrom(
            this.organizationTeamMemberApi.listOrganizationTeamMembers(this.organizationId, this.team().id, {
               search: search,
               page: page.current,
               size: page.size
            })
         );

         if (response.success) {
            const paginatedResult = response.data as GetPaginatedDto<GetOrganizationTeamMemberDto>;
            this.members.set(paginatedResult.items.map((item) => new OrganizationTeamMember(item)));
            this.page.set(new Page(paginatedResult.page));
         }
      } finally {
         this.loading.set(false);
      }
   }

   public handlePageChange(page: Page): void {
      this.page.set(page);
      this.searchTeamMembers();
   }

   public openCreateUpdateTeamMemberModal(organizationTeamMember?: OrganizationTeamMember): void {
      const member =
         organizationTeamMember ??
         new OrganizationTeamMember({ organizationCompanyRole: { id: OrganizationCompanyRoles.Read } });

      this.member.set(member);
      this.memberOrganizationMember.set(member.organizationMember);
      this.memberCompanyRoleId.set(member.organizationCompanyRole.id);
      this.createUpdateTeamMemberModalOpen.set(true);
   }

   public openDeleteTeamMemberModal(organizationTeamMember: OrganizationTeamMember): void {
      this.memberDeleteId.set(organizationTeamMember.id);
      this.deleteTeamMemberModalOpen.set(true);
   }

   public handleCreateUpdateTeamMemberModalClose(): void {
      this.member.set(null);
      this.memberOrganizationMember.set(null);
      this.memberCompanyRoleId.set(null);
      this.memberValidations.set({});
   }

   public handleDeleteTeamMemberModalClose(): void {
      this.memberDeleteId.set(null);
   }

   public async handleCreateUpdateTeamMemberModalSubmit(): Promise<void> {
      if (this.loading()) {
         return;
      }

      try {
         this.loading.set(true);

         const save = (this.member()?.id == null ? this.createTeamMember : this.updateTeamMember).bind(this);
         if (await save()) {
            this.createUpdateTeamMemberModalOpen.set(false);
            this.searchTeamMembers();
         }
      } finally {
         this.loading.set(false);
      }
   }

   public cleanValidation(key: string): void {
      Validator.cleanSignal(key, this.memberValidations);
   }

   public async deleteTeamMember(): Promise<void> {
      if (this.loading() || this.team() == null) {
         return;
      }

      try {
         this.loading.set(true);

         const response = await firstValueFrom(
            this.organizationTeamMemberApi.deleteOrganizationTeamMember(
               this.organizationId,
               this.team().id,
               this.memberDeleteId()
            )
         );

         if (response.success) {
            this.searchTeamMembers();
            this.deleteTeamMemberModalOpen.set(false);
            this.state.siteMessage.value = {
               text: 'Member removed successfully from team',
               type: MessageTypes.Success
            };
         }
      } finally {
         this.loading.set(false);
      }
   }

   private async createTeamMember(): Promise<boolean> {
      if (this.team() == null) {
         return false;
      }

      const data = {
         organizationMemberId: this.memberOrganizationMember()?.id,
         organizationCompanyRoleId: this.memberCompanyRoleId()
      };

      const validations = OrganizationTeamMemberValidator.validateInsert(data);
      if (!Validator.isValid(validations)) {
         this.memberValidations.set(validations);
         return false;
      }

      const response = await firstValueFrom(
         this.organizationTeamMemberApi.insertOrganizationTeamMember(this.organizationId, this.team().id, data)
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

   private async updateTeamMember(): Promise<boolean> {
      if (this.team() == null) {
         return false;
      }

      const data = {
         organizationCompanyRoleId: this.memberCompanyRoleId()
      };

      const validations = OrganizationTeamMemberValidator.validateUpdate(data);
      if (!Validator.isValid(validations)) {
         this.memberValidations.set(validations);
         return false;
      }

      const response = await firstValueFrom(
         this.organizationTeamMemberApi.updateOrganizationTeamMember(
            this.organizationId,
            this.team().id,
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
