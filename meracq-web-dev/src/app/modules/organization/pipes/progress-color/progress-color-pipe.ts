import { Pipe, PipeTransform } from '@angular/core';

import { dealProgressColors, DealProgresses } from '@meracq/common/enums';
import { LevelColor } from '@meracq/common/interfaces';
import { Deal } from '@meracq/models';

@Pipe({
   name: 'progressColor',
   standalone: false
})
export class ProgressColorPipe implements PipeTransform {
   public transform(value: Deal): LevelColor {
      return dealProgressColors[value.dealProgress.id as DealProgresses] ?? 'neutral';
   }
}
