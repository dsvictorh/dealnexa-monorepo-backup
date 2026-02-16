import { GetAppUserDto } from '../app-user/get-app-user.dto';
import { GetOrganizationRoleDto } from '../organization-role/get-organization-role.dto';

export type GetOrganizationMemberDto = {
   id: number;
   appUser: GetAppUserDto;
   organizationRole: GetOrganizationRoleDto;
   isSuspended: boolean;
};
