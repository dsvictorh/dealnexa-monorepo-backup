import { ChangeDetectionStrategy, Component, effect, inject, input, signal } from '@angular/core';

import { firstValueFrom } from 'rxjs';

import { OrganizationCompanyTeamApi, OrganizationTeamApi } from '@meracq/apis';
import {
   GetOrganizationCompanyTeamDto,
   GetOrganizationTeamDto,
   GetPaginatedDto,
   OrganizationCompanyTeamValidator
} from '@meracq/common/dtos';
import { MessageTypes, organizationCompanyRoleOptions } from '@meracq/common/enums';
import { IMessage } from '@meracq/common/interfaces';
import { Validator } from '@meracq/common/utils';
import { OrganizationCompany, OrganizationCompanyTeam, OrganizationTeam } from '@meracq/models';
import { State } from '@meracq/state';

@Component({
   selector: 'meracq-company-teams',
   standalone: false,
   templateUrl: './company-teams.component.html',
   styleUrl: './company-teams.component.less',
   changeDetection: ChangeDetectionStrategy.OnPush
})
export class CompanyTeamsComponent {
   public readonly company = input.required<OrganizationCompany>();

   public readonly teams = signal<OrganizationCompanyTeam[]>([]);
   public readonly teamDeleteId = signal<number>(null);
   public readonly teamOrganizationTeam = signal<OrganizationTeam>(null);
   public readonly teamValidations = signal<Record<string, IMessage[]>>({});
   public readonly createTeamModalOpen = signal(false);
   public readonly deleteTeamModalOpen = signal(false);
   public readonly loading = signal(false);
   public readonly searchingUsers = signal(false);

   public readonly organizationId: number;
   public readonly organizationCompanyRoleOptions = organizationCompanyRoleOptions;

   private readonly state = inject(State);
   private readonly organizationCompanyTeamApi = inject(OrganizationCompanyTeamApi);
   private readonly organizationTeamApi = inject(OrganizationTeamApi);
   public constructor() {
      this.organizationId = this.state.activeOrganization.value.id;

      effect(() => {
         if (this.company() != null) {
            this.searchTeams();
         }
      });
   }

   public async searchOrganizationTeams(search: string): Promise<OrganizationTeam[]> {
      if (this.company() == null) {
         return [];
      }

      try {
         this.searchingUsers.set(true);
         const response = await firstValueFrom(
            this.organizationTeamApi.listOrganizationTeams(this.organizationId, {
               search,
               excludedCompanyId: this.company().id
            })
         );

         const paginatedResult = response.data as GetPaginatedDto<GetOrganizationTeamDto>;
         return paginatedResult.items.map((item) => new OrganizationTeam(item));
      } finally {
         this.searchingUsers.set(false);
      }
   }

   public async searchTeams(): Promise<void> {
      if (this.company() == null) {
         return;
      }

      try {
         this.loading.set(true);

         const response = await firstValueFrom(
            this.organizationCompanyTeamApi.listOrganizationCompanyTeams(this.organizationId, this.company().id)
         );

         if (response.success) {
            const teams = (response.data as GetOrganizationCompanyTeamDto[]).map(
               (item) => new OrganizationCompanyTeam(item)
            );
            this.teams.set(teams);
         }
      } finally {
         this.loading.set(false);
      }
   }

   public openCreateTeamModal(): void {
      this.createTeamModalOpen.set(true);
   }

   public openDeleteTeamModal(organizationCompanyTeam: OrganizationCompanyTeam): void {
      this.teamDeleteId.set(organizationCompanyTeam.id);
      this.deleteTeamModalOpen.set(true);
   }

   public handleCreateTeamModalClose(): void {
      this.teamOrganizationTeam.set(null);
      this.teamValidations.set({});
   }

   public handleDeleteTeamModalClose(): void {
      this.teamDeleteId.set(null);
   }

   public async handleCreateTeamModalSubmit(): Promise<void> {
      if (this.loading() || this.company() == null) {
         return;
      }

      try {
         this.loading.set(true);

         const data = {
            organizationTeamId: this.teamOrganizationTeam()?.id
         };

         const validations = OrganizationCompanyTeamValidator.validateInsert(data);
         if (!Validator.isValid(validations)) {
            this.teamValidations.set(validations);
            return;
         }

         const response = await firstValueFrom(
            this.organizationCompanyTeamApi.insertOrganizationCompanyTeam(this.organizationId, this.company().id, data)
         );

         if (!response.success) {
            this.teamValidations.set(Validator.responseToMessages(response.messages));
            this.state.siteMessage.value = {
               text: 'Team could not be added. Check the validation messages on each field',
               type: MessageTypes.Warning
            };
            return;
         }

         this.state.siteMessage.value = {
            text: 'Team added successfully',
            type: MessageTypes.Success
         };

         this.createTeamModalOpen.set(false);
         this.searchTeams();
      } finally {
         this.loading.set(false);
      }
   }

   public cleanValidation(key: string): void {
      Validator.cleanSignal(key, this.teamValidations);
   }

   public async deleteTeam(): Promise<void> {
      if (this.loading() || this.company() == null) {
         return;
      }

      try {
         this.loading.set(true);

         const response = await firstValueFrom(
            this.organizationCompanyTeamApi.deleteOrganizationCompanyTeam(
               this.organizationId,
               this.company().id,
               this.teamDeleteId()
            )
         );

         if (response.success) {
            this.searchTeams();
            this.deleteTeamModalOpen.set(false);
            this.state.siteMessage.value = {
               text: 'Team removed successfully from team',
               type: MessageTypes.Success
            };
         }
      } finally {
         this.loading.set(false);
      }
   }
}
