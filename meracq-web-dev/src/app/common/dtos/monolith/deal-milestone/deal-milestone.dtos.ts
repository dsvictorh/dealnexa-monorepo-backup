import { GetAppUserDto } from '../app-user/app-user.dtos';
import { GetDealMilestoneStatusDto } from '../deal-milestone-status/deal-status-status.dtos';

export type GetDealMilestoneDto = {
   id: number;
   name: string;
   notes?: string;
   dueDate: string;
   dealMilestoneStatus: GetDealMilestoneStatusDto;
   updatedByAppUser: GetAppUserDto;
   updatedOn: string;
};

export type InsertUpdateDealMilestoneDto = {
   name: string;
   notes?: string;
   dueDate: string;
   dealMilestoneStatusId: number;
};
