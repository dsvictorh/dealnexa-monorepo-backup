import { ChangeDetectionStrategy, Component, computed, input, ViewEncapsulation } from '@angular/core';

import { MessageType, messageTypeField } from '@meracq/common/enums';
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

   public readonly messageTypeField = messageTypeField;

   public readonly messageTypeIcon: Record<MessageType, string | null>;

   public readonly configLabel = computed(() => {
      const label = (this.config() as IFormControl<T>).label;
      if (!label) {
         return null;
      }

      return label();
   });

   public constructor() {
      this.messageTypeIcon = {
         [MessageType.Neutral]: null,
         [MessageType.Success]: 'check',
         [MessageType.Warning]: 'warning',
         [MessageType.Danger]: 'close'
      };
   }
}
