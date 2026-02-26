import { AfterViewInit, ChangeDetectionStrategy, Component, effect, input, output, signal } from '@angular/core';

@Component({
   selector: 'meracq-side-panel',
   standalone: false,
   templateUrl: './side-panel.component.html',
   styleUrl: './side-panel.component.less',
   changeDetection: ChangeDetectionStrategy.OnPush
})
export class SidePanelComponent implements AfterViewInit {
   public readonly open = input.required<boolean>();
   public readonly panelTitle = input.required<string>();
   public readonly openChange = output<boolean>();
   public readonly close = output<void>();

   public readonly active = signal<boolean>(false);

   private initialized: boolean;

   public constructor() {
      this.initialized = false;

      effect(() => {
         if (this.initialized && !this.open()) {
            this.emitClose();
         } else if (this.open()) {
            this.active.set(true);
         }
      });
   }

   public ngAfterViewInit(): void {
      this.initialized = true;
   }

   public onClickOutside(): void {
      this.openChange.emit(false);
   }

   private emitClose(): void {
      setTimeout(() => {
         this.active.set(false);
         this.close.emit();
      }, 500);
   }
}
