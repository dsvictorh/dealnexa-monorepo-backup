import { Directive, inject } from '@angular/core';

import { PanelComponent } from '../panel.component';

@Directive({
   selector: 'meracq-panel-controls',
   standalone: false
})
export class PanelControlsDirective {
   private readonly panel = inject(PanelComponent, { optional: true });
   public constructor() {
      if (this.panel == null) {
         throw new Error('Directive meracq-panel-controls can only be used inside component meracq-panel');
      }
   }
}
