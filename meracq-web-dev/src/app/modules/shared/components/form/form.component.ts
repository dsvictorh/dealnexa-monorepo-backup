import { ChangeDetectionStrategy, Component, output } from '@angular/core';

@Component({
   selector: 'meracq-form',
   standalone: false,
   templateUrl: './form.component.html',
   styleUrl: './form.component.less',
   changeDetection: ChangeDetectionStrategy.OnPush
})
export class FormComponent {
   public readonly formSubmit = output<void>();

   public handleSubmit(): boolean {
      this.formSubmit.emit();
      return false;
   }
}
