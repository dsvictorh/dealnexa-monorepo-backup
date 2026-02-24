import { ChangeDetectionStrategy, Component, computed, effect, inject, OnInit, Signal, signal } from '@angular/core';

import { firstValueFrom } from 'rxjs';

import { AppUserApi, SessionApi, UserApi } from '@meracq/apis';
import { AppUserValidator, GetAppUserDto, TokenDataDto, UserValidations, UserValidator } from '@meracq/common/dtos';
import { MessageTypes } from '@meracq/common/enums';
import { IMessage } from '@meracq/common/interfaces';
import { Validator } from '@meracq/common/utils';
import { AppUser, Session } from '@meracq/models';
import { State } from '@meracq/state';

@Component({
   selector: 'meracq-user-settings',
   standalone: false,
   templateUrl: './user-settings.page.html',
   styleUrl: './user-settings.page.less',
   changeDetection: ChangeDetectionStrategy.OnPush
})
export class UserSettingsPage implements OnInit {
   public readonly profile = signal<AppUser>(null);
   public readonly profileValidations = signal<Record<string, IMessage[]>>({});
   public readonly profileLoading = signal(false);
   public readonly accountLoading = signal(false);
   public readonly fullName = signal('');
   public readonly email = signal('');
   public readonly username = signal('');
   public readonly password = signal('');
   public readonly confirmPassword = signal('');
   public readonly accountValidations = signal<Record<string, IMessage[]>>({});
   public readonly passwordValidations = signal<Record<string, IMessage[]>>({});
   public readonly passwordLoading = signal(false);
   public readonly isSynced = computed(
      () =>
         this.profileLoading() ||
         (this.profile()?.authEmail == this.userSession().email &&
            this.profile()?.authName == this.userSession().fullName)
   );

   public readonly passwordStrengthMessages = [UserValidations.PASSWORD_STRENGTH_MESSAGE];
   public readonly syncProfileMessage: IMessage;
   private readonly userSession: Signal<Session>;

   private readonly userApi = inject(UserApi);
   private readonly sessionApi = inject(SessionApi);
   private readonly appUserApi = inject(AppUserApi);
   private readonly state = inject(State);
   public constructor() {
      this.userSession = this.state.userSession.signal();
      this.syncProfileMessage = {
         text: 'Your profile information is not synchronized across all servers',
         type: MessageTypes.Warning,
         action: {
            text: 'Sync',
            do: () => this.syncUserProfile()
         }
      };

      effect(() => {
         this.email.set(this.profile()?.authEmail ?? '');
         this.fullName.set(this.profile()?.authName ?? '');
         this.username.set(this.profile()?.username ?? '');
      });
   }

   public ngOnInit(): void {
      this.loadAppUserProfile();
   }

   public cleanProfileValidation(key: string): void {
      Validator.cleanSignal(key, this.profileValidations);
   }

   public cleanAccountValidation(key: string): void {
      Validator.cleanSignal(key, this.accountValidations);
   }

   public cleanPasswordValidation(key: string): void {
      Validator.cleanSignal(key, this.passwordValidations);
   }

   public async loadAppUserProfile(): Promise<void> {
      try {
         this.profileLoading.set(true);
         const response = await firstValueFrom(this.appUserApi.getAppUserProfile());
         this.profile.set(new AppUser(response.data as GetAppUserDto));
      } finally {
         this.profileLoading.set(false);
      }
   }

   public async syncUserProfile(force: boolean = false): Promise<void> {
      if (
         !force &&
         (this.accountLoading() || this.profileLoading() || this.passwordLoading() || this.profile() == null)
      ) {
         return;
      }

      try {
         this.profileLoading.set(true);
         const response = await firstValueFrom(this.appUserApi.updateAppUserInfo());

         if (!response.success) {
            this.state.siteMessage.value = {
               text: 'Failed to synchronize profile across servers',
               type: MessageTypes.Warning
            };
            return;
         }

         this.state.siteMessage.value = {
            text: 'User profile successfully synchronized across servers',
            type: MessageTypes.Success
         };
         this.profile.set(new AppUser(response.data as GetAppUserDto));
      } finally {
         this.profileLoading.set(false);
      }
   }

   public async handleProfileSubmit(): Promise<void> {
      if (this.accountLoading() || this.profileLoading() || this.passwordLoading() || this.profile() == null) {
         return;
      }

      try {
         this.profileLoading.set(true);

         const data = {
            email: this.email(),
            fullName: this.fullName()
         };

         const validations = UserValidator.validateUserUpdate(data);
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

         // Sync to monolith database with fresh token containing updated claims
         this.state.siteMessage.value = {
            text: 'User updated successfully. Synchronizing profile across servers...',
            type: MessageTypes.Success
         };
         await this.syncUserProfile(true);
      } finally {
         this.profileLoading.set(false);
      }
   }

   public async handleAccountSubmit(): Promise<void> {
      if (this.accountLoading() || this.profileLoading() || this.passwordLoading() || this.profile() == null) {
         return;
      }

      try {
         this.accountLoading.set(true);

         const data = {
            username: this.username()
         };

         const validations = AppUserValidator.validateAppUserAccount(data);
         if (!Validator.isValid(validations)) {
            this.accountValidations.set(validations);
            return;
         }

         const response = await firstValueFrom(this.appUserApi.updateAppUserUsername(data));

         if (!response.success) {
            this.accountValidations.set(Validator.responseToMessages(response.messages));
            this.state.siteMessage.value = {
               text: 'User could not be updated. Check the validation messages on each field',
               type: MessageTypes.Warning
            };
            return;
         }

         this.state.siteMessage.value = {
            text: 'Username updated successfully',
            type: MessageTypes.Success
         };
         this.profile.set(new AppUser(response.data as GetAppUserDto));
      } finally {
         this.accountLoading.set(false);
      }
   }

   public async handlePasswordSubmit(): Promise<void> {
      if (this.accountLoading() || this.passwordLoading() || this.profileLoading() || this.profile() == null) {
         return;
      }

      try {
         this.passwordLoading.set(true);

         const data = {
            password: this.password()
         };

         const validations: Record<string, IMessage[]> = {
            ...UserValidator.validateUserPassword(data),
            confirmPassword: []
         };

         Validator.check(
            this.confirmPassword(),
            validations.confirmPassword,
            "Passwords don't match",
            (value) => value == data.password
         );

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
