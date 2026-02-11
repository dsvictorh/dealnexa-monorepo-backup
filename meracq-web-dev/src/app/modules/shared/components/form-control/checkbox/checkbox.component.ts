import { ChangeDetectionStrategy, Component, computed, input } from '@angular/core';

import { FormUnlabeledControlBase } from '../form-control.base';

@Component({
   selector: 'meracq-checkbox',
   standalone: false,
   templateUrl: './checkbox.component.html',
   styleUrl: './checkbox.component.less',
   changeDetection: ChangeDetectionStrategy.OnPush
})
export class CheckboxComponent extends FormUnlabeledControlBase<boolean> {
   public readonly error = input<boolean>(false);

   public readonly checkboxTabIndex = computed(() => {
      if (this.disabled()) {
         return null;
      }

      return this.tabIndex() ?? 0;
   });

   public override getEventValue(e: Event): boolean {
      const value = (e.target as HTMLInputElement).checked;
      return value;
   }

   public triggerClick(e: Event): void {
      const checkbox = e.target as HTMLInputElement;
      checkbox.click();
      setTimeout(() => {
         checkbox.focus();
      }, 0);
   }
}
