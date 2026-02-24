import {
   ChangeDetectionStrategy,
   Component,
   computed,
   ElementRef,
   inject,
   input,
   OnDestroy,
   signal,
   viewChild
} from '@angular/core';

import { Subject, takeUntil } from 'rxjs';
import { v4 as uuid } from 'uuid';

import { getProperty } from '@meracq/common/utils';
import { State } from '@meracq/state';

import { FormControlBase } from '../form-control.base';

@Component({
   selector: 'meracq-typeahead',
   standalone: false,
   templateUrl: './typeahead.component.html',
   styleUrl: './typeahead.component.less',
   changeDetection: ChangeDetectionStrategy.OnPush
})
//eslint-disable-next-line @typescript-eslint/no-explicit-any -- Using any for freeform typeahead control
export class TypeaheadComponent extends FormControlBase<any> implements OnDestroy {
   public readonly searchFunction = input.required<(search: string) => Promise<unknown[]>>();
   public readonly placeholder = input<string>();
   public readonly labelKey = input<string>();
   public readonly postLabelKey = input<string>();
   public readonly descriptionKey = input<string>();
   public readonly outputKey = input<string>();
   public override readonly deference = input<string>('input');

   public readonly search = signal('');
   public readonly searching = signal(false);
   public readonly options = signal<unknown[]>([]);
   public readonly selectedIndex = signal<number>(-1);
   public readonly labelValue = computed(() => getProperty(this.value(), this.labelKey()) ?? '');

   public readonly itemsRef = viewChild<ElementRef>('items');

   public readonly globalClickId: string;

   public getProperty = getProperty;

   private readonly unsubscribe: Subject<void>;

   private readonly state = inject(State);
   public constructor() {
      super();

      this.globalClickId = uuid();
      this.unsubscribe = new Subject();
      this.state.globalClickAttribute.pipe(takeUntil(this.unsubscribe)).subscribe((value) => {
         if (value != this.globalClickId) {
            this.setOptions();
         }
      });
   }

   public ngOnDestroy(): void {
      this.unsubscribe.next();
      this.unsubscribe.complete();
   }

   //eslint-disable-next-line @typescript-eslint/no-explicit-any -- Using any for freeform typeahead control
   public override getEventValue(e: Event): any {
      return (e.target as HTMLInputElement).value;
   }

   public override handleBlur(e: FocusEvent): void {
      this.search.set('');
      super.handleBlur(e);
   }

   public override handleFocus(e: FocusEvent): void {
      this.valueChange.emit(null);
      super.handleFocus(e);
   }

   public override handleInput(e: Event): void {
      this.search.set(this.getEventValue(e));
      this.input.emit(e as InputEvent);

      if (!this.deference()) {
         this.handleSearch();
      }
   }

   public override handleChange(e: Event): void {
      this.change.emit(e);
   }

   public handleEnter(e: Event): void {
      e.preventDefault();

      this.selectOption(this.options()[this.selectedIndex()]);
      (e.target as HTMLInputElement).blur();
   }

   public handleExecute(): void {
      this.undefered.emit();
      this.handleSearch();
   }

   public async handleSearch(): Promise<void> {
      if (this.search() == '' || this.disabled() || this.readOnly()) {
         this.setOptions();
         return;
      }

      if (this.searching()) {
         return;
      }

      try {
         this.searching.set(true);

         const options = await this.searchFunction()(this.search());
         this.setOptions(options);
      } finally {
         this.searching.set(false);
      }
   }

   public selectOption(option: unknown): void {
      this.valueChange.emit(getProperty(option, this.outputKey()));
      this.setOptions();
   }

   public increase(e: Event): void {
      e.preventDefault();

      if (this.selectedIndex() < this.options().length - 1) {
         this.selectedIndex.update((prev) => prev + 1);
         this.scrollToSelectedOption();
      }
   }

   public decrease(e: Event): void {
      e.preventDefault();

      if (this.selectedIndex() > 0) {
         this.selectedIndex.update((prev) => prev - 1);
         this.scrollToSelectedOption();
      }
   }

   public setOptions(options: unknown[] = []): void {
      this.options.set(options);
      this.selectedIndex.set(-1);
   }

   private scrollToSelectedOption(): void {
      if (this.itemsRef() == null) {
         return;
      }

      const selectedIndex = this.selectedIndex();
      const element = this.itemsRef().nativeElement;
      const selectedOption = element.children[selectedIndex];
      element.scrollTop = selectedOption?.offsetTop ?? 0;
   }
}
