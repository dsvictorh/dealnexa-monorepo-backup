import { ListPaginatedDto } from '../pagination/pagination.dtos';

export type FilterCompanyDto = {
   search: string;
} & ListPaginatedDto;

export type GetCompanyDto = {
   id: number;
   name: string;
   url: string;
};

export type InsertUpdateCompanyDto = {
   name: string;
   url: string;
};
