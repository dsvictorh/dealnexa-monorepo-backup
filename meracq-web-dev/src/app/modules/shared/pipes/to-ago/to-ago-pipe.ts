import { Pipe, PipeTransform } from '@angular/core';

import { differenceInDays, differenceInHours, differenceInMinutes, format } from 'date-fns';

@Pipe({
   name: 'toAgo',
   standalone: false
})
export class ToAgoPipe implements PipeTransform {
   public transform(value: Date): string {
      const now = new Date();
      const days = differenceInDays(now, value);

      if (days >= 30) {
         return format(value, 'MM/dd/yyyy');
      }

      if (days >= 1) {
         return `${days} day${days != 1 ? 's' : ''} ago`;
      }

      const hours = differenceInHours(now, value);
      if (hours >= 1) {
         return `${hours} hour${hours != 1 ? 's' : ''} ago`;
      }

      const minutes = differenceInMinutes(now, value);
      if (minutes >= 1) {
         return `${minutes} min${minutes != 1 ? 's' : ''} ago`;
      }

      return 'Now';
   }
}
