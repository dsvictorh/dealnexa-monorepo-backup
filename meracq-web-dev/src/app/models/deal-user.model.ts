import { AppUser } from './app-user.model';
import { PropObject } from './base.model';

export class DealUser extends AppUser {
   public readonly dealUserId: number;

   public constructor(data?: PropObject) {
      super(data);
      this.init(data, {
         dealUserId: [Number]
      });
   }
}
