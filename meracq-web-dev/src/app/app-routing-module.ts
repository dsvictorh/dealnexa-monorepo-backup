import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';

import { mainLayoutGuard, organizationGuard, sessionGuard } from '@meracq/guards';
import { ErrorComponent } from '@meracq/shared/components/error/error.component';
import { AuthLayout } from '@meracq/shared/layouts/auth/auth.layout';
import { MainLayout } from '@meracq/shared/layouts/main/main.layout';

const routes: Routes = [
   {
      path: '',
      component: MainLayout,
      canActivate: [mainLayoutGuard],
      runGuardsAndResolvers: 'pathParamsChange',
      children: [
         {
            path: '',
            loadChildren: () => import('./modules/home/home-module').then((m) => m.HomeModule)
         },
         {
            path: 'organization/:url',
            canActivateChild: [organizationGuard],
            children: [
               {
                  path: '',
                  loadChildren: () =>
                     import('./modules/organization/organization-module').then((m) => m.OrganizationModule)
               }
            ]
         }
      ]
   },
   {
      path: '',
      component: AuthLayout,
      canActivate: [sessionGuard],
      loadChildren: () => import('./modules/auth/auth-module').then((m) => m.AuthModule)
   },
   {
      path: 'not-found',
      component: ErrorComponent,
      data: { code: 404, title: 'Not Found' }
   },
   {
      path: '**',
      redirectTo: '/not-found'
   }
];

@NgModule({
   imports: [RouterModule.forRoot(routes)],
   exports: [RouterModule]
})
export class AppRoutingModule {}
