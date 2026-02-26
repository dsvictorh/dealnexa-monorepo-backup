import { Pipe, PipeTransform } from '@angular/core';

import { format } from 'date-fns';

@Pipe({
   name: 'toDisplayDate',
   standalone: false
})
export class ToDisplayDatePipe implements PipeTransform {
   public transform(value: Date): string {
      return format(value, 'MM/dd/yyyy');
   }
}
