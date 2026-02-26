import { Pipe, PipeTransform } from '@angular/core';

import { format } from 'numerable';

@Pipe({
   name: 'toMoney',
   standalone: false
})
export class ToMoneyPipe implements PipeTransform {
   public transform(value: number | string): string {
      return `$${format(value, '0.#a')}`;
   }
}
