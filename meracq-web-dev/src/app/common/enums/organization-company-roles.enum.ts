import { Option } from '../interfaces';

export enum OrganizationCompanyRoles {
   None,
   Write,
   Read
}

export const organizationCompanyRoleLabels: Record<OrganizationCompanyRoles, string> = {
   [OrganizationCompanyRoles.None]: 'None',
   [OrganizationCompanyRoles.Write]: 'Write',
   [OrganizationCompanyRoles.Read]: 'Read'
};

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
