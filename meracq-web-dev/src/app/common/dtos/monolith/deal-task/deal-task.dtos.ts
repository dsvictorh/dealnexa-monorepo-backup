import { GetAppUserDto } from '../app-user/app-user.dtos';
import { GetDealTaskStatusDto } from '../deal-task-status/deal-task-status.dtos';

export type GetDealTaskDto = {
   id: number;
   name: string;
   notes?: string;
   dueDate: string;
   dealTaskStatus: GetDealTaskStatusDto;
   updatedByAppUser: GetAppUserDto;
   updatedOn: string;
};

export type InsertUpdateDealTaskDto = {
   name: string;
   notes?: string;
   dueDate: string;
   dealTaskStatusId: number;
};
