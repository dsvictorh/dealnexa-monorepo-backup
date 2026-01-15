import { Directive, EventEmitter, input, Output } from '@angular/core';

import { IFormControl, IUnlabeledFormControl, Message } from '@meracq/common/interfaces';

@Directive()
export abstract class FormUnlabeledControlBase<T> implements IUnlabeledFormControl<T> {
   public readonly id = input.required<string>();
   public readonly name = input.required<string>();
   public readonly ariaLabel = input<string>();
   public readonly required = input<boolean>(false);
   public readonly readOnly = input<boolean>(false);
   public readonly autocomplete = input<string>();
   public readonly disabled = input<boolean>(false);
   public readonly tabIndex = input<number>();
   public readonly value = input<T>();
   public readonly messages = input<Message[]>();

   @Output()
   public readonly valueChange: EventEmitter<T | null | undefined>;

   @Output()
   public readonly blur: EventEmitter<FocusEvent>;

   @Output()
   public readonly clicked: EventEmitter<MouseEvent>;

   @Output()
   public readonly focus: EventEmitter<FocusEvent>;

   @Output()
   public readonly input: EventEmitter<InputEvent>;

   @Output()
   public readonly change: EventEmitter<Event>;

   @Output()
   public readonly keydown: EventEmitter<KeyboardEvent>;

   @Output()
   public readonly keyup: EventEmitter<KeyboardEvent>;

   public constructor() {
      this.valueChange = new EventEmitter();
      this.blur = new EventEmitter();
      this.clicked = new EventEmitter();
      this.focus = new EventEmitter();
      this.input = new EventEmitter();
      this.change = new EventEmitter();
      this.keydown = new EventEmitter();
      this.keyup = new EventEmitter();
   }

   public abstract getEventValue(e: Event): T | null | undefined;

   public handleBlur(e: FocusEvent): void {
      this.blur.emit(e);
   }

   public handleClicked(e: MouseEvent): void {
      this.clicked.emit(e);
   }

   public handleFocus(e: FocusEvent): void {
      this.focus.emit(e);
   }

   public handleInput(e: Event): void {
      this.valueChange.emit(this.getEventValue(e));
      this.input.emit(e as InputEvent);
   }

   public handleChange(e: Event): void {
      this.valueChange.emit(this.getEventValue(e));
      this.change.emit(e);
   }

   public handleKeydown(e: KeyboardEvent): void {
      this.keydown.emit(e);
   }

   public handleKeyup(e: KeyboardEvent): void {
      this.keyup.emit(e);
   }
}

@Directive()
export abstract class FormControlBase<T> extends FormUnlabeledControlBase<T> implements IFormControl<T> {
   public readonly label = input<string>();
}
