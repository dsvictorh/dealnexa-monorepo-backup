import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';

import { OrganizationRoles } from '@meracq/common/enums';
import { mainLayoutGuard, organizationGuard, organizationRoleGuard, sessionGuard } from '@meracq/guards';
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
            canActivate: [organizationGuard],
            children: [
               {
                  path: '',
                  loadChildren: () =>
                     import('./modules/organization/organization-module').then((m) => m.OrganizationModule)
               },
               {
                  path: 'admin',
                  data: { role: OrganizationRoles.Admin },
                  canActivate: [organizationRoleGuard],
                  loadChildren: () =>
                     import('./modules/organization-admin/organization-admin-module').then(
                        (m) => m.OrganizationAdminModule
                     )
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
      data: { code: 404, description: "So sorry, we couldn't find what you were looking for…" }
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
