import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';

import { activeOrganizationGuard } from '@meracq/guards';

import { UserOrganizationsPage } from './pages/user-organizations/user-organizations.page';

const routes: Routes = [
   {
      path: '',
      canActivate: [activeOrganizationGuard],
      component: UserOrganizationsPage,
      data: { title: 'Organizations' }
   }
];

@NgModule({
   imports: [RouterModule.forChild(routes)],
   exports: [RouterModule]
})
export class HomeRoutingModule {}
