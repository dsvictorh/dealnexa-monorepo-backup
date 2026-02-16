import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';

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
