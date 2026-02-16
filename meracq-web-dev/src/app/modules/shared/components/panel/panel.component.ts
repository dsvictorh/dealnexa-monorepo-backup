import { ChangeDetectionStrategy, Component, computed, input } from '@angular/core';

@Component({
   selector: 'meracq-panel',
   standalone: false,
   templateUrl: './panel.component.html',
   styleUrl: './panel.component.less',
   host: {
      '[class]': 'class()',
      '[style]': 'colSpan()'
   },
   changeDetection: ChangeDetectionStrategy.OnPush
})
export class PanelComponent {
   public readonly type = input<'normal' | 'slim' | 'spaceless'>('normal');
   public readonly variation = input<'curved' | 'semicurved' | 'straight'>('curved');
   public readonly colFrom = input<number>(0);
   public readonly colTo = input<number>(0);

   public readonly class = computed(() => `${this.type()} ${this.variation()}`);
   public readonly colSpan = computed(
      () => `grid-column: ${this.colFrom()} / ${this.colTo() >= this.colFrom() ? this.colTo() + 1 : this.colFrom()}`
   );
}
