import { inject } from '@angular/core';
import { CanActivateFn, Router, UrlTree } from '@angular/router';

import { firstValueFrom } from 'rxjs';

import { OrganizationApi } from '@meracq/apis';
import { GetOrganizationDto } from '@meracq/common/dtos';
import { Organization } from '@meracq/models';
import { State } from '@meracq/state';

import { authGuard } from '../auth/auth-guard';

export const mainLayoutGuard: CanActivateFn = async (route, routerState) => {
   const router = inject(Router);
   const state = inject(State);
   const organizationApi = inject(OrganizationApi);

   const auth = authGuard(route, routerState);
   if (auth instanceof UrlTree) {
      return auth;
   }

   if (state.userSession.value?.emailVerified) {
      const response = await firstValueFrom(organizationApi.listUserOrganizations());

      if (!response.success) {
         const target = router.createUrlTree(['']);

         const navigate = !router.isActive(target, {
            paths: 'exact',
            queryParams: 'ignored',
            fragment: 'ignored',
            matrixParams: 'ignored'
         });

         return !navigate || target;
      }

      state.userOrganizations.value = (response.data as GetOrganizationDto[]).map((item) => new Organization(item));
   }

   return true;
};
