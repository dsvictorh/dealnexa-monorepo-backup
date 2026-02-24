import { GetAppUserDto } from '../app-user/app-user.dtos';
import { GetOrganizationRoleDto } from '../organization-role/organization-role.dtos';
import { ListPaginatedDto } from '../pagination/pagination.dtos';

export type FilterOrganizationMemberDto = {
   search: string;
   isSuspended?: boolean;
   excludedCompanyId?: number;
} & ListPaginatedDto;

export type GetOrganizationMemberDto = {
   id: number;
   appUser: GetAppUserDto;
   organizationRole: GetOrganizationRoleDto;
   isSuspended: boolean;
};

export type InsertOrganizationMemberDto = {
   appUserId: number;
   organizationRoleId: number;
};

export type UpdateOrganizationMemberDto = {
   organizationRoleId: number;
   isSuspended: boolean;
};
