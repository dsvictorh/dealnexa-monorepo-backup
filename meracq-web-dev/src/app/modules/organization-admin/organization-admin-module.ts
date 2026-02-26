import { CommonModule } from '@angular/common';
import { NgModule } from '@angular/core';

import { SharedModule } from '@meracq/shared/shared-module';

import { CompanyMembersComponent } from './components/company-members/company-members.component';
import { CompanyTeamsComponent } from './components/company-teams/company-teams.component';
import { OrganizationTeamMembersComponent } from './components/organization-team-members/organization-team-members.component';
import { OrganizationAdminRoutingModule } from './organization-admin-routing-module';
import { CompaniesPage } from './pages/companies/companies.page';
import { CompanyPage } from './pages/company/company.page';
import { MembersPage } from './pages/members/members.page';
import { SettingsPage } from './pages/settings/settings.page';
import { TeamMembersPage } from './pages/team-members/team-members.page';
import { TeamsPage } from './pages/teams/teams.page';

@NgModule({
   declarations: [
      SettingsPage,
      MembersPage,
      CompaniesPage,
      CompanyPage,
      TeamsPage,
      TeamMembersPage,
      OrganizationTeamMembersComponent,
      CompanyMembersComponent,
      CompanyTeamsComponent
   ],
   imports: [CommonModule, OrganizationAdminRoutingModule, SharedModule]
})
export class OrganizationAdminModule {}
