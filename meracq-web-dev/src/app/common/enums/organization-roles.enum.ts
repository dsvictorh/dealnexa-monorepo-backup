export enum OrganizationRoles {
   None,
   Admin,
   Member
}

export const organizationRoleOptions: { label: string; value: OrganizationRoles }[] = [
   {
      label: 'Member',
      value: OrganizationRoles.Member
   },
   {
      label: 'Admin',
      value: OrganizationRoles.Admin
   }
];
