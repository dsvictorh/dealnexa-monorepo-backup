import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';

import { CompaniesPage } from './pages/companies/companies.page';
import { CompanyPage } from './pages/company/company.page';
import { MembersPage } from './pages/members/members.page';
import { PaymentsPage } from './pages/payments/payments.page';
import { SettingsPage } from './pages/settings/settings.page';
import { TeamMembersPage } from './pages/team-members/team-members.page';
import { TeamsPage } from './pages/teams/teams.page';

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
      path: 'teams',
      data: { title: 'Organization Teams' },
      component: TeamsPage
   },
   {
      path: 'teams/:organizationTeamId',
      component: TeamMembersPage
   },
   {
      path: 'companies',
      data: { title: 'Portfolio Companies' },
      component: CompaniesPage
   },
   {
      path: 'companies/:organizationCompanyId',
      component: CompanyPage
   },
   {
      path: 'payments',
      data: { title: 'Payment Settings' },
      component: PaymentsPage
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
