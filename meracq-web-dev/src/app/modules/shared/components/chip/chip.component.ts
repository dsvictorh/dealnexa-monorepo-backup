import { ChangeDetectionStrategy, Component, input } from '@angular/core';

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
   public readonly color = input<'neutral' | 'info' | 'success' | 'warning' | 'danger'>('neutral');
}
