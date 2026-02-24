import { inject } from '@angular/core';
import { CanActivateFn, Router, UrlTree } from '@angular/router';

import { firstValueFrom } from 'rxjs';

import { OrganizationApi } from '@meracq/apis';
import { GetUserOrganizationDto } from '@meracq/common/dtos';
import { UserOrganization } from '@meracq/models';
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

   if (routerState.url == '' || routerState.url == '/') {
      return true;
   }

   if (state.userSession.value?.emailVerified) {
      try {
         const response = await firstValueFrom(organizationApi.listUserOrganizations());

         if (!response.success) {
            state.changeActiveOrganization(null);
            return router.createUrlTree(['']);
         }

         state.userOrganizations.value = (response.data as GetUserOrganizationDto[]).map(
            (item) => new UserOrganization(item)
         );
      } catch {
         state.changeActiveOrganization(null);
         return router.createUrlTree(['']);
      }
   }

   return true;
};
