import { ChangeDetectionStrategy, Component, effect, inject, OnDestroy, signal, untracked } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';

import { firstValueFrom, Subject, takeUntil } from 'rxjs';

import { OrganizationMemberApi, OrganizationTeamApi, OrganizationTeamMemberApi } from '@meracq/apis';
import { Pagination } from '@meracq/common/constants';
import {
   GetOrganizationMemberDto,
   GetOrganizationTeamDto,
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
   selector: 'meracq-team-members',
   standalone: false,
   templateUrl: './team-members.page.html',
   styleUrl: './team-members.page.less',
   changeDetection: ChangeDetectionStrategy.OnPush
})
export class TeamMembersPage implements OnDestroy {
   public readonly team = signal<OrganizationTeam>(null);
   public readonly members = signal<OrganizationTeamMember[]>([]);
   public readonly memberSearch = signal('');
   public readonly memberDeleteId = signal<number>(null);
   public readonly memberId = signal<number>(null);
   public readonly memberOrganizationMember = signal<OrganizationMember>(null);
   public readonly memberCompanyRoleId = signal<OrganizationCompanyRoles>(null);
   public readonly memberValidations = signal<Record<string, IMessage[]>>({});
   public readonly page = signal<Page>(new Page(Pagination.DEFAULT_PAGE));
   public readonly createUpdateTeamMemberModalOpen = signal(false);
   public readonly deleteTeamMemberModalOpen = signal(false);
   public readonly loading = signal(false);

   public readonly organizationId: number;
   public readonly organizationCompanyRoleOptions = organizationCompanyRoleOptions;

   private readonly unsubscribe = new Subject<void>();

   private readonly route = inject(ActivatedRoute);
   private readonly router = inject(Router);
   private readonly state = inject(State);
   private readonly organizationTeamApi = inject(OrganizationTeamApi);
   private readonly organizationTeamMemberApi = inject(OrganizationTeamMemberApi);
   private readonly organizationMemberApi = inject(OrganizationMemberApi);
   public constructor() {
      this.organizationId = this.state.activeOrganization.value.id;
      this.unsubscribe = new Subject();

      this.route.paramMap.pipe(takeUntil(this.unsubscribe)).subscribe((params) => {
         this.loadTeam(parseInt(params.get('organizationTeamId')));
      });

      effect(() => {
         if (this.team() != null) {
            this.searchTeamMembers();
         }
      });
   }

   public ngOnDestroy(): void {
      this.unsubscribe.next();
      this.unsubscribe.complete();
   }

   public async loadTeam(organizationTeamId: number): Promise<void> {
      const response = await firstValueFrom(
         this.organizationTeamApi.getOrganizationTeam(this.organizationId, organizationTeamId)
      );

      if (!response.success) {
         this.state.siteMessage.value = {
            text: 'Failed to load team members. Returning to teams list',
            type: MessageTypes.Danger
         };

         this.router.navigate(['..', { relativeTo: this.route }]);
         return;
      }

      const team = new OrganizationTeam(response.data as GetOrganizationTeamDto);

      this.state.siteTitle.value = team.name;
      this.team.set(team);
   }

   public async searchOrganizationMembers(search: string): Promise<OrganizationMember[]> {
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
      this.createUpdateTeamMemberModalOpen.set(true);

      if (organizationTeamMember == null) {
         return;
      }

      this.memberId.set(organizationTeamMember.id);
      this.memberOrganizationMember.set(organizationTeamMember.organizationMember);
      this.memberCompanyRoleId.set(organizationTeamMember.organizationCompanyRole.id);
   }

   public openDeleteTeamMemberModal(organizationTeamMember: OrganizationTeamMember): void {
      this.memberDeleteId.set(organizationTeamMember.id);
      this.deleteTeamMemberModalOpen.set(true);
   }

   public handleCreateUpdateTeamMemberModalClose(): void {
      this.memberId.set(null);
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

         const isNew = this.memberId() == null;
         const save = (isNew ? this.createTeamMember : this.updateTeamMember).bind(this);
         if (!(await save())) {
            return;
         }

         this.createUpdateTeamMemberModalOpen.set(false);
         this.searchTeamMembers();
      } finally {
         this.loading.set(false);
      }
   }

   public cleanValidation(key: string): void {
      Validator.cleanSignal(key, this.memberValidations);
   }

   public async deleteTeamMember(): Promise<void> {
      if (this.loading()) {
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

         if (!response.success) {
            return;
         }

         this.searchTeamMembers();
         this.deleteTeamMemberModalOpen.set(false);
         this.state.siteMessage.value = {
            text: 'Member removed successfully from team',
            type: MessageTypes.Success
         };
      } finally {
         this.loading.set(false);
      }
   }

   private async createTeamMember(): Promise<boolean> {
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
            this.memberId(),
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
