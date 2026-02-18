import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';

import { CompaniesPage } from './pages/companies/companies.page';
import { MembersPage } from './pages/members/members.page';
import { SettingsPage } from './pages/settings/settings.page';

const routes: Routes = [
   {
      path: '',
      redirectTo: '/not-found',
      pathMatch: 'full'
   },
   {
      path: 'members',
      data: { title: 'Organization Members' },
      component: MembersPage
   },
   {
      path: 'companies',
      data: { title: 'Portfolio Companies' },
      component: CompaniesPage
   },
   {
      path: 'settings',
      data: { title: 'Organization Settings' },
      component: SettingsPage
   }
];

@NgModule({
   imports: [RouterModule.forChild(routes)],
   exports: [RouterModule]
})
export class OrganizationAdminRoutingModule {}
