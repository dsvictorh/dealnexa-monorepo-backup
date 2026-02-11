import {
   ChangeDetectionStrategy,
   Component,
   effect,
   ElementRef,
   inject,
   OnDestroy,
   Signal,
   signal,
   viewChild
} from '@angular/core';
import { Router } from '@angular/router';

import { firstValueFrom, Subject, takeUntil } from 'rxjs';

import { OrganizationApi, SessionApi, UserApi } from '@meracq/apis';
import { UserValidations } from '@meracq/common/constants';
import { GetOrganizationDto, InsertUpdateOrganizationDtoValidator, TokenDataDto } from '@meracq/common/dtos';
import { MessageTypes } from '@meracq/common/enums';
import { AccessibleClickEvent, IMessage } from '@meracq/common/interfaces';
import { Validator } from '@meracq/common/utils';
import { Organization, PropObject, Session } from '@meracq/models';
import { SessionService } from '@meracq/services';
import { State } from '@meracq/state';

@Component({
   selector: 'meracq-main',
   standalone: false,
   templateUrl: './main.layout.html',
   styleUrl: './main.layout.less',
   changeDetection: ChangeDetectionStrategy.OnPush
})
export class MainLayout implements OnDestroy {
   public readonly menuExpanded = signal(false);
   public readonly orgExpanded = signal(false);
   public readonly userExpanded = signal(false);
   public readonly title = signal('');
   public readonly newOrgModalOpen = signal(false);
   public readonly organizationName = signal('');
   public readonly organizationUrl = signal('');
   public readonly organizationInternalUsername = signal('');
   public readonly organizationValidations = signal<Record<string, IMessage[]>>({});
   public readonly verificationMessages = signal<IMessage[]>([]);
   public readonly loading = signal(false);

   public readonly userSession: Signal<Session>;
   public readonly userOrganizations: Signal<Organization[]>;
   public readonly activeOrganization: Signal<Organization>;
   public readonly toggleMenu: Record<string, { menu: string; organization: string }>;
   public readonly verifyEmailMessage: IMessage;
   public readonly verifyEmailSendingMessage: IMessage;
   public readonly verifyEmailCheckingMessage: IMessage;
   public readonly verifyEmailSentMessages: IMessage[];

   public USER_NOT_VERIFIED = UserValidations.USER_NOT_VERIFIED;

   private readonly openRef = viewChild('open', { read: ElementRef });
   private readonly closeRef = viewChild('close', { read: ElementRef });
   private readonly unsubscribe: Subject<void>;

   private readonly router = inject(Router);
   private readonly state = inject(State);
   private readonly organizationApi = inject(OrganizationApi);
   private readonly userApi = inject(UserApi);
   private readonly sessionApi = inject(SessionApi);
   private readonly sessionService = inject(SessionService);
   public constructor() {
      const siteTitle = this.state.siteTitle.signal();
      this.toggleMenu = {
         true: { menu: 'chevron_backward', organization: 'keyboard_arrow_up' },
         false: { menu: 'chevron_forward', organization: 'keyboard_arrow_down' }
      };

      this.verifyEmailMessage = {
         text: 'Your email has not been verified. Some features in the system will not be avaialable',
         type: MessageTypes.Warning,
         action: {
            text: 'Send Email',
            do: () => this.sendVerificationEmail()
         }
      };

      this.verifyEmailSendingMessage = {
         text: 'Sending verification email message. Please wait...',
         type: MessageTypes.Info
      };

      this.verifyEmailCheckingMessage = {
         text: 'Checking user email verification. Please wait...',
         type: MessageTypes.Info
      };

      this.verifyEmailSentMessages = [
         {
            ...this.verifyEmailMessage,
            action: {
               ...this.verifyEmailMessage.action,
               text: 'Send Again'
            }
         },
         {
            text: 'Verification email sent: use the confirm link and come back to this screen to finish veritication',
            type: MessageTypes.Success,
            action: {
               text: 'Check Verification',
               do: () => this.checkVerificationStatus()
            }
         }
      ];

      this.verificationMessages.set([this.verifyEmailMessage]);
      this.userSession = this.state.userSession.signal();
      this.userOrganizations = this.state.userOrganizations.signal();
      this.activeOrganization = this.state.activeOrganization.signal();
      this.unsubscribe = new Subject();
      this.state.globalClickAttribute.pipe(takeUntil(this.unsubscribe)).subscribe((value) => {
         if (value != 'organization') {
            this.orgExpanded.set(false);
         }

         if (value != 'user') {
            this.userExpanded.set(false);
         }
      });

      effect(() => {
         this.title.set(siteTitle());
      });

      this.state.createOrganization.pipe(takeUntil(this.unsubscribe)).subscribe(() => {
         this.openNewOrgModal();
      });
   }

