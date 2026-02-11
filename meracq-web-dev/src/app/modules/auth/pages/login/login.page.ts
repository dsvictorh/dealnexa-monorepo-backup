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
import { MessageTypes } from '@meracq/common/enums';
import { IMessage } from '@meracq/common/interfaces';
import { Validator } from '@meracq/common/utils';
import { SessionService } from '@meracq/services';
import { State } from '@meracq/state';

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
   public readonly validations = signal<Record<string, IMessage[]>>({});
   public readonly mfaInfo = signal<MfaInfoDto>(null);
   public readonly timeoutCooldown = signal(0);
   private readonly state = inject(State);

   private _timeoutInterval?: NodeJS.Timeout;
   private _mfaToken?: string;

   private readonly sessionApi = inject(SessionApi);
   private readonly router = inject(Router);
   private readonly sessionService = inject(SessionService);
   public constructor() {
      this._timeoutInterval = null;
      this._mfaToken = null;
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
            password: this.password()
         };

         const validations = UserCredentialsDtoValidator.validate(data);
         if (!Validator.isValid(validations)) {
            this.validations.set(validations);
            return;
         }

         const response = await firstValueFrom(this.sessionApi.logIn(data));
         if (!response.success) {
            const followup = response.data as FollowupDto;
            switch (followup?.code) {
               case FollowupCodes.MFA_REQUIRED:
                  await this.startMfa(followup.metadata['mfa_token']);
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
         const validations: Record<string, IMessage[]> = MfaInfoDtoValidator.validate(data);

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
      this.clearResendTimer();
   }

   private clearResendTimer(): void {
      clearInterval(this._timeoutInterval);
      this._timeoutInterval = null;
   }

   private startResendCooldown(seconds: number = 60): void {
      this.timeoutCooldown.set(seconds);

      this._timeoutInterval = setInterval(() => {
         this.timeoutCooldown.update((current) => current - 1);
         if (this.timeoutCooldown() <= 0) {
            this.clearResendTimer();
         }
      }, 1000);
   }

   public async resendMfaCode(): Promise<void> {
      if (this.loading() || this.timeoutCooldown() > 0) {
         return;
      }

      try {
         this.loading.set(true);

         const data = {
            email: this.email(),
            password: this.password()
         };

         const response = await firstValueFrom(this.sessionApi.logIn(data));
         const followup = response.data as FollowupDto;
         if (!response.success && followup?.code == FollowupCodes.MFA_REQUIRED) {
            await this.startMfa(followup.metadata['mfa_token']);
            this.startResendCooldown(60);
            return;
         }

         this.backToLogIn();
         this.state.siteMessage.value = {
            text: 'Something went wrong. Please log in again.',
            type: MessageTypes.Danger
         };
      } finally {
         this.loading.set(false);
      }
   }
}
