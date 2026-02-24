import { ListPaginatedDto } from '../pagination/pagination.dtos';

export type FilterOrganizationTeamDto = {
   search?: string;
   excludedCompanyId?: number;
} & ListPaginatedDto;

export type GetOrganizationTeamDto = {
   id: number;
   name: string;
};

export type InsertUpdateOrganizationTeamDto = {
   name: string;
};
