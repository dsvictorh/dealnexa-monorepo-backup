import { Directive, effect, ElementRef, inject, input, OnDestroy, output, Renderer2 } from '@angular/core';

@Directive({
   selector: '[defer]',
   standalone: false
})
export class DeferDirective implements OnDestroy {
   public readonly defer = input.required<string>();

   public readonly execute = output<void>();

   private eventListener: () => void;
   private deferenceTimeout: NodeJS.Timeout;

   private readonly elementRef = inject(ElementRef);
   private readonly renderer = inject(Renderer2);
   public constructor() {
      this.deferenceTimeout = null;

      effect(() => {
         if (!this.defer()) {
            this.eventListener?.();
            this.eventListener = null;
            return;
         }

         this.eventListener = this.renderer.listen(this.elementRef.nativeElement, this.defer(), () => this.reset());
      });
   }

   public ngOnDestroy(): void {
      this.eventListener?.();
      clearTimeout(this.deferenceTimeout);
   }

   private reset(): void {
      if (this.deferenceTimeout != null) {
         clearTimeout(this.deferenceTimeout);
      }

      this.deferenceTimeout = setTimeout(() => {
         this.execute.emit();
         this.deferenceTimeout = null;
      }, 700);
   }
}
