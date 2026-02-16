import { AppUser } from './app-user.model';
import { BaseModel, PropObject } from './base.model';
import { OrganizationRole } from './organization-role.model';

export class OrganizationMember extends BaseModel {
   public readonly id: number;
   public readonly appUser: AppUser;
   public readonly organizationRole: OrganizationRole;
   public readonly isSuspended: boolean;

   public constructor(data?: PropObject) {
      super();
      this.init(data, {
         id: [Number],
         appUser: [AppUser],
         organizationRole: [OrganizationRole],
         isSuspended: [Boolean]
      });
   }
}
