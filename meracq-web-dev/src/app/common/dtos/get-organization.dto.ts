export type GetOrganizationDto = {
   id: number;
   name: string;
   url: string;
   authId: string;
   activeSeats: number;
   inactiveSeats: number;
   createdAt: string;
   organizationRoleId?: number;
};
