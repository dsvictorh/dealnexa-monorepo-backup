import { ChangeDetectionStrategy, Component, computed, input } from '@angular/core';

@Component({
   selector: 'meracq-button-line',
   standalone: false,
   templateUrl: './button-line.component.html',
   styleUrl: './button-line.component.less',
   host: {
      '[class]': 'class()'
   },
   changeDetection: ChangeDetectionStrategy.OnPush
})
export class ButtonLineComponent {
   public readonly position = input<'start' | 'end' | 'center' | 'stretch'>('start');
   public readonly spacing = input<'default' | 'close'>('default');
   public readonly class = computed(() => `${this.position()} ${this.spacing()}`);
}
