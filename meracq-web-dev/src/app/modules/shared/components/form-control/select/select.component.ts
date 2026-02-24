import {
   ChangeDetectionStrategy,
   Component,
   computed,
   effect,
   ElementRef,
   inject,
   input,
   OnDestroy,
   signal,
   viewChild
} from '@angular/core';

import { Subject, takeUntil } from 'rxjs';
import { v4 as uuid } from 'uuid';

import { AccessibleClickEvent } from '@meracq/common/interfaces';
import { getProperty } from '@meracq/common/utils';
import { State } from '@meracq/state';

import { FormControlBase } from '../form-control.base';

@Component({
   selector: 'meracq-select',
   standalone: false,
   templateUrl: './select.component.html',
   styleUrl: './select.component.less',
   changeDetection: ChangeDetectionStrategy.OnPush
})
//eslint-disable-next-line @typescript-eslint/no-explicit-any -- Using any for freeform dropdown control
export class SelectComponent extends FormControlBase<any> implements OnDestroy {
   public readonly options = input.required<unknown[]>();
   public readonly labelKey = input<string>();
   public readonly inputKey = input<string>();
   public readonly outputKey = input<string>();
   public readonly nullOption = input<boolean>(false);
   public readonly nullLabel = input<string>('');

   public readonly selectedIndex = signal<number>(null);
   public readonly open = signal(false);
   public readonly caret = computed(() => (this.open() ? 'keyboard_arrow_up' : 'keyboard_arrow_down'));
   public readonly labels = computed(() => this.options().map((item) => getProperty(item, this.labelKey())));

   public readonly itemsRef = viewChild<ElementRef>('items');

   public readonly globalClickId: string;

   private readonly unsubscribe: Subject<void>;

   private readonly state = inject(State);
   public constructor() {
      super();

      this.globalClickId = uuid();
      this.unsubscribe = new Subject();
      this.state.globalClickAttribute.pipe(takeUntil(this.unsubscribe)).subscribe((value) => {
         if (value != this.globalClickId) {
            this.open.set(false);
         }
      });

      effect(() => {
         const index = this.options().findIndex((option) => this.value() == getProperty(option, this.inputKey()));
         this.selectedIndex.set(index >= 0 ? index : null);
      });

      effect(() => this.scrollToSelectedOption());
   }

   public ngOnDestroy(): void {
      this.unsubscribe.next();
      this.unsubscribe.complete();
   }

   //eslint-disable-next-line @typescript-eslint/no-explicit-any -- Using any for freeform dropdown control
   public override getEventValue(e: Event): any {
      const index = parseInt((e.target as HTMLSelectElement).value);
      this.selectedIndex.set(index);
      return getProperty(this.options()[index], this.outputKey());
   }

   public override handleAccessibleClick(e: AccessibleClickEvent): void {
      this.open.update((prev) => !prev);
      super.handleAccessibleClick(e);
   }

   public handleMousedown(e: MouseEvent): void {
      e.preventDefault();
      (e.target as HTMLSelectElement).focus();
   }

   public handleEnter(e: Event): void {
      e.preventDefault();

      this.open.update((prev) => !prev);
   }

   public handleSpace(e: Event): void {
      e.preventDefault();

      this.open.set(true);
   }

   public handleTab(): void {
      this.open.set(false);
   }

   public handleEscape(e: Event): void {
      e.preventDefault();

      this.open.set(false);
   }

   public selectOption(index?: number): void {
      this.selectedIndex.set(index);
      this.valueChange.emit(getProperty(this.options()[index], this.outputKey()));
   }

   private scrollToSelectedOption(): void {
      if (!this.open() || this.itemsRef() == null) {
         return;
      }

      const selectedIndex = this.selectedIndex() + (this.nullOption() && this.selectedIndex() != null ? 1 : 0);
      const element = this.itemsRef().nativeElement;
      const selectedOption = element.children[selectedIndex];
      element.scrollTop = selectedOption?.offsetTop ?? 0;
   }
}
