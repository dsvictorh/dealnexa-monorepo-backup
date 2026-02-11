import { ChangeDetectionStrategy, Component, contentChild, contentChildren, input } from '@angular/core';

import { TableColumnComponent } from './table-column/table-column.component';
import { TableNoResultsDirective } from './table-no-results/table-no-results.directive';

@Component({
   selector: 'meracq-table',
   standalone: false,
   templateUrl: './table.component.html',
   styleUrl: './table.component.less',
   changeDetection: ChangeDetectionStrategy.OnPush
})
export class TableComponent {
   //eslint-disable-next-line @typescript-eslint/no-explicit-any -- Using any for table component
   public readonly data = input.required<any[]>();
   public readonly dataKey = input<string>();

   public readonly columns = contentChildren(TableColumnComponent);
   public readonly noResults = contentChild(TableNoResultsDirective);
}
