import { CommonModule } from '@angular/common';
import { NgModule } from '@angular/core';

import { SharedModule } from '@meracq/shared/shared-module';

import { HomeRoutingModule } from './home-routing-module';
import { UserOrganizationsPage } from './pages/user-organizations/user-organizations.page';
import { UserSettingsPage } from './pages/user-settings/user-settings.page';

@NgModule({
   declarations: [UserOrganizationsPage, UserSettingsPage],
   imports: [CommonModule, HomeRoutingModule, SharedModule]
})
export class HomeModule {}
