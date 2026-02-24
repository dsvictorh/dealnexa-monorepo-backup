export type GetPaginatedDto<T> = {
   items: T[];
   page: GetQueryPageDto;
};

export type GetQueryPageDto = {
   count: number;
   pages: number;
   current: number;
   size: number;
};

export type FilterPaginatedDto = {
   search?: string;
   page?: number;
   size?: number;
};
