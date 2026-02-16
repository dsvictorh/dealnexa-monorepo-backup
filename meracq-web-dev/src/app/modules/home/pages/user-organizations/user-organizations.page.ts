import { ChangeDetectionStrategy, Component, effect, inject, OnInit, Signal, signal } from '@angular/core';
import { Router } from '@angular/router';

import { firstValueFrom } from 'rxjs';

import { OrganizationApi } from '@meracq/apis';
import { UserValidations } from '@meracq/common/constants';
import { GetUserOrganizationDto } from '@meracq/common/dtos';
import { Session, UserOrganization } from '@meracq/models';
import { State } from '@meracq/state';

@Component({
   selector: 'meracq-user-organizations',
   standalone: false,
   templateUrl: './user-organizations.page.html',
   styleUrl: './user-organizations.page.less',
   changeDetection: ChangeDetectionStrategy.OnPush
})
export class UserOrganizationsPage implements OnInit {
   public readonly organizations = signal<UserOrganization[]>([]);
   /* TEMP VALUES FOR COMPONENT TESTING */
   public readonly inputValue = signal(0);
   public readonly outputValue = signal('');
   public readonly value = signal<UserOrganization>(null);
   public readonly page = signal(5);
   /* END TEMP */

   public readonly userSession: Signal<Session>;

   public USER_NOT_VERIFIED = UserValidations.USER_NOT_VERIFIED;

   private readonly router = inject(Router);
   private readonly state = inject(State);
   private readonly organizationApi = inject(OrganizationApi);
   public constructor() {
      this.userSession = this.state.userSession.signal();
      /* TEMP VALUES FOR COMPONENT TESTING */
      effect(() => {
         this.inputValue.set(this.value()?.id);
         this.outputValue.set(this.value()?.name);
      });
      /* END TEMP */
   }

   public async ngOnInit(): Promise<void> {
      if (!this.state.userSession.value.emailVerified) {
         return;
      }

      const response = await firstValueFrom(this.organizationApi.listUserOrganizations());
      if (response.success) {
         const organizations = (response.data as GetUserOrganizationDto[]).map(
            (organization) => new UserOrganization(organization)
         );

         this.organizations.set(organizations);
         this.state.userOrganizations.value = organizations;
         /* TEMP VALUES FOR COMPONENT TESTING */
         this.value.set(organizations[0]);
         /* END TEMP */
      }

      /* TEMP VALUES FOR COMPONENT TESTING */
      setTimeout(() => {
         this.value.set(this.organizations()[1]);
      }, 2000);
      /* END TEMP */
   }

   public createOrganization(): void {
      this.state.createOrganization.next();
   }

   public goToOrganization(organization: UserOrganization): void {
      this.router.navigate(['organization', organization.url]);
   }
}
