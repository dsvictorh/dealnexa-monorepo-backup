import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';

import { State } from '@meracq/state';

export const authGuard: CanActivateFn = () => {
   const router = inject(Router);
   const user = inject(State).userSession.value;

   if (user == null) {
      return router.createUrlTree(['login']);
   }

   return true;
};
