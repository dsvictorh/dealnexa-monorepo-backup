import { ChangeDetectionStrategy, Component, computed, contentChild, inject, input } from '@angular/core';

import { TableComponent } from '../table.component';
import { TableCellDirective } from '../table-cell/table-cell.directive';

@Component({
   selector: 'meracq-table-column',

   standalone: false,
   templateUrl: './table-column.component.html',
   styleUrl: './table-column.component.less',
   host: {
      '[style]': 'widthStyle()'
   },
   changeDetection: ChangeDetectionStrategy.OnPush
})
export class TableColumnComponent {
   public readonly key = input<string>('');
   public readonly header = input<string>('');
   public readonly mobileHeader = input<string>('');
   public readonly proportion = input<number>(1);

   public readonly widthStyle = computed(() => `width: ${this.proportion() * 100}%`);

   public readonly cellHost = contentChild(TableCellDirective);

   private readonly table = inject(TableComponent, { optional: true });
   public constructor() {
      if (this.table == null) {
         throw new Error('Component meracq-table-column can only be used inside component meracq-table');
      }
   }
}
