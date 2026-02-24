import { GetOrganizationTeamDto } from '../organization-team/organization-team.dtos';

export type GetOrganizationCompanyTeamDto = {
   id: number;
   organizationTeam: GetOrganizationTeamDto;
};

export type InsertOrganizationCompanyTeamDto = {
   organizationTeamId: number;
};
