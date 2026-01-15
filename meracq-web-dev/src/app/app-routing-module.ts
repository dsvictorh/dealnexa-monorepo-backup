import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';

import { ErrorComponent } from '@meracq/shared/components';
import { AuthLayout, MainLayout } from '@meracq/shared/layouts';

import { authGuard } from './guards/auth/auth-guard';

const routes: Routes = [
   {
      path: '',
      component: MainLayout,
      canActivate: [authGuard],
      children: []
   },
   {
      path: '',
      component: AuthLayout,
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
