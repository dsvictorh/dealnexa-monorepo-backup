//eslint-disable-next-line @typescript-eslint/no-explicit-any -- Using any for property extracting recursive function
export function getProperty(obj: any, structure?: string): unknown {
   if (obj != null && structure?.trim()) {
      for (const prop of structure.split('.')) {
         obj = obj[prop];
      }
   }

   return obj ?? null;
}

export function handleWheelScroll(e: WheelEvent): void {
   const element = e.currentTarget as HTMLElement;
   e.preventDefault();

   const delta = e.deltaY;

   const maxScrollLeft = element.scrollWidth - element.clientWidth;

   const scrollingRight = delta > 0 && element.scrollLeft < maxScrollLeft;
   const scrollingLeft = delta < 0 && element.scrollLeft > 0;

   if (scrollingRight || scrollingLeft) {
      e.preventDefault();
      element.scrollLeft += delta * 2;
   }
}
