import { GetQueryPageDto } from './get-query-page.dto';

export type GetPaginatedDto<T> = {
   items: T[];
   page: GetQueryPageDto;
};
