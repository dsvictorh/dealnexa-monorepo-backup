import { ChangeDetectionStrategy, Component } from '@angular/core';

@Component({
   selector: 'meracq-button-line',
   standalone: false,
   templateUrl: './button-line.component.html',
   styleUrl: './button-line.component.less',
   changeDetection: ChangeDetectionStrategy.OnPush
})
export class ButtonLineComponent {}
