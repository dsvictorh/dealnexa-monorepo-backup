import { GetAppUserDto } from '../app-user/app-user.dtos';
import { GetDealIndustryDto } from '../deal-industry/deal-industry.dtos';
import { GetDealPriorityDto } from '../deal-priority/deal-priority.dtos';
import { GetDealProgressDto } from '../deal-progress/deal-progress.dtos';
import { GetDealStatusDto } from '../deal-status/deal-status.dtos';
import { GetOrganizationCompanyDto } from '../organization-company/organization-company.dtos';
import { GetOrganizationCompanyRoleDto } from '../organization-company-role/organization-company-role.dtos';
import { GetOrganizationMemberDto } from '../organization-member/organization-member.dtos';
import { GetOrganizationRoleDto } from '../organization-role/organization-role.dtos';
import { GetOrganizationTeamDto } from '../organization-team/organization-team.dtos';

export type FilterUserDealsDto = {
   dealStatusId: number[];
};

export type GetDealOrganizationMemberDto = {
   organizationRole: GetOrganizationRoleDto;
   organizationCompanyRole: GetOrganizationCompanyRoleDto;
   organizationTeam?: GetOrganizationTeamDto;
} & GetAppUserDto;

export type GetDealDto = {
   id: number;
   name: string;
   sellerName?: string;
   evRangeLow: number;
   evRangeHigh: number;
   targetCloseDate: string;
   createdOn: string;
   organizationMember: GetOrganizationMemberDto;
   organizationCompany: GetOrganizationCompanyDto;
   dealPriority: GetDealPriorityDto;
   dealIndustry: GetDealIndustryDto;
   dealProgress: GetDealProgressDto;
   dealStatus: GetDealStatusDto;
};

export type GetUserDealDto = {
   id: number;
   name: string;
   evRangeLow: number;
   createdOn: string;
   organizationMember: GetOrganizationMemberDto;
   organizationCompany: GetOrganizationCompanyDto;
   dealPriority: GetDealPriorityDto;
   dealProgress: GetDealProgressDto;
   dealStatus: GetDealStatusDto;
};

export type GetDealUserDto = {
   dealUserId: number;
} & GetAppUserDto;

export type InsertDealUserDto = {
   appUserId: number;
};

export type GetWorkspaceDealDto = {
   isDealOwner: boolean;
   organizationCompleRole: GetOrganizationCompanyRoleDto;
   dealPermissions: number[];
} & GetDealDto;

export type InsertDealDto = {
   name: string;
   sellerName?: string;
   evRangeLow: number;
   evRangeHigh: number;
   organizationMemberId: number;
   organizationCompanyId: number;
   dealIndustryId: number;
   dealPriorityId: number;
   targetCloseDate: string;
};

export type UpdateDealInfoDto = {
   name: string;
   sellerName?: string;
   evRangeLow: number;
   evRangeHigh: number;
   organizationMemberId: number;
   dealIndustryId: number;
   dealPriorityId: number;
   targetCloseDate: string;
};

export type UpdateDealFinancialsDto = {
   evRangeLow: number;
   evRangeHigh: number;
   potentialEvRangeLow?: number;
   potentialEvRangeHigh?: number;
   estimatedRevenue?: number;
   estimatedEbitda?: number;
};
