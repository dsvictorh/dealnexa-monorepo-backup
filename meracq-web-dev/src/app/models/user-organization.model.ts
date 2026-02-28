import { OrganizationRoles } from '@meracq/common/enums';

import { AppUser } from './app-user.model';
import { BaseModel, PropObject } from './base.model';

export class UserOrganization extends BaseModel {
   public readonly id: number;
   public readonly name: string;
   public readonly url: string;
   public readonly appUser: AppUser;
   public readonly createdOn: Date;
   public readonly organizationRole?: OrganizationRoles;

   public constructor(data?: PropObject) {
      super();
      this.init(data, {
         id: [Number],
         name: [String],
         url: [String],
         appUser: [AppUser],
         createdOn: [Date],
         organizationRole: [Number]
      });
   }
}
