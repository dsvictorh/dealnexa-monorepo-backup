import { Directive, effect, ElementRef, inject, input } from '@angular/core';

@Directive({
   selector: '[scrollIntoView]',
   standalone: false
})
export class ScrollIntoViewDirective {
   private readonly elementRef = inject(ElementRef<HTMLElement>);

   public readonly scrollIntoView = input.required<unknown>();
   public readonly scrollIntoViewId = input.required<unknown>();

   public readonly scrollRegex: RegExp;

   public constructor() {
      this.scrollRegex = /(auto|scroll|overlay)/;

      effect(() => {
         if (this.scrollIntoView() == this.scrollIntoViewId()) {
            this.scroll();
         }
      });
   }

   private scroll(): void {
      const element = this.elementRef.nativeElement;
      let parent = element.parentElement;

      while (parent) {
         const canScrollY = parent.scrollHeight > parent.clientHeight;
         const canScrollX = parent.scrollWidth > parent.clientWidth;

         if (canScrollY || canScrollX) {
            const parentRect = parent.getBoundingClientRect();
            const elementRect = element.getBoundingClientRect();

            if (canScrollY) {
               const above = elementRect.top < parentRect.top;
               const below = elementRect.bottom > parentRect.bottom;

               if (above) {
                  parent.scrollTop -= parentRect.top - elementRect.top;
               } else if (below) {
                  parent.scrollTop += elementRect.bottom - parentRect.bottom;
               }
            }

            if (canScrollX) {
               const left = elementRect.left < parentRect.left;
               const right = elementRect.right > parentRect.right;

               if (left) {
                  parent.scrollLeft -= parentRect.left - elementRect.left;
               } else if (right) {
                  parent.scrollLeft += elementRect.right - parentRect.right;
               }
            }
         }

         parent = parent.parentElement;
      }
   }
}
