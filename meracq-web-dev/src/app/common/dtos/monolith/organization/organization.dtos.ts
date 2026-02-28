import { GetAppUserDto } from '../app-user/app-user.dtos';

export type GetUserOrganizationDto = {
   id: number;
   name: string;
   url: string;
   appUser: GetAppUserDto;
   createdOn: string;
   organizationRoleId?: number;
};

export type InsertUpdateOrganizationDto = {
   name: string;
   url: string;
};
