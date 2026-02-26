import { Directive, input, output } from '@angular/core';

import { AccessibleClickEvent, IFormControl, IMessage, IUnlabeledFormControl } from '@meracq/common/interfaces';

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
   public readonly messages = input<IMessage[]>();
   public readonly deference = input<string>();

   public readonly valueChange = output<T | null | undefined>();
   public readonly accessibleClick = output<AccessibleClickEvent>();
   public readonly blur = output<FocusEvent>();
   public readonly focus = output<FocusEvent>();
   public readonly input = output<InputEvent>();
   public readonly change = output<Event>();
   public readonly keydown = output<KeyboardEvent>();
   public readonly keyup = output<KeyboardEvent>();
   public readonly undefered = output<void>();

   public abstract getEventValue(e: Event): T | null | undefined;

   public handleBlur(e: FocusEvent): void {
      this.blur.emit(e);
   }

   public handleAccessibleClick(e: AccessibleClickEvent): void {
      this.accessibleClick.emit(e);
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
   public readonly topSpaceOnNoLabel = input<boolean>();
}
