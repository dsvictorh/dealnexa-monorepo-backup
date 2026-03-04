import { Option } from '../interfaces';

export enum DealStatuses {
   None,
   Active,
   Paused,
   Discontinued,
   Archived
}

export const dealStatusOptions: Option<DealStatuses>[] = [
   {
      label: 'Active',
      value: DealStatuses.Active
   },
   {
      label: 'Paused',
      value: DealStatuses.Paused
   },
   {
      label: 'Discontinued',
      value: DealStatuses.Discontinued
   },
   {
      label: 'Archived',
      value: DealStatuses.Archived
   }
];
