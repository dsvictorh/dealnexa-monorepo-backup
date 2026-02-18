import { CommonModule } from '@angular/common';
import { NgModule } from '@angular/core';

import { SharedModule } from '@meracq/shared/shared-module';

import { OrganizationAdminRoutingModule } from './organization-admin-routing-module';
import { CompaniesPage } from './pages/companies/companies.page';
import { MembersPage } from './pages/members/members.page';
import { SettingsPage } from './pages/settings/settings.page';

@NgModule({
   declarations: [SettingsPage, MembersPage, CompaniesPage],
   imports: [CommonModule, OrganizationAdminRoutingModule, SharedModule]
})
export class OrganizationAdminModule {}
