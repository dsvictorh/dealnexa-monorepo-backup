import { CommonModule } from '@angular/common';
import { NgModule } from '@angular/core';

import { SharedModule } from '@meracq/shared/shared-module';

import { OrganizationRoutingModule } from './organization-routing-module';
import { DashboardPage } from './pages/dashboard/dashboard.page';
import { TransactionWorskpacePage } from './pages/transaction-worskpace/transaction-worskpace.page';

@NgModule({
   declarations: [DashboardPage, TransactionWorskpacePage],
   imports: [CommonModule, OrganizationRoutingModule, SharedModule]
})
export class OrganizationModule {}
