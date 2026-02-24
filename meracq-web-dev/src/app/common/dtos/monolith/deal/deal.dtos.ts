import { GetDealIndustryDto } from '../deal-industry/deal-industry.dtos';
import { GetDealPriorityDto } from '../deal-priority/deal-priority.dtos';
import { GetDealProgressDto } from '../deal-progress/deal-progress.dtos';
import { GetDealStatusDto } from '../deal-status/deal-status.dtos';
import { GetOrganizationCompanyDto } from '../organization-company/organization-company.dtos';
import { GetOrganizationCompanyRoleDto } from '../organization-company-role/organization-company-role.dtos';
import { GetOrganizationMemberDto } from '../organization-member/organization-member.dtos';

export type FilterUserDealsDto = {
   dealStatusId: number[];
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
};

export type GetWorkspaceDealDto = {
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
   organizationCompleRole: GetOrganizationCompanyRoleDto;
   dealPermissions: number[];
};

export type InsertUpdateDealDto = {
   dealId: number;
   name: string;
   sellerName?: string;
   evRangeLow: number;
   evRangeHigh: number;
   organizationMemberId: number;
   organizationCompanyId: number;
   dealIndustryId: number;
   dealPriorityId: number;
   targetCloseDate: Date;
};
