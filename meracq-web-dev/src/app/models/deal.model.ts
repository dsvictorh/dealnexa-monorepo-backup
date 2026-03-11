import { BaseModel, PropObject } from './base.model';
import { DealIndustry } from './deal-industry.model';
import { DealPriority } from './deal-priority.model';
import { DealProgress } from './deal-progress.model';
import { DealStatus } from './deal-status.model';
import { OrganizationCompany } from './organization-company.model';
import { OrganizationMember } from './organization-member.model';

export class Deal extends BaseModel {
   public readonly id: number;
   public readonly name: string;
   public readonly sellerName?: string;
   public readonly evRangeLow: number;
   public readonly evRangeHigh: number;
   public readonly potentialEvRangeLow?: number;
   public readonly potentialEvRangeHigh?: number;
   public readonly estimatedRevenue: number;
   public readonly estimatedEbitda: number;
   public readonly targetCloseDate: Date;
   public readonly createdOn: Date;
   public readonly organizationMember: OrganizationMember;
   public readonly organizationCompany: OrganizationCompany;
   public readonly dealPriority: DealPriority;
   public readonly dealIndustry: DealIndustry;
   public readonly dealProgress: DealProgress;
   public readonly dealStatus: DealStatus;

   public constructor(data?: PropObject) {
      super();
      this.init(data, {
         id: [Number],
         name: [String],
         sellerName: [String],
         evRangeLow: [Number],
         evRangeHigh: [Number],
         potentialEvRangeLow: [Number],
         potentialEvRangeHigh: [Number],
         estimatedRevenue: [Number],
         estimatedEbitda: [Number],
         targetCloseDate: [Date, { isDateOnly: true }],
         createdOn: [Date],
         organizationMember: [OrganizationMember],
         organizationCompany: [OrganizationCompany],
         dealPriority: [DealPriority],
         dealIndustry: [DealIndustry],
         dealProgress: [DealProgress],
         dealStatus: [DealStatus]
      });
   }
}
