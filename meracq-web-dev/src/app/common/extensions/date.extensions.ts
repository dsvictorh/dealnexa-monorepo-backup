import { format } from 'date-fns';

export {};

declare global {
   //eslint-disable-next-line @typescript-eslint/consistent-type-definitions -- Use interface for extension methods
   interface Date {
      toDateOnlyDto(): string;
      toDateTimeDto(): string;
   }
}

Date.prototype.toDateOnlyDto = function (): string {
   return format(this, 'yyyy-MM-dd');
};

Date.prototype.toDateTimeDto = function (): string {
   return this.toISOString();
};
