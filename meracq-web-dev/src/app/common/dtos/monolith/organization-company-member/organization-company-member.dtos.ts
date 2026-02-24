import { GetOrganizationCompanyRoleDto } from '../organization-company-role/organization-company-role.dtos';
import { GetOrganizationMemberDto } from '../organization-member/organization-member.dtos';

export type GetOrganizationCompanyMemberDto = {
   id: number;
   organizationMember: GetOrganizationMemberDto;
   organizationCompanyRole: GetOrganizationCompanyRoleDto;
};

export type InsertOrganizationCompanyMemberDto = {
   organizationMemberId: number;
   organizationCompanyRoleId: number;
};

export type UpdateOrganizationCompanyMemberDto = {
   organizationCompanyRoleId: number;
};
