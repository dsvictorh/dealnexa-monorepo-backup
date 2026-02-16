import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';

import { MessageTypes, OrganizationRoles } from '@meracq/common/enums';
import { State } from '@meracq/state';

export const organizationRoleGuard: CanActivateFn = (route) => {
   const router = inject(Router);
   const state = inject(State);

   const organization = state.activeOrganization.value;
   if (organization == null) {
      console.error('"organizationRoleGuard" cannot be used in routes without the "organizationGuard" parent guard');
      state.siteMessage.value = {
         type: MessageTypes.Danger,
         text: 'An unknown error has occurred while navigating'
      };
      return false;
   }

   const role = (route.data?.role as OrganizationRoles) ?? OrganizationRoles.None;
   if (organization.organizationRole < role) {
      return router.createUrlTree(['not-found']);
   }

   state.activeOrganization.value = organization;
   return true;
};
