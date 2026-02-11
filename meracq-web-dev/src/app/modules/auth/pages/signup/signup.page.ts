import { ChangeDetectionStrategy, Component, inject, signal } from '@angular/core';
import { Router } from '@angular/router';

import { firstValueFrom } from 'rxjs';

import { UserApi } from '@meracq/apis';
import { TokenDataDto, UserRegistrationDtoValidator } from '@meracq/common/dtos';
import { MessageTypes } from '@meracq/common/enums';
import { IMessage } from '@meracq/common/interfaces';
import { Validator } from '@meracq/common/utils';
import { SessionService } from '@meracq/services';

@Component({
   selector: 'meracq-signup',
   standalone: false,
   templateUrl: './signup.page.html',
   styleUrl: './signup.page.less',
   changeDetection: ChangeDetectionStrategy.OnPush
})
export class SignupPage {
   public readonly fullName = signal('');
   public readonly email = signal('');
   public readonly password = signal('');
   public readonly confirmPassword = signal('');
   public readonly agree = signal(false);
   public readonly loading = signal(false);
   public readonly validations = signal<Record<string, IMessage[]>>({});

   public readonly passwordStrengthMessage: IMessage[];

   private readonly userApi = inject(UserApi);
   private readonly router = inject(Router);
   private readonly sessionService = inject(SessionService);
   public constructor() {
      this.passwordStrengthMessage = [
         {
            text: 'Use 8 to 72 characters with a mix of letters, numbers & symbols',
            type: MessageTypes.Neutral
         }
      ];
   }

   public cleanValidation(key: string): void {
      Validator.cleanSignal(key, this.validations);
   }

   public async handleSubmit(): Promise<void> {
      if (this.loading()) {
         return;
      }

      try {
         this.loading.set(true);

         const data = {
            email: this.email(),
            fullName: this.fullName(),
            password: this.password()
         };

         const validations: Record<string, IMessage[]> = {
            ...UserRegistrationDtoValidator.validate(data),
            confirmPassword: [],
            agree: []
         };

         Validator.check(
            this.confirmPassword(),
            validations.confirmPassword,
            "Passwords don't match",
            (value) => value == data.password
         );
         Validator.check(this.agree(), validations.agree, 'You must agree to the Terms & Conditions', (value) => value);

         if (!Validator.isValid(validations)) {
            this.validations.set(validations);
            return;
         }

         const response = await firstValueFrom(this.userApi.registerUser(data));
         if (!response.success) {
            this.validations.set(Validator.responseToMessages(response.messages));
            return;
         }

         this.sessionService.sessionRefreshed.next(response.data as TokenDataDto);
         this.router.navigate(['']);
      } finally {
         this.loading.set(false);
      }
   }
}
