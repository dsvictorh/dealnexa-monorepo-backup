import { AppUser } from './app-user.model';
import { BaseModel, PropObject } from './base.model';
import { DealTaskStatus } from './deal-task-status.model';

export class DealTask extends BaseModel {
   public readonly id: number;
   public readonly name: string;
   public readonly notes?: string;
   public readonly dueDate: Date;
   public readonly dealTaskStatus: DealTaskStatus;
   public readonly updatedByAppUser: AppUser;
   public readonly updatedOn: Date;

   public constructor(data?: PropObject) {
      super();
      this.init(data, {
         id: [Number],
         name: [String],
         notes: [String],
         dueDate: [Date, { isDateOnly: true }],
         dealTaskStatus: [DealTaskStatus],
         updatedByAppUser: [AppUser],
         updatedOn: [Date]
      });
   }
}
