import { ListPaginatedDto } from '../pagination/list-paginated.dto';

export type FilterAppUserDto = {
   search: string;
   excludedOrganizationId?: number;
} & ListPaginatedDto;
