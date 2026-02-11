import { Directive, effect, ElementRef, inject, input, Renderer2 } from '@angular/core';

import { messageTypeColors } from '@meracq/common/enums';
import { IMessage, TooltipPosition } from '@meracq/common/interfaces';

@Directive({
   selector: '[tooltip]',
   standalone: false
})
export class TooltipDirective {
   public readonly tooltip = input.required<IMessage>();
   public readonly tooltipDisabled = input<boolean>(false);
   public readonly tooltipPosition = input<TooltipPosition>('top');

   private lastType: string;
   private lastPosition: TooltipPosition;

   private readonly elementRef = inject<ElementRef<HTMLElement>>(ElementRef);
   private readonly renderer = inject(Renderer2);
   public constructor() {
      effect(() => {
         const element = this.elementRef.nativeElement;

         if (this.tooltipDisabled()) {
            this.renderer.addClass(element, 'tooltip-disabled');
         } else {
            this.renderer.removeClass(element, 'tooltip-disabled');
         }

         const type = messageTypeColors[this.tooltip().type];
         if (this.lastType != null && this.lastType != type) {
            this.renderer.removeClass(element, this.lastType);
         }

         this.renderer.addClass(element, type);
         this.lastType = type;

         const position = this.tooltipPosition();
         if (this.lastPosition != null && this.lastPosition != position) {
            this.renderer.removeClass(element, this.lastPosition);
         }

         this.renderer.addClass(element, position);
         this.lastPosition = position;

         this.renderer.setAttribute(element, 'data-tooltip', this.tooltip().text);
      });
   }
}
