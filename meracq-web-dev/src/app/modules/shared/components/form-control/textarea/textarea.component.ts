import { ChangeDetectionStrategy, Component, input } from '@angular/core';

import { FormControlBase } from '../form-control.base';

@Component({
   selector: 'meracq-textarea',
   standalone: false,
   templateUrl: './textarea.component.html',
   styleUrl: './textarea.component.less',
   changeDetection: ChangeDetectionStrategy.OnPush
})
export class TextareaComponent extends FormControlBase<string> {
   public readonly placeholder = input<string>();
   public readonly maxLength = input<number>();

   public override getEventValue(e: Event): string {
      return (e.target as HTMLInputElement).value;
   }
}
