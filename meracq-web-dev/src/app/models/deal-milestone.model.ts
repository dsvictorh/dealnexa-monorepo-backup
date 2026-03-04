import { AppUser } from './app-user.model';
import { BaseModel, PropObject } from './base.model';
import { DealMilestoneStatus } from './deal-milestone-status.model';

export class DealMilestone extends BaseModel {
   public readonly id: number;
   public readonly name: string;
   public readonly notes?: string;
   public readonly dueDate: Date;
   public readonly dealMilestoneStatus: DealMilestoneStatus;
   public readonly updateByAppUser: AppUser;
   public readonly updatedOn: Date;

   public constructor(data?: PropObject) {
      super();
      this.init(data, {
         id: [Number],
         notes: [String],
         sellerName: [String],
         dueDate: [Date, { isDateOnly: true }],
         dealMilestoneStatus: [DealMilestoneStatus],
         updateByAppUser: [AppUser],
         updatedOn: [Date]
      });
   }
}
