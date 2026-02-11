import { Directive, inject, TemplateRef } from '@angular/core';

import { ICellContext } from '@meracq/common/interfaces';

import { TableColumnComponent } from '../table-column/table-column.component';

@Directive({
   selector: '[cellTemplate]',
   standalone: false
})
export class TableCellDirective {
   public readonly cell = inject(TemplateRef<ICellContext>);
   private readonly column = inject(TableColumnComponent, { optional: true });
   public constructor() {
      if (this.column == null) {
         throw new Error('Directive cellTemplate can only be used inside component meracq-table-column');
      }
   }

   public static ngTemplateContextGuard(_dir: TableCellDirective, ctx: unknown): ctx is ICellContext {
      return true;
   }
}
