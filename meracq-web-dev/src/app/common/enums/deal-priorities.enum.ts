import { LevelColor, Option } from '../interfaces';

export enum DealPriorities {
   None,
   P1,
   P2,
   P3
}

export const dealPriorityOptions: Option<DealPriorities>[] = [
   { label: 'P1', value: DealPriorities.P1 },
   { label: 'P2', value: DealPriorities.P2 },
   { label: 'P3', value: DealPriorities.P3 }
];

export const dealPriorityColors: Record<DealPriorities, LevelColor> = {
   [DealPriorities.None]: 'neutral',
   [DealPriorities.P1]: 'danger',
   [DealPriorities.P2]: 'warning',
   [DealPriorities.P3]: 'success'
};
