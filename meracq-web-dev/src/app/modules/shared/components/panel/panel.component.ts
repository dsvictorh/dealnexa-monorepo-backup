import { ChangeDetectionStrategy, Component, contentChild, input } from '@angular/core';

import { PanelControlsDirective } from './panel-controls/panel-controls.directive';

@Component({
   selector: 'meracq-panel',
   standalone: false,
   templateUrl: './panel.component.html',
   styleUrl: './panel.component.less',
   host: {
      '[class]': 'type()',
      '[class.with-controls]': 'controls() != null'
   },
   changeDetection: ChangeDetectionStrategy.OnPush
})
export class PanelComponent {
   public readonly type = input<'normal' | 'slim' | 'spaceless'>('normal');

   public readonly controls = contentChild(PanelControlsDirective);
}
