import { GetAppUserDto } from '../app-user/app-user.dtos';
import { GetOrganizationRoleDto } from '../organization-role/organization-role.dtos';
import { FilterPaginatedDto } from '../pagination/pagination.dtos';

export type FilterOrganizationMemberDto = {
   isSuspended?: boolean;
   excludedCompanyId?: number;
} & FilterPaginatedDto;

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
