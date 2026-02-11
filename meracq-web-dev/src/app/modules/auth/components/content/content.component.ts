import { ChangeDetectionStrategy, Component, input, output } from '@angular/core';

@Component({
   selector: 'meracq-content',
   standalone: false,
   templateUrl: './content.component.html',
   styleUrl: './content.component.less',
   changeDetection: ChangeDetectionStrategy.OnPush
})
export class ContentComponent {
   public readonly withLogo = input<boolean>();
   public readonly formSubmit = output<void>();

   public emitSubmit(): void {
      this.formSubmit.emit();
   }
}
