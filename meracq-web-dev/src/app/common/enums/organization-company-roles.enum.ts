export enum OrganizationCompanyRoles {
   None,
   Write,
   Read
}

export const organizationCompanyRoleOptions: { label: string; value: OrganizationCompanyRoles }[] = [
   {
      label: 'Read',
      value: OrganizationCompanyRoles.Read
   },
   {
      label: 'Write',
      value: OrganizationCompanyRoles.Write
   }
];
