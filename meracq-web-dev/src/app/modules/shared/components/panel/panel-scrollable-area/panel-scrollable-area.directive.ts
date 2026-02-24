import { Directive, inject } from '@angular/core';

import { PanelComponent } from '../panel.component';

@Directive({
   selector: 'meracq-panel-scrollable-area',
   standalone: false
})
export class PanelScrollableAreaDirective {
   private readonly column = inject(PanelComponent, { optional: true });
   public constructor() {
      if (this.column == null) {
         throw new Error('Directive meracq-panel-scrollable-area can only be used inside component meracq-panel');
      }
   }
}
