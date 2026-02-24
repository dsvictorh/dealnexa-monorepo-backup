import { ChangeDetectionStrategy, Component, computed, contentChild, input } from '@angular/core';

import { PanelScrollableAreaDirective } from './panel-scrollable-area/panel-scrollable-area.directive';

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
   public readonly type = input<'normal' | 'spaced' | 'slim' | 'spaceless'>('normal');
   public readonly variation = input<'curved' | 'semicurved' | 'straight'>('curved');
   public readonly colFrom = input<number>(0);
   public readonly colTo = input<number>(0);

   public readonly class = computed(() => `${this.type()} ${this.variation()}`);
   public readonly colSpan = computed(
      () => `grid-column: ${this.colFrom()} / ${this.colTo() >= this.colFrom() ? this.colTo() + 1 : this.colFrom()}`
   );

   public readonly scrollableArea = contentChild(PanelScrollableAreaDirective);

   public handleWheel(e: WheelEvent): void {
      const element = e.currentTarget as HTMLElement;

      const delta = e.deltaY;

      const maxScrollLeft = element.scrollWidth - element.clientWidth;

      const scrollingRight = delta > 0 && element.scrollLeft < maxScrollLeft;
      const scrollingLeft = delta < 0 && element.scrollLeft > 0;

      if (scrollingRight || scrollingLeft) {
         e.preventDefault();
         element.scrollLeft += delta * 2;
      }
   }
}
