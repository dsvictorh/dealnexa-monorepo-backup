export type GetUserOrganizationDto = {
   id: number;
   name: string;
   url: string;
   appUserId: number;
   organizationRoleId?: number;
};

export type InsertUpdateOrganizationDto = {
   name: string;
   url: string;
};
