import { ChangeDetectionStrategy, Component, EventEmitter, input, Output } from '@angular/core';

@Component({
   selector: 'meracq-content',
   standalone: false,
   templateUrl: './content.component.html',
   styleUrl: './content.component.less',
   changeDetection: ChangeDetectionStrategy.OnPush
})
export class ContentComponent {
   public readonly withLogo = input<boolean>();

   @Output()
   public readonly formSubmit: EventEmitter<void>;

   public constructor() {
      this.formSubmit = new EventEmitter();
   }

   public handleSubmit(): boolean {
      this.formSubmit.emit();
      return false;
   }
}
