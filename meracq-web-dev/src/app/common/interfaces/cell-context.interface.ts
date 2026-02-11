import { TableColumnComponent } from '@meracq/shared/components/table/table-column/table-column.component';

export type ICellContext = {
   //eslint-disable-next-line @typescript-eslint/no-explicit-any -- Using any for table component
   $implicit: any;
   //eslint-disable-next-line @typescript-eslint/no-explicit-any -- Using any for table component
   row: any;
   rowIndex: number;
   column: TableColumnComponent;
   columnIndex: number;
};
