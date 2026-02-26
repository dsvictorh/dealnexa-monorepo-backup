import { ChangeDetectionStrategy, Component, input } from '@angular/core';

import { LevelColor } from '@meracq/common/interfaces';

@Component({
   selector: 'meracq-chip',
   standalone: false,
   templateUrl: './chip.component.html',
   styleUrl: './chip.component.less',
   changeDetection: ChangeDetectionStrategy.OnPush,
   host: {
      '[class]': 'color()'
   }
})
export class ChipComponent {
   public readonly text = input.required<string>();
   public readonly color = input<LevelColor>('neutral');
}
