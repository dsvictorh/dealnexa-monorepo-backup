import { CommonModule } from '@angular/common';
import { NgModule } from '@angular/core';

import { SharedModule } from '@meracq/shared/shared-module';

import { CreateUpdateDealComponent } from './components/create-update-deal/create-update-deal.component';
import { TransactionWorkspaceDealOverviewComponent } from './components/transaction-workspace-deal-overview/transaction-workspace-deal-overview.component';
import { OrganizationRoutingModule } from './organization-routing-module';
import { DashboardPage } from './pages/dashboard/dashboard.page';
import { TransactionWorkspaceDealPage } from './pages/transaction-workspace-deal/transaction-workspace-deal.page';
import { TransactionWorskpacePage } from './pages/transaction-worskpace/transaction-worskpace.page';
import { HasAccessPipe } from './pipes/has-access/has-access-pipe';
import { PriorityColorPipe } from './pipes/priority-color/priority-color-pipe';
import { ProgressColorPipe } from './pipes/progress-color/progress-color-pipe';

@NgModule({
   declarations: [
      DashboardPage,
      TransactionWorskpacePage,
      TransactionWorkspaceDealPage,
      PriorityColorPipe,
      ProgressColorPipe,
      TransactionWorkspaceDealOverviewComponent,
      HasAccessPipe,
      CreateUpdateDealComponent
   ],
   imports: [CommonModule, OrganizationRoutingModule, SharedModule]
})
export class OrganizationModule {}
