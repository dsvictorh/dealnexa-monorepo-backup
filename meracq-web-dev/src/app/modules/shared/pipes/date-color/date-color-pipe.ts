import { Pipe, PipeTransform } from '@angular/core';

import { addDays, format, parse } from 'date-fns';

import { LevelColor } from '@meracq/common/interfaces';

@Pipe({
   name: 'dateColor',
   standalone: false
})
export class DateColorPipe implements PipeTransform {
   public transform(value: Date): LevelColor {
      const date = parse(format(value, 'MM/dd/yyyy'), 'MM/dd/yyyy', new Date());
      const now = parse(format(Date.now(), 'MM/dd/yyyy'), 'MM/dd/yyyy', new Date());

      if (date == now) {
         return 'warning';
      }

      if (date < now) {
         return 'danger';
      }

      if (date < addDays(now, 7)) {
         return 'info';
      }

      return 'neutral';
   }
}
