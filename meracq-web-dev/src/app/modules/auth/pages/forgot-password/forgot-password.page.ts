import { ChangeDetectionStrategy, Component, inject, signal } from '@angular/core';

import { firstValueFrom } from 'rxjs';

import { UserApi } from '@meracq/apis';
import { UserIdentifierDtoValidator } from '@meracq/common/dtos';
import { IMessage } from '@meracq/common/interfaces';
import { Validator } from '@meracq/common/utils';

@Component({
   selector: 'meracq-forgot-password',
   standalone: false,
   templateUrl: './forgot-password.page.html',
   styleUrl: './forgot-password.page.less',
   changeDetection: ChangeDetectionStrategy.OnPush
})
export class ForgotPasswordPage {
   public readonly validations = signal<Record<string, IMessage[]>>({});
   public readonly loading = signal(false);
   public readonly email = signal('');
   public readonly sent = signal(false);
   private readonly userApi = inject(UserApi);

   public cleanValidation(key: string): void {
      Validator.cleanSignal(key, this.validations);
   }

   public async handleSubmit(): Promise<void> {
      if (this.loading()) return;

      try {
         this.loading.set(true);

         const data = { email: this.email() };

         const validations = UserIdentifierDtoValidator.validateEmail(data);
         if (!Validator.isValid(validations)) {
            this.validations.set(validations);
            return;
         }

         const response = await firstValueFrom(this.userApi.resetPassword(data));

         if (!response.success) {
            this.validations.set(Validator.responseToMessages(response.messages));
            return;
         }

         this.sent.set(true);
      } finally {
         this.loading.set(false);
      }
   }
}
