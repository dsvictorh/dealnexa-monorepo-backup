import { ListPaginatedDto } from '../pagination/pagination.dtos';

export type FilterOrganizationCompanyDto = {
   search: string;
} & ListPaginatedDto;

export type GetOrganizationCompanyDto = {
   id: number;
   name: string;
};

export type InsertUpdateOrganizationCompanyDto = {
   name: string;
};
