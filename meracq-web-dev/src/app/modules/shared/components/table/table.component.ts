import { ChangeDetectionStrategy, Component, computed, contentChild, contentChildren, input } from '@angular/core';

import { getProperty } from '@meracq/common/utils';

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
   //eslint-disable-next-line @typescript-eslint/no-explicit-any -- Using any for table component
   public readonly columnIcon = input<string | ((row: any) => string)>();

   public readonly imageIcon = computed(() => typeof this.columnIcon() === 'function');
   public readonly icon = computed(() => this.columnIcon() as string);
   public readonly style = computed(() => `min-width: ${this.columns().length * 12}rem`);

   public readonly columns = contentChildren(TableColumnComponent);
   public readonly noResults = contentChild(TableNoResultsDirective);

   public getProperty = getProperty;
}
