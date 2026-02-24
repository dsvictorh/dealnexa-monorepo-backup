import { FilterPaginatedDto } from '../pagination/pagination.dtos';

export type FilterOrganizationTeamDto = {
   excludedCompanyId?: number;
} & FilterPaginatedDto;

export type GetOrganizationTeamDto = {
   id: number;
   name: string;
};

export type InsertUpdateOrganizationTeamDto = {
   name: string;
};
