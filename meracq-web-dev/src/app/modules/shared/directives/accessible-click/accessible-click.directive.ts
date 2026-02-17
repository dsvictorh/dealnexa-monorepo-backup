import { Directive, effect, ElementRef, HostListener, inject, input, output, Renderer2 } from '@angular/core';

import { AccessibleClickEvent } from '@meracq/common/interfaces';

@Directive({
   selector: '[accessibleClick]',
   standalone: false
})
export class AccessibleClickDirective {
   public readonly enabled = input.required<boolean>({ alias: 'accessibleClick' });
   public readonly preventDefault = input<boolean>(false, { alias: 'accessiblePreventDefault' });
   public readonly role = input<string>('button', { alias: 'accessibleRole' });
   public readonly tabIndex = input<number>(0, { alias: 'accessibleTabIndex' });
   public readonly accessibleClick = output<AccessibleClickEvent>();

   @HostListener('click', ['$event'])
   public onClick(e: MouseEvent): void {
      if (!this.enabled()) {
         e.preventDefault();
         return;
      }

      if (this.preventDefault()) {
         e.preventDefault();
      }

      this.accessibleClick.emit(e);
   }

   @HostListener('keydown', ['$event'])
   public onKeydown(e: KeyboardEvent): void {
      if (!this.enabled()) {
         e.preventDefault();
         return;
      }

      if (this.preventDefault()) {
         e.preventDefault();
      }

      if (e.key == 'Enter' || e.key == ' ') {
         this.accessibleClick.emit(e);
      }
   }

   private readonly elementRef = inject<ElementRef<HTMLElement>>(ElementRef);
   private readonly renderer = inject(Renderer2);
   public constructor() {
      effect(() => {
         const element = this.elementRef.nativeElement;

         if (this.enabled()) {
            this.renderer.removeAttribute(element, 'aria-disabled');
         } else {
            this.renderer.setAttribute(element, 'aria-disabled', 'true');
         }

         if (this.role() != null) {
            this.renderer.setAttribute(element, 'role', this.role());
         }

         if (this.tabIndex() != null) {
            this.renderer.setAttribute(element, 'tabindex', this.tabIndex().toString());
         }
      });
   }
}
