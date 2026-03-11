import { FilterPaginatedDto } from '../pagination/pagination.dtos';

export class AppUserValidations {
   public static readonly INTERNAL_USERNAME_MAX_LENGTH = 50;
   public static readonly INTERNAL_USERNAME_POLICY = /^([a-z0-9]+\.)*[a-z0-9]+$/;
}

export type FilterAppUserDto = {
   excludedOrganizationId?: number;
   excludedDealId?: number;
} & FilterPaginatedDto;

export type GetAppUserDto = {
   id: number;
   username: string;
   authId: string;
   authName: string;
   authEmail: string;
};

export type UpdateAppUserUsernameDto = {
   username: string;
};
