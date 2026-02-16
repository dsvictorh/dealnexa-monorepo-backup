import { OrganizationRoles } from '@meracq/common/enums';

import { BaseModel, PropObject } from './base.model';

export class UserOrganization extends BaseModel {
   public readonly id: number;
   public readonly name: string;
   public readonly url: string;
   public readonly appUserId: number;
   public readonly organizationRole: OrganizationRoles;

   public constructor(data?: PropObject) {
      super();
      this.init(data, {
         id: [Number],
         name: [String],
         url: [String],
         appUserId: [Number],
         organizationRole: [Number]
      });
   }
}
