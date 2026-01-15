import { ChangeDetectionStrategy, Component, inject, signal } from '@angular/core';
import { Router } from '@angular/router';

import { firstValueFrom } from 'rxjs';

import { SessionApi } from '@meracq/apis';
import { FollowupCodes } from '@meracq/common/constants';
import {
   FollowupDto,
   MfaInfoDto,
   MfaInfoDtoValidator,
   TokenDataDto,
   UserCredentialsDtoValidator
} from '@meracq/common/dtos';
import { Message } from '@meracq/common/interfaces';
import { Validator } from '@meracq/common/utils';
import { SessionService } from '@meracq/services';

@Component({
   selector: 'meracq-login',
   standalone: false,
   templateUrl: './login.page.html',
   styleUrl: './login.page.less',
   changeDetection: ChangeDetectionStrategy.OnPush
})
export class LoginPage {
   public readonly email = signal('');
   public readonly password = signal('');
   public readonly loading = signal(false);
   public readonly validations = signal<Record<string, Message[]>>({});
   public readonly mfaInfo = signal<MfaInfoDto>(null);

   private readonly sessionApi = inject(SessionApi);
   private readonly router = inject(Router);
   private readonly sessionService = inject(SessionService);

   private _mfaToken?: string;
   public constructor() {
      this._mfaToken = null;
   }

   public cleanValidation(key: string): void {
      this.validations.update((current) => Validator.clean(key, current));
   }

   public async handleSubmit(): Promise<void> {
      if (this.loading()) {
         return;
      }

      try {
         this.loading.set(true);

         const data = {
            email: this.email(),
            password: this.password()
         };

         const validations: Record<string, Message[]> = UserCredentialsDtoValidator.validate(data);

         if (!Validator.isValid(validations)) {
            this.validations.set(validations);
            return;
         }

         const response = await firstValueFrom(this.sessionApi.logIn(data));
         if (!response.success) {
            const followup = response.data as FollowupDto;
            switch (followup?.code) {
               case FollowupCodes.MFA_REQUIRED:
                  this.startMfa(followup.metadata['mfa_token']);
                  return;
            }

            this.validations.set(Validator.responseToMessages(response.messages));
            this.password.set('');
            return;
         }

         this.sessionService.sessionRefreshed.next(response.data as TokenDataDto);
         this.router.navigate(['']);
      } finally {
         this.loading.set(false);
      }
   }

   public async handleMfa(): Promise<void> {
      if (this.loading()) {
         return;
      }

      try {
         this.loading.set(true);

         const data = this.mfaInfo();

         const validations: Record<string, Message[]> = MfaInfoDtoValidator.validate(data);

         if (!Validator.isValid(validations)) {
            this.validations.set(validations);
            return;
         }

         const response = await firstValueFrom(this.sessionApi.completeMfa(this._mfaToken, data));
         if (!response.success) {
            this.validations.set(Validator.responseToMessages(response.messages));
            this.mfaInfo.update((current) => ({ ...current, code: '' }));
            return;
         }

         this.sessionService.sessionRefreshed.next(response.data as TokenDataDto);
         this.router.navigate(['']);
      } finally {
         this.loading.set(false);
      }
   }

   public handleMfaValueChange(value: string | number): void {
      this.mfaInfo.update((current) => ({ ...current, code: value as string }));
   }

   public async startMfa(mfaToken: string): Promise<void> {
      const response = await firstValueFrom(this.sessionApi.startMfa(mfaToken));

      if (!response.success) {
         return;
      }

      this._mfaToken = mfaToken;
      this.mfaInfo.set(response.data as MfaInfoDto);
   }

   public backToLogIn(): void {
      this.password.set('');
      this.mfaInfo.set(null);
   }
}
