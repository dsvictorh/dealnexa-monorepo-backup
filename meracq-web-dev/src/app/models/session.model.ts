import { BaseModel, PropObject } from './base.model';

export class Session extends BaseModel {
   public readonly id: string;
   public readonly fullName: string;
   public readonly email: string;
   public readonly emailVerified: boolean;
   public readonly expiration: number;
   public readonly accessToken: string;

   public constructor(data?: PropObject) {
      super();
      this.init(data, {
         userId: [String],
         fullName: [String],
         email: [Number],
         emailVerified: [Boolean],
         expiration: [Number],
         accessToken: [String]
      });
   }
}
