import { BaseModel, PropObject } from './base.model';

export class AppUser extends BaseModel {
   public readonly id: number;
   public readonly username: string;
   public readonly authId: string;
   public readonly authName: string;
   public readonly authEmail: string;

   public constructor(data?: PropObject) {
      super();
      this.init(data, {
         id: [Number],
         username: [String],
         authId: [String],
         authName: [String],
         authEmail: [String]
      });
   }
}
