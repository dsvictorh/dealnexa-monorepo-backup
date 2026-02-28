import { Pipe, PipeTransform } from '@angular/core';

import { DealPriorities, dealPriorityColors } from '@meracq/common/enums';
import { LevelColor } from '@meracq/common/interfaces';
import { Deal } from '@meracq/models';

@Pipe({
   name: 'priorityColor',
   standalone: false
})
export class PriorityColorPipe implements PipeTransform {
   public transform(value: Deal): LevelColor {
      return dealPriorityColors[value.dealPriority.id as DealPriorities] ?? 'neutral';
   }
}
