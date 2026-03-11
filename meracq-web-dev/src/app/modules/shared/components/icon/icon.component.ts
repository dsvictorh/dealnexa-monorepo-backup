import { ChangeDetectionStrategy, Component, input } from '@angular/core';

@Component({
   selector: 'meracq-icon',
   standalone: false,
   templateUrl: './icon.component.html',
   styleUrl: './icon.component.less',
   changeDetection: ChangeDetectionStrategy.OnPush
})
export class IconComponent {
   public readonly icon = input.required<string>();
   public readonly filled = input<boolean>(false);
}
