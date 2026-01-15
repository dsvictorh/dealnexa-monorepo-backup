export type IdToken = {
   sub: string;
   name: string;
   email: string;
   email_verified: boolean;
   picture: string;
   organizations: Record<
      string,
      {
         organization_id: string;
         owner_id: string;
         roles: string[];
         permissions: string[];
      }
   >;
   exp: number;
};
