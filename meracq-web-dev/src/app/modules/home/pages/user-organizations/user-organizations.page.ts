import { ChangeDetectionStrategy, Component, inject, OnInit, Signal, signal } from '@angular/core';
import { Router } from '@angular/router';

import { firstValueFrom } from 'rxjs';

import { OrganizationApi } from '@meracq/apis';
import { UserValidations } from '@meracq/common/constants';
import { GetOrganizationDto } from '@meracq/common/dtos';
import { Organization, Session } from '@meracq/models';
import { State } from '@meracq/state';

@Component({
   selector: 'meracq-user-organizations',
   standalone: false,
   templateUrl: './user-organizations.page.html',
   styleUrl: './user-organizations.page.less',
   changeDetection: ChangeDetectionStrategy.OnPush
})
export class UserOrganizationsPage implements OnInit {
   public readonly organizations = signal<Organization[]>([]);

   public readonly userSession: Signal<Session>;

   public USER_NOT_VERIFIED = UserValidations.USER_NOT_VERIFIED;

   private readonly router = inject(Router);
   private readonly state = inject(State);
   private readonly organizationApi = inject(OrganizationApi);
   public constructor() {
      this.userSession = this.state.userSession.signal();
   }

   public async ngOnInit(): Promise<void> {
      const response = await firstValueFrom(this.organizationApi.listUserOrganizations(true));
      if (response.success) {
         const organizations = (response.data as GetOrganizationDto[]).map(
            (organization) => new Organization(organization)
         );

         this.organizations.set(organizations);
         this.state.userOrganizations.value = organizations;
      }
   }

   public createOrganization(): void {
      this.state.createOrganization.next();
   }

   public goToOrganization(organization: Organization): void {
      this.router.navigate(['organization', organization.url]);
   }
}
