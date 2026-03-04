import { ChangeDetectionStrategy, Component, inject, OnInit, signal, untracked } from '@angular/core';

import { firstValueFrom } from 'rxjs';

import { OrganizationTeamApi } from '@meracq/apis';
import { Pagination } from '@meracq/common/constants';
import { GetOrganizationTeamDto, GetPaginatedDto, OrganizationTeamValidator } from '@meracq/common/dtos';
import { MessageTypes } from '@meracq/common/enums';
import { IMessage } from '@meracq/common/interfaces';
import { Validator } from '@meracq/common/utils';
import { OrganizationTeam, Page } from '@meracq/models';
import { State } from '@meracq/state';

@Component({
   selector: 'meracq-teams',
   standalone: false,
   templateUrl: './teams.page.html',
   styleUrl: './teams.page.less',
   changeDetection: ChangeDetectionStrategy.OnPush
})
export class TeamsPage implements OnInit {
   public readonly teams = signal<OrganizationTeam[]>([]);
   public readonly teamSearch = signal('');
   public readonly teamDeleteId = signal<number>(null);
   public readonly teamId = signal<number>(null);
   public readonly teamName = signal<string>(null);
   public readonly teamValidations = signal<Record<string, IMessage[]>>({});
   public readonly page = signal<Page>(new Page(Pagination.DEFAULT_PAGE));
   public readonly createUpdateTeamModalOpen = signal(false);
   public readonly deleteTeamModalOpen = signal(false);
   public readonly loading = signal(false);

   public readonly organizationId: number;

   private readonly state = inject(State);
   private readonly organizationTeamApi = inject(OrganizationTeamApi);
   public constructor() {
      this.organizationId = this.state.activeOrganization.value.id;
   }

   public ngOnInit(): void {
      this.searchTeams();
   }

   public async searchTeams(): Promise<void> {
      try {
         this.loading.set(true);

         const search = untracked(this.teamSearch);
         const page = untracked(this.page);
         const response = await firstValueFrom(
            this.organizationTeamApi.listOrganizationTeams(this.organizationId, {
               search: search,
               page: page.current,
               size: page.size
            })
         );

         if (response.success) {
            const paginatedResult = response.data as GetPaginatedDto<GetOrganizationTeamDto>;
            this.teams.set(paginatedResult.items.map((item) => new OrganizationTeam(item)));
            this.page.set(new Page(paginatedResult.page));
         }
      } finally {
         this.loading.set(false);
      }
   }

   public handlePageChange(page: Page): void {
      this.page.set(page);
      this.searchTeams();
   }

   public openCreateUpdateTeamModal(organizationTeam?: OrganizationTeam): void {
      this.createUpdateTeamModalOpen.set(true);

      if (organizationTeam == null) {
         return;
      }

      this.teamId.set(organizationTeam.id);
      this.teamName.set(organizationTeam.name);
   }

   public openDeleteTeamModal(organizationTeam: OrganizationTeam): void {
      this.teamDeleteId.set(organizationTeam.id);
      this.deleteTeamModalOpen.set(true);
   }

   public handleCreateUpdateTeamModalClose(): void {
      this.teamId.set(null);
      this.teamName.set(null);
      this.teamValidations.set({});
   }

   public handleDeleteTeamModalClose(): void {
      this.teamDeleteId.set(null);
   }

   public async handleCreateUpdateTeamModalSubmit(): Promise<void> {
      if (this.loading()) {
         return;
      }

      try {
         this.loading.set(true);

         const isNew = this.teamId() == null;
         const data = {
            name: this.teamName()
         };

         const validations = OrganizationTeamValidator.validateInsertUpdate(data);
         if (!Validator.isValid(validations)) {
            this.teamValidations.set(validations);
            return;
         }

         const response = await firstValueFrom(
            isNew
               ? this.organizationTeamApi.insertOrganizationTeam(this.organizationId, data)
               : this.organizationTeamApi.updateOrganizationTeam(this.organizationId, this.teamId(), data)
         );

         if (!response.success) {
            this.teamValidations.set(Validator.responseToMessages(response.messages));
            this.state.siteMessage.value = {
               text: `Team could not be ${isNew ? 'created' : 'updated'}. Check the validation messages on each field`,
               type: MessageTypes.Warning
            };
            return;
         }

         this.searchTeams();
         this.createUpdateTeamModalOpen.set(false);
         this.state.siteMessage.value = {
            text: `Team ${isNew ? 'created' : 'updated'} successfully`,
            type: MessageTypes.Success
         };
      } finally {
         this.loading.set(false);
      }
   }

   public cleanValidation(key: string): void {
      Validator.cleanSignal(key, this.teamValidations);
   }

   public async deleteTeam(): Promise<void> {
      if (this.loading()) {
         return;
      }

      try {
         this.loading.set(true);

         const response = await firstValueFrom(
            this.organizationTeamApi.deleteOrganizationTeam(this.organizationId, this.teamDeleteId())
         );

         if (!response.success) {
            return;
         }

         this.searchTeams();
         this.deleteTeamModalOpen.set(false);
         this.state.siteMessage.value = {
            text: 'Team deleted successfully',
            type: MessageTypes.Success
         };
      } finally {
         this.loading.set(false);
      }
   }
}
