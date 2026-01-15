import { ChangeDetectionStrategy, Component, computed, EventEmitter, input, Output, signal } from '@angular/core';

import { Message } from '@meracq/common/interfaces';

@Component({
   selector: 'meracq-password',
   standalone: false,
   templateUrl: './password.component.html',
   styleUrl: './password.component.less',
   changeDetection: ChangeDetectionStrategy.OnPush
})
export class PasswordComponent {
   public readonly password = input.required<string>();
   public readonly id = input.required<string>();
   public readonly name = input.required<string>();
   public readonly label = input.required<string>();
   public readonly confirm = input<string>();
   public readonly passwordMessages = input<Message[]>();
   public readonly confirmMessages = input<Message[]>();

   public readonly confirmId = computed(() => `confirm-${this.id()}`);
   public readonly confirmName = computed(() => `confirm-${this.name()}`);
   public readonly confirmLabel = computed(() => `Confirm ${this.label()}`);

   @Output()
   public readonly passwordChange: EventEmitter<string>;

   @Output()
   public readonly confirmChange: EventEmitter<string>;

   @Output()
   public readonly passwordInput: EventEmitter<InputEvent>;

   @Output()
   public readonly confirmInput: EventEmitter<InputEvent>;

   public readonly passwordVisible = signal(false);

   public readonly passwordVisibleTypes: Record<string, { type: 'text' | 'password'; icon: string; text: string }>;

   public constructor() {
      this.passwordChange = new EventEmitter();
      this.confirmChange = new EventEmitter();
      this.passwordInput = new EventEmitter();
      this.confirmInput = new EventEmitter();

      this.passwordVisibleTypes = {
         true: {
            type: 'text',
            icon: 'visibility_off',
            text: 'Hide'
         },
         false: {
            type: 'password',
            icon: 'visibility',
            text: 'Show'
         }
      };
   }

   public handlePasswordChange(value: string | number): void {
      this.passwordChange.emit(value as string);
   }

   public handleConfirmChange(value: string | number): void {
      this.confirmChange.emit(value as string);
   }

   public handlePasswordInput(e: InputEvent): void {
      this.passwordInput.emit(e);
   }

   public handleConfirmInput(e: InputEvent): void {
      this.confirmInput.emit(e);
   }
}
