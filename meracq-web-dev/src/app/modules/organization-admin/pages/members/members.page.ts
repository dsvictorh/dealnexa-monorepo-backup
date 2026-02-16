import { ChangeDetectionStrategy, Component, inject, OnInit, signal } from '@angular/core';

import { firstValueFrom } from 'rxjs';

import { AppUserApi, OrganizationMemberApi } from '@meracq/apis';
import { Pagination } from '@meracq/common/constants';
import {
   GetAppUserDto,
   GetOrganizationMemberDto,
   GetPaginatedDto,
   InsertOrganizationMemberDtoValidator,
   UpdateOrganizationMemberDtoValidator
} from '@meracq/common/dtos';
import { MessageTypes, organizationRoleOptions, OrganizationRoles } from '@meracq/common/enums';
import { IMessage } from '@meracq/common/interfaces';
import { Validator } from '@meracq/common/utils';
import { AppUser, OrganizationMember, Page } from '@meracq/models';
import { State } from '@meracq/state';

@Component({
   selector: 'meracq-members',
   standalone: false,
   templateUrl: './members.page.html',
   styleUrl: './members.page.less',
   changeDetection: ChangeDetectionStrategy.OnPush
})
export class MembersPage implements OnInit {
   public readonly members = signal<OrganizationMember[]>([]);
   public readonly member = signal<OrganizationMember>(null);
   public readonly memberSearch = signal('');
   public readonly memberDeleteId = signal<number>(null);
   public readonly memberAppUser = signal<AppUser>(null);
   public readonly memberOrganizationRoleId = signal<OrganizationRoles>(null);
   public readonly memberIsSuspended = signal<boolean>(null);
   public readonly memberValidations = signal<Record<string, IMessage[]>>({});
   public readonly page = signal<Page>(new Page(Pagination.DEFAULT_PAGE));
   public readonly createUpdateMemberModalOpen = signal(false);
   public readonly deleteMemberModalOpen = signal(false);
   public readonly loading = signal(false);
   public readonly searchingUsers = signal(false);

   public readonly organizationId: number;
   public readonly organizationOwnerId: number;
   public readonly organizationRoleOptions = organizationRoleOptions;

   private readonly state = inject(State);
   private readonly appUserApi = inject(AppUserApi);
   private readonly organizationMemberApi = inject(OrganizationMemberApi);
   public constructor() {
      this.organizationId = this.state.activeOrganization.value.id;
      this.organizationOwnerId = this.state.activeOrganization.value.appUserId;
   }

   public ngOnInit(): void {
      this.searchMembers();
   }

   public async searchUsers(search: string): Promise<AppUser[]> {
      try {
         this.searchingUsers.set(true);
         const response = await firstValueFrom(
            this.appUserApi.listAppUsers({
               search,
               excludedOrganizationId: this.organizationId
            })
         );

         if (!response.success) {
            return [];
         }

         const paginatedResult = response.data as GetPaginatedDto<GetAppUserDto>;
         return paginatedResult.items.map((item) => new AppUser(item));
      } finally {
         this.searchingUsers.set(false);
      }
   }

   public async searchMembers(): Promise<void> {
      try {
         this.loading.set(true);
         const response = await firstValueFrom(
            this.organizationMemberApi.listOrganizationMembers(this.organizationId, {
               search: this.memberSearch(),
               page: this.page().current,
               size: this.page().size
            })
         );

         if (response.success) {
            const paginatedResult = response.data as GetPaginatedDto<GetOrganizationMemberDto>;
            this.members.set(paginatedResult.items.map((item) => new OrganizationMember(item)));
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

   public openCreateUpdateMemberModal(organizationMember?: OrganizationMember): void {
      const member =
         organizationMember ??
         new OrganizationMember({ isSuspended: false, organizationRole: { id: OrganizationRoles.Member } });

      this.member.set(member);
      this.memberAppUser.set(member.appUser);
      this.memberOrganizationRoleId.set(member.organizationRole.id);
      this.memberIsSuspended.set(member.isSuspended);

      this.createUpdateMemberModalOpen.set(true);
   }

   public openDeleteMemberModal(organizationMember: OrganizationMember): void {
      this.memberDeleteId.set(organizationMember.id);
      this.deleteMemberModalOpen.set(true);
   }

   public handleCreateUpdateMemberModalClose(): void {
      this.member.set(null);
      this.memberAppUser.set(null);
      this.memberOrganizationRoleId.set(null);
      this.memberIsSuspended.set(null);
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

   public isMemberOwner(member: OrganizationMember): boolean {
      console.log('hit');
      return this.state.activeOrganization.value.appUserId == member.appUser.id;
   }

   public cleanValidation(key: string): void {
      Validator.cleanSignal(key, this.memberValidations);
   }

   public async deleteMember(): Promise<void> {
      if (this.loading()) {
         return;
      }

      try {
         this.loading.set(true);

         const response = await firstValueFrom(
            this.organizationMemberApi.deleteOrganizationMember(this.organizationId, this.memberDeleteId())
         );

         if (response.success) {
            this.searchMembers();
            this.deleteMemberModalOpen.set(false);
            this.state.siteMessage.value = {
               text: 'Member deleted successfully',
               type: MessageTypes.Success
            };
         }
      } finally {
         this.loading.set(false);
      }
   }

   private async createMember(): Promise<boolean> {
      const data = {
         appUserId: this.memberAppUser()?.id,
         organizationRoleId: this.memberOrganizationRoleId()
      };

      const validations = InsertOrganizationMemberDtoValidator.validate(data);
      if (!Validator.isValid(validations)) {
         this.memberValidations.set(validations);
         return false;
      }

      const response = await firstValueFrom(
         this.organizationMemberApi.insertOrganizationMember(this.state.activeOrganization.value.id, data)
      );

      if (!response.success) {
         this.memberValidations.set(Validator.responseToMessages(response.messages));
         this.state.siteMessage.value = {
            text: 'Member could not be created. Check the validation messages on each field',
            type: MessageTypes.Warning
         };
         return false;
      }

      this.state.siteMessage.value = {
         text: 'Member created successfully',
         type: MessageTypes.Success
      };

      return true;
   }

   private async updateMember(): Promise<boolean> {
      const data = {
         isSuspended: this.memberIsSuspended(),
         organizationRoleId: this.memberOrganizationRoleId()
      };

      const validations = UpdateOrganizationMemberDtoValidator.validate(data);
      if (!Validator.isValid(validations)) {
         this.memberValidations.set(validations);
         return false;
      }

      const response = await firstValueFrom(
         this.organizationMemberApi.updateOrganizationMember(this.organizationId, this.member().id, data)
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
