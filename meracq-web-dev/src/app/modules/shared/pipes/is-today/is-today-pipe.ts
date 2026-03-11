import { Pipe, PipeTransform } from '@angular/core';

import { format } from 'date-fns';

@Pipe({
   name: 'isToday',
   standalone: false
})
export class IsTodayPipe implements PipeTransform {
   public transform(value: string | number | Date): boolean {
      return format(new Date(value), 'MM/dd/yyyy') == format(new Date(), 'MM/dd/yyyy');
   }
}
