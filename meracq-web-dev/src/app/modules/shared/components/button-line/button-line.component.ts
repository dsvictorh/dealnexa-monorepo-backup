import { ChangeDetectionStrategy, Component, input } from '@angular/core';

@Component({
   selector: 'meracq-button-line',
   standalone: false,
   templateUrl: './button-line.component.html',
   styleUrl: './button-line.component.less',
   host: {
      '[class.strecthed-buttons]': 'stretchedButtons()'
   },
   changeDetection: ChangeDetectionStrategy.OnPush
})
export class ButtonLineComponent {
   public readonly stretchedButtons = input<boolean>(false);
}
