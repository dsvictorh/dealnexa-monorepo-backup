import { Pipe, PipeTransform } from '@angular/core';

import { DealPriorities,dealTaskStatusColors } from '@meracq/common/enums';
import { LevelColor } from '@meracq/common/interfaces';
import { DealTask } from '@meracq/models';

@Pipe({
   name: 'taskStatusColor',
   standalone: false
})
export class TaskStatusColorPipe implements PipeTransform {
   public transform(value: DealTask): LevelColor {
      return dealTaskStatusColors[value.dealTaskStatus.id as DealPriorities] ?? 'empty';
   }
}
