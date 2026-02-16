import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';

import { MessageTypes } from '@meracq/common/enums';
import { State } from '@meracq/state';

export const organizationGuard: CanActivateFn = (childRoute) => {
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
      state.siteMessage.value = {
         type: MessageTypes.Danger,
         text: 'An unknown error has occurred while navigating'
      };
      return false;
   }

   const organizations = state.userOrganizations.value;
   const organization = organizations.find((item) => item.url == url);

   if (organization == null) {
      state.siteMessage.value = {
         type: MessageTypes.Warning,
         text: "Organization doesn't exist or its url recently changed. Reloading organizations..."
      };
      state.changeActiveOrganization(null);
      return router.createUrlTree(['']);
   }

   state.activeOrganization.value = organization;
   return true;
};
