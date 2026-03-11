import { ChangeDetectionStrategy, Component, inject, Signal } from '@angular/core';

import { OrganizationRoles } from '@meracq/common/enums';
import { UserOrganization } from '@meracq/models';
import { State } from '@meracq/state';

@Component({
   selector: 'meracq-dashboard',
   standalone: false,
   templateUrl: './dashboard.page.html',
   styleUrl: './dashboard.page.less',
   changeDetection: ChangeDetectionStrategy.OnPush
})
export class DashboardPage {
   public readonly activeOrganization: Signal<UserOrganization>;

   public readonly OrganizationRoles = OrganizationRoles;

   private readonly state = inject(State);
   public constructor() {
      this.activeOrganization = this.state.activeOrganization.signal();
   }
}
