import { InputSignal } from '@angular/core';

import { IMessage } from './message.interface';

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
   messages: InputSignal<IMessage[]>;
};

export type IFormControl<T> = IUnlabeledFormControl<T> & {
   label: InputSignal<string>;
   topSpaceOnNoLabel: InputSignal<boolean>;
};
