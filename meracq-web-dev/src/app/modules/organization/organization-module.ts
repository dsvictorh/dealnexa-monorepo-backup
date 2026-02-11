import { CommonModule } from '@angular/common';
import { NgModule } from '@angular/core';

import { OrganizationRoutingModule } from './organization-routing-module';
import { DashboardPage } from './pages/dashboard/dashboard.page';

@NgModule({
   declarations: [DashboardPage],
   imports: [CommonModule, OrganizationRoutingModule]
})
export class OrganizationModule {}
