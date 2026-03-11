import { ChangeDetectionStrategy, Component, computed, input } from '@angular/core';

@Component({
   selector: 'meracq-panel-grid',
   standalone: false,
   templateUrl: './panel-grid.component.html',
   styleUrl: './panel-grid.component.less',
   host: {
      '[class]': 'class()'
   },
   changeDetection: ChangeDetectionStrategy.OnPush
})
export class PanelGridComponent {
   public readonly columns = input.required<number>();
   public readonly laptopColumns = input<number>();

   public readonly class = computed(() => `cols-${this.columns()} ${this.laptopClass()}`);
   public readonly laptopClass = computed(() => (this.laptopColumns() != null ? `cols-laptop-${this.columns()}` : ''));
}
