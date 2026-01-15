import { ChangeDetectionStrategy, Component, EventEmitter, input, Output } from '@angular/core';

@Component({
   selector: 'meracq-button',
   standalone: false,
   templateUrl: './button.component.html',
   styleUrl: './button.component.less',
   changeDetection: ChangeDetectionStrategy.OnPush
})
export class ButtonComponent {
   public readonly type = input<'button' | 'submit'>('button');
   public readonly link = input<string>(null);
   public readonly variation = input<'flat' | 'primary' | 'secondary' | 'tertiary' | 'inverted'>('flat');
   public readonly fullWidth = input<boolean>(false);
   public readonly loading = input<boolean>(false);
   public readonly disabled = input<boolean>(false);

   @Output()
   public readonly clicked: EventEmitter<MouseEvent>;

   public constructor() {
      this.clicked = new EventEmitter();
   }

   public handleClicked(e: MouseEvent): void {
      this.clicked.emit(e);
   }
}