   public ngOnDestroy(): void {
      this.unsubscribe.next();
      this.unsubscribe.complete();
   }

   public cleanValidation(key: string): void {
      Validator.cleanSignal(key, this.organizationValidations);
   }

   public toggleFocusedMenu(e: AccessibleClickEvent, open: boolean): void {
      this.menuExpanded.set(open);
      if (e instanceof KeyboardEvent) {
         setTimeout(() => {
            if (open) {
               this.closeRef().nativeElement.focus();
            } else {
               this.openRef().nativeElement.focus();
            }
         }, 0);
      }
   }

   public async listOrganizations(): Promise<boolean> {
      const response = await firstValueFrom(this.organizationApi.listUserOrganizations());
      if (response.success) {
         this.state.userOrganizations.value = (response.data as GetOrganizationDto[]).map(
            (organization) => new Organization(organization)
         );
      }

      return response.success;
   }

   public async handleNewOrgModalSubmit(): Promise<void> {
      if (this.loading()) {
         return;
      }

      try {
         this.loading.set(true);

         const data = {
            name: this.organizationName(),
            url: this.organizationUrl(),
            internalUsername: this.organizationInternalUsername()
         };

         const validations = InsertUpdateOrganizationDtoValidator.validate(data);
         if (!Validator.isValid(validations)) {
            this.organizationValidations.set(validations);
            return;
         }

         const response = await firstValueFrom(this.organizationApi.insertOrganization(data));
         if (!response.success) {
            this.organizationValidations.set(Validator.responseToMessages(response.messages));
            return;
         }

         this.newOrgModalOpen.set(false);
         if (await this.listOrganizations()) {
            this.state.siteMessage.value = { text: 'Organization created successfully', type: MessageTypes.Success };
            this.goToOrganization(new Organization(response.data as PropObject));
         } else {
            this.state.siteMessage.value = {
               text: 'Organization created but failed to refresh organization list',
               type: MessageTypes.Success,
               action: {
                  text: 'Reload Site',
                  do: () => {
                     window.location.reload();
                  }
               }
            };
         }
      } finally {
         this.loading.set(false);
      }
   }

   public openNewOrgModal(): void {
      this.newOrgModalOpen.set(true);
      this.orgExpanded.set(false);
   }

   public handleNewOrgModalClose(): void {
      this.organizationName.set('');
      this.organizationUrl.set('');
      this.organizationInternalUsername.set('');
   }

   public goToOrganization(organization: Organization): void {
      this.orgExpanded.set(false);
      this.router.navigate(['organization', organization.url]);
   }

   public logout(): void {
      this.state.logout();
   }

   public async sendVerificationEmail(): Promise<void> {
      if (this.loading()) {
         return;
      }

      try {
         this.loading.set(true);
         this.verificationMessages.set([this.verifyEmailSendingMessage]);

         const response = await firstValueFrom(this.userApi.verifyUser());
         if (!response.success) {
            this.verificationMessages.set([this.verifyEmailMessage]);
            return;
         }

         this.verificationMessages.set(this.verifyEmailSentMessages);
      } finally {
         this.loading.set(false);
      }
   }

   public async checkVerificationStatus(): Promise<void> {
      if (this.loading()) {
         return;
      }

      try {
         this.verificationMessages.set([this.verifyEmailCheckingMessage]);

         const response = await firstValueFrom(this.sessionApi.refreshSession());
         this.sessionService.sessionRefreshed.next(response.data as TokenDataDto);
         this.verificationMessages.set([this.verifyEmailMessage]);
      } finally {
         this.loading.set(false);
      }
   }
}
