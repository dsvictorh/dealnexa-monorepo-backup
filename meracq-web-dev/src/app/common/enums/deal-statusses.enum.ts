import { Option } from '../interfaces';

export enum DealStatusses {
   None,
   Active,
   Paused,
   Discontinued,
   Archived
}

export const dealStatusOptions: Option<DealStatusses>[] = [
   {
      label: 'Active',
      value: DealStatusses.Active
   },
   {
      label: 'Paused',
      value: DealStatusses.Paused
   },
   {
      label: 'Discontinued',
      value: DealStatusses.Discontinued
   },
   {
      label: 'Archived',
      value: DealStatusses.Archived
   }
];
