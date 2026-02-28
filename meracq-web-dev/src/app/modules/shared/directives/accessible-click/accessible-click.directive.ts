import { Directive, effect, ElementRef, HostListener, inject, input, output, Renderer2 } from '@angular/core';

import { AccessibleClickEvent } from '@meracq/common/interfaces';

@Directive({
   selector: '[accessibleClick]',
   standalone: false
})
export class AccessibleClickDirective {
   public readonly enabled = input.required<boolean>({ alias: 'accessibleClick' });
   public readonly stopPropagation = input<boolean>(false, { alias: 'accessibleStopPropagation' });
   public readonly role = input<string>('button', { alias: 'accessibleRole' });
   public readonly tabIndex = input<number>(0, { alias: 'accessibleTabIndex' });
   public readonly accessibleClick = output<AccessibleClickEvent>();

   @HostListener('click', ['$event'])
   public onClick(e: MouseEvent): void {
      this.handleClick(e);
   }

   @HostListener('keydown', ['$event'])
   public onKeydown(e: KeyboardEvent): void {
      this.handleKeydown(e);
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

   protected handleKeydown(e: KeyboardEvent): void {
      if (this.stopPropagation()) {
         e.stopPropagation();
      }

      if (!this.enabled()) {
         if (e.key != 'Tab') {
            e.preventDefault();
         }
         return;
      }

      if (e.key == 'Enter' || e.key == ' ') {
         e.preventDefault();
         this.accessibleClick.emit(e);
      }
   }

   protected handleClick(e: MouseEvent): void {
      if (this.stopPropagation()) {
         e.stopPropagation();
      }

      if (!this.enabled()) {
         return;
      }

      this.accessibleClick.emit(e);
   }
}
