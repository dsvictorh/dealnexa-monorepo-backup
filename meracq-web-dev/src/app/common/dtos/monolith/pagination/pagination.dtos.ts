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

export type ListPaginatedDto = {
   page?: number;
   size?: number;
};
