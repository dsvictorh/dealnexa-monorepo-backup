export {};

declare global {
   //eslint-disable-next-line @typescript-eslint/consistent-type-definitions -- Use interface for extension methods
   interface String {
      removeEndingDot(): string;
   }
}

String.prototype.removeEndingDot = function (): string {
   return this.replace(/\.$/g, '');
};
