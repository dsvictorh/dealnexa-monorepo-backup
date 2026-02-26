import { GetOrganizationCompanyRoleDto } from '../organization-company-role/organization-company-role.dtos';
import { GetOrganizationMemberDto } from '../organization-member/organization-member.dtos';

export type GetOrganizationTeamMemberDto = {
   id: number;
   organizationCompanyRole: GetOrganizationCompanyRoleDto;
   organizationMember: GetOrganizationMemberDto;
};

export type InsertOrganizationTeamMemberDto = {
   organizationMemberId?: number;
   organizationCompanyRoleId?: number;
};

export type UpdateOrganizationTeamMemberDto = {
   organizationCompanyRoleId?: number;
};
