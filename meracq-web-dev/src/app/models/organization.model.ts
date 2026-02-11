import { OrganizationRoles } from '@meracq/common/enums';

import { BaseModel, PropObject } from './base.model';

export class Organization extends BaseModel {
   public readonly id: number;
   public readonly name: string;
   public readonly url: string;
   public readonly authId: string;
   public readonly activeSeats: number;
   public readonly inactiveSeats: number;
   public readonly createdAt: Date;
   public readonly organizationRole: OrganizationRoles;

   public constructor(data?: PropObject) {
      super();
      this.init(data, {
         id: [Number],
         name: [String],
         url: [String],
         authId: [String],
         activeSeats: [Number],
         inactiveSeats: [Number],
         createdAt: [Date],
         organizationRole: [Number]
      });
   }
}
