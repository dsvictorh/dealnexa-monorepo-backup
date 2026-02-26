import { Option } from '../interfaces';

export enum OrganizationCompanyRoles {
   None,
   Write,
   Read
}

export const organizationCompanyRoleOptions: Option<OrganizationCompanyRoles>[] = [
   {
      label: 'Read',
      value: OrganizationCompanyRoles.Read
   },
   {
      label: 'Write',
      value: OrganizationCompanyRoles.Write
   }
];
