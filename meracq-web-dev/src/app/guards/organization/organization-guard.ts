import { inject } from '@angular/core';
import { CanActivateChildFn, Router } from '@angular/router';

import { State } from '@meracq/state';

export const organizationGuard: CanActivateChildFn = (childRoute) => {
   const router = inject(Router);
   const state = inject(State);

   let route = childRoute;
   let url: string;

   do {
      url = route.paramMap.get('url');
      route = route.parent;
   } while (url == null && route != null);

   if (url == null) {
      console.error('Organization guard cannot be used in routes without the "url" route param');
      return router.createUrlTree(['not-found']);
   }

   const organizations = state.userOrganizations.value;
   const organization = organizations.find((item) => item.url == url);

   if (organization == null) {
      return router.createUrlTree(['not-found']);
   }

   state.activeOrganization.value = organization;
   return true;
};
