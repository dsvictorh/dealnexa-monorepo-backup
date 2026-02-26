import { ChangeDetectionStrategy, Component, computed, input, ViewEncapsulation } from '@angular/core';

import { messageTypeColors, messageTypeIcons } from '@meracq/common/enums';
import { IFormControl, IUnlabeledFormControl } from '@meracq/common/interfaces';

@Component({
   selector: 'meracq-form-control',
   standalone: false,
   templateUrl: './form-control.component.html',
   styleUrl: './form-control.component.less',
   changeDetection: ChangeDetectionStrategy.OnPush,
   encapsulation: ViewEncapsulation.None
})
export class FormControlComponent<T> {
   public readonly config = input.required<IFormControl<T> | IUnlabeledFormControl<T>>();

   public readonly messageTypeColors = messageTypeColors;
   public readonly messageTypeIcons = messageTypeIcons;

   public readonly configLabel = computed(() => {
      const label = (this.config() as IFormControl<T>).label;
      if (!label) {
         return null;
      }

      return label();
   });

   public readonly configTopSpaceOnNoLabel = computed(() => {
      const topSpaceOnNoLabel = (this.config() as IFormControl<T>).topSpaceOnNoLabel;
      if (!topSpaceOnNoLabel) {
         return null;
      }

      return topSpaceOnNoLabel();
   });
}
