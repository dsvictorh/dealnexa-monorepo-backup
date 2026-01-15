import { InputSignal } from '@angular/core';

import { Message } from './message.interface';

export type IUnlabeledFormControl<T> = {
   //IDENTIFIER
   id: InputSignal<string>;
   name: InputSignal<string>;

   //INFO
   ariaLabel: InputSignal<string>;

   //MODIFIERS
   autocomplete: InputSignal<string>;
   required: InputSignal<boolean>;
   readOnly: InputSignal<boolean>;
   disabled: InputSignal<boolean>;
   tabIndex: InputSignal<number>;

   //VALUES
   value: InputSignal<T>;
   messages: InputSignal<Message[]>;
};

export type IFormControl<T> = IUnlabeledFormControl<T> & {
   label: InputSignal<string>;
};
