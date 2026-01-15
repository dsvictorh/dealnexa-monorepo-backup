import { BaseModel, PropObject } from './base.model';
import { SessionOrganization } from './session-organization.model';

export class Session extends BaseModel {
   public readonly userId: string;
   public readonly fullName: string;
   public readonly email: string;
   public readonly emailVerified: boolean;
   public readonly picture: string;
   public readonly organizations: Record<string, SessionOrganization>;
   public readonly expiration: number;
   public readonly accessToken: string;

   public constructor(data?: PropObject) {
      super();
      this.init(data, {
         userId: [String],
         fullName: [String],
         email: [Number],
         emailVerified: [Boolean],
         picture: [String],
         organizations: [SessionOrganization, { isDictionary: true }],
         expiration: [Number],
         accessToken: [String]
      });
   }
}
