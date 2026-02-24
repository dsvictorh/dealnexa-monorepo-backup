import { GetOrganizationCompanyRoleDto } from '../organization-company-role/organization-company-role.dtos';
import { GetOrganizationMemberDto } from '../organization-member/organization-member.dtos';
import { ListPaginatedDto } from '../pagination/pagination.dtos';

export type FilterOrganizationCompanyMemberDto = {
   search: string;
} & ListPaginatedDto;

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
