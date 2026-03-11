import { LevelColor, Option } from '../interfaces';

export enum DealTaskStatuses {
   None,
   NotStarted,
   InProgress,
   Blocked,
   Done,
   Canceled
}

export const dealTaskStatusOptions: Option<DealTaskStatuses>[] = [
   {
      label: 'Not Started',
      value: DealTaskStatuses.NotStarted
   },
   {
      label: 'In Progress',
      value: DealTaskStatuses.InProgress
   },
   {
      label: 'Blocked',
      value: DealTaskStatuses.Blocked
   },
   {
      label: 'Done',
      value: DealTaskStatuses.Done
   },
   {
      label: 'Canceled',
      value: DealTaskStatuses.Canceled
   }
];

export const dealTaskStatusColors: Record<DealTaskStatuses, LevelColor> = {
   [DealTaskStatuses.None]: 'empty',
   [DealTaskStatuses.NotStarted]: 'warning',
   [DealTaskStatuses.InProgress]: 'info',
   [DealTaskStatuses.Blocked]: 'danger',
   [DealTaskStatuses.Done]: 'success',
   [DealTaskStatuses.Canceled]: 'neutral'
};
