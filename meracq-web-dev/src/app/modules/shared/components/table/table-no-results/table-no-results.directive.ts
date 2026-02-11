import { Directive, inject } from '@angular/core';

import { TableComponent } from '../table.component';

@Directive({
   selector: 'meracq-table-no-results',
   standalone: false
})
export class TableNoResultsDirective {
   private readonly table = inject(TableComponent, { optional: true });
   public constructor() {
      if (this.table == null) {
         throw new Error('Directive meracq-table-no-results can only be used inside component meracq-table');
      }
   }
}
