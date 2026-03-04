import { Option } from '../interfaces';

export enum DealMilestoneStatuses {
   None,
   NotStarted,
   InProgress,
   Blocked,
   Done,
   Canceled
}

export const dealMilestoneStatusOptions: Option<DealMilestoneStatuses>[] = [
   {
      label: 'Not Started',
      value: DealMilestoneStatuses.NotStarted
   },
   {
      label: 'In Progress',
      value: DealMilestoneStatuses.InProgress
   },
   {
      label: 'Blocked',
      value: DealMilestoneStatuses.Blocked
   },
   {
      label: 'Done',
      value: DealMilestoneStatuses.Done
   },
   {
      label: 'Canceled',
      value: DealMilestoneStatuses.Canceled
   }
];
