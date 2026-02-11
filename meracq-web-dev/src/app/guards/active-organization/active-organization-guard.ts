import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';

import { State } from '@meracq/state';

export const activeOrganizationGuard: CanActivateFn = () => {
   const router = inject(Router);
   const organization = inject(State).activeOrganization.value;

   if (organization != null) {
      return router.createUrlTree(['organization', organization.url]);
   }

   return true;
};
