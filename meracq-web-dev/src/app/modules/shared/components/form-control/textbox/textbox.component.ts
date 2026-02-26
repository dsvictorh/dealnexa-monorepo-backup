import { ChangeDetectionStrategy, Component, input } from '@angular/core';

import { FormControlBase } from '../form-control.base';

@Component({
   selector: 'meracq-textbox',
   standalone: false,
   templateUrl: './textbox.component.html',
   styleUrl: './textbox.component.less',
   changeDetection: ChangeDetectionStrategy.OnPush
})
export class TextboxComponent extends FormControlBase<string | number> {
   public readonly type = input.required<'email' | 'number' | 'password' | 'search' | 'tel' | 'text' | 'url'>();
   public readonly placeholder = input<string>();
   public readonly maxLength = input<number>();
   public readonly min = input<number>();
   public readonly max = input<number>();
   public readonly icon = input<string>();

   public override getEventValue(e: Event): string | number {
      const value = (e.target as HTMLInputElement).value;

      if (this.type() == 'number') {
         const parsed = parseFloat(value);
         return !isNaN(parsed) ? parsed : null;
      }

      return value;
   }
}
