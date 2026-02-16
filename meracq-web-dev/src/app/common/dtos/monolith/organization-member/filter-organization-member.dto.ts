import { ListPaginatedDto } from '../pagination/list-paginated.dto';

export type FilterOrganizationMemberDto = {
   search: string;
} & ListPaginatedDto;
