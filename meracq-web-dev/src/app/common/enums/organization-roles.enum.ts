import { Option } from '../interfaces';

export enum OrganizationRoles {
   None,
   Admin,
   Member
}

export const organizationRoleOptions: Option<OrganizationRoles>[] = [
   {
      label: 'Member',
      value: OrganizationRoles.Member
   },
   {
      label: 'Admin',
      value: OrganizationRoles.Admin
   }
];
