import { ChangeDetectionStrategy, Component, inject, OnInit, signal } from '@angular/core';

import { firstValueFrom } from 'rxjs';

import { SessionApi, UserApi } from '@meracq/apis';
import { TokenDataDto, UserPasswordDtoValidator, UserUpdateDtoValidator } from '@meracq/common/dtos';
import { MessageTypes } from '@meracq/common/enums';
import { IMessage } from '@meracq/common/interfaces';
import { Validator } from '@meracq/common/utils';
import { State } from '@meracq/state';

@Component({
   selector: 'meracq-user-settings',
   standalone: false,
   templateUrl: './user-settings.page.html',
   styleUrl: './user-settings.page.less',
   changeDetection: ChangeDetectionStrategy.OnPush
})
export class UserSettingsPage implements OnInit {
   public readonly profileValidations = signal<Record<string, IMessage[]>>({});
   public readonly profileLoading = signal(false);
   public readonly fullName = signal('');
   public readonly email = signal('');

   public readonly passwordValidations = signal<Record<string, IMessage[]>>({});
   public readonly passwordLoading = signal(false);
   public readonly password = signal('');
   public readonly confirmPassword = signal('');

   private readonly userApi = inject(UserApi);
   private readonly sessionApi = inject(SessionApi);
   private readonly state = inject(State);

   public ngOnInit(): void {
      const user = this.state.userSession.value;
      if (user) {
         this.fullName.set(user.fullName);
         this.email.set(user.email);
      }
   }

   public cleanProfileValidation(key: string): void {
      Validator.cleanSignal(key, this.profileValidations);
   }

   public cleanPasswordValidation(key: string): void {
      Validator.cleanSignal(key, this.passwordValidations);
   }

   public async handleProfileSubmit(): Promise<void> {
      if (this.profileLoading()) {
         return;
      }

      try {
         this.profileLoading.set(true);

         const data = {
            email: this.email(),
            fullName: this.fullName()
         };

         const validations = UserUpdateDtoValidator.validate(data);
         if (!Validator.isValid(validations)) {
            this.profileValidations.set(validations);
            return;
         }

         const response = await firstValueFrom(this.userApi.updateUser(data));

         if (!response.success) {
            this.profileValidations.set(Validator.responseToMessages(response.messages));
            this.state.siteMessage.value = {
               text: 'User could not be updated. Check the validation messages on each field',
               type: MessageTypes.Warning
            };
            return;
         }

         // Refresh session to update all user values consistently
         const sessionResponse = await firstValueFrom(this.sessionApi.refreshSession());
         this.state.refreshSession(sessionResponse.data as TokenDataDto);

         this.state.siteMessage.value = {
            text: 'User updated successfully',
            type: MessageTypes.Success
         };
      } finally {
         this.profileLoading.set(false);
      }
   }

   public async handlePasswordSubmit(): Promise<void> {
      if (this.passwordLoading()) {
         return;
      }

      try {
         this.passwordLoading.set(true);

         const data = {
            password: this.password()
         };

         const validations = UserPasswordDtoValidator.validate(data);

         if (this.password() !== this.confirmPassword()) {
            if (!validations.confirmPassword) {
               validations.confirmPassword = [];
            }
            validations.confirmPassword.push({
               text: 'Passwords do not match',
               type: MessageTypes.Danger
            });
         }

         if (!Validator.isValid(validations)) {
            this.passwordValidations.set(validations);
            return;
         }

         const response = await firstValueFrom(this.userApi.updateUserPassword(data));

         if (!response.success) {
            this.passwordValidations.set(Validator.responseToMessages(response.messages));
            return;
         }

         this.state.siteMessage.value = {
            text: 'Password updated successfully. Please log in again',
            type: MessageTypes.Info
         };

         this.state.logout();
      } finally {
         this.passwordLoading.set(false);
      }
   }
}
