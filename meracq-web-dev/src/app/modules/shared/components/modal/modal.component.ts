import {
   AfterViewInit,
   ChangeDetectionStrategy,
   Component,
   computed,
   effect,
   ElementRef,
   input,
   output,
   signal,
   viewChild
} from '@angular/core';

@Component({
   selector: 'meracq-modal',
   standalone: false,
   templateUrl: './modal.component.html',
   styleUrl: './modal.component.less',
   changeDetection: ChangeDetectionStrategy.OnPush
})
export class ModalComponent implements AfterViewInit {
   public readonly open = input.required<boolean>();
   public readonly size = input<'none' | 'small' | 'medium' | 'large'>('none');
   public readonly position = input<'mid' | 'top' | 'bottom'>('mid');
   public readonly transparent = input<boolean>(false);
   public readonly closeOnClickOutside = input<boolean>(true);
   public readonly openChange = output<boolean>();
   public readonly close = output<void>();

   public readonly active = signal<boolean>(false);
   public readonly classes = computed(() => `${this.size()} ${this.position()}`);

   private readonly modalRef = viewChild('modal', { read: ElementRef });

   private initialized: boolean;

   public constructor() {
      this.initialized = false;

      effect(() => {
         if (this.initialized && !this.open()) {
            this.emitClose();
         } else if (this.open()) {
            this.active.set(true);
            setTimeout(() => this.modalRef()?.nativeElement.blur(), 10);
         }
      });
   }

   public ngAfterViewInit(): void {
      this.initialized = true;
   }

   public onClickOutside(): void {
      if (this.closeOnClickOutside()) {
         this.openChange.emit(false);
      }
   }

   private emitClose(): void {
      setTimeout(() => {
         this.active.set(false);
         this.close.emit();
      }, 300);
   }
}
