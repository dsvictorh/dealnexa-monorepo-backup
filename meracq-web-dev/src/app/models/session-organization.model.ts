import { BaseModel, PropObject } from './base.model';

export class SessionOrganization extends BaseModel {
   public readonly organizationId: string;
   public readonly ownerId: string;
   public readonly roles: string[];
   public readonly permissions: string[];

   public constructor(data?: PropObject) {
      super();
      this.init(data, {
         organizationId: [String],
         ownerId: [String],
         roles: [String, { isArray: true }],
         permissions: [String, { isArray: true }]
      });
   }
}
