import { CommonModule } from '@angular/common';
import { NgModule } from '@angular/core';

import { SharedModule } from '@meracq/shared/shared-module';

import { CreateUpdateDealComponent } from './components/create-update-deal/create-update-deal.component';
import { TransactionWorkspaceDealFinancialsComponent } from './components/transaction-workspace-deal-financials/transaction-workspace-deal-financials.component';
import { TransactionWorkspaceDealHeaderComponent } from './components/transaction-workspace-deal-header/transaction-workspace-deal-header.component';
import { TransactionWorkspaceDealMembersComponent } from './components/transaction-workspace-deal-members/transaction-workspace-deal-members.component';
import { TransactionWorkspaceDealOverviewComponent } from './components/transaction-workspace-deal-overview/transaction-workspace-deal-overview.component';
import { TransactionWorkspaceDealTasksComponent } from './components/transaction-workspace-deal-tasks/transaction-workspace-deal-tasks.component';
import { TransactionWorkspaceDealUsersComponent } from './components/transaction-workspace-deal-users/transaction-workspace-deal-users.component';
import { OrganizationRoutingModule } from './organization-routing-module';
import { DashboardPage } from './pages/dashboard/dashboard.page';
import { TransactionWorkspaceDealPage } from './pages/transaction-workspace-deal/transaction-workspace-deal.page';
import { TransactionWorskpacePage } from './pages/transaction-worskpace/transaction-worskpace.page';
import { HasAccessPipe } from './pipes/has-access/has-access-pipe';
import { PriorityColorPipe } from './pipes/priority-color/priority-color-pipe';
import { ProgressColorPipe } from './pipes/progress-color/progress-color-pipe';
import { TaskStatusColorPipe } from './pipes/task-status-color/task-status-color-pipe';

@NgModule({
   declarations: [
      DashboardPage,
      TransactionWorskpacePage,
      TransactionWorkspaceDealPage,
      PriorityColorPipe,
      ProgressColorPipe,
      TransactionWorkspaceDealOverviewComponent,
      HasAccessPipe,
      CreateUpdateDealComponent,
      TransactionWorkspaceDealHeaderComponent,
      TransactionWorkspaceDealTasksComponent,
      TaskStatusColorPipe,
      TransactionWorkspaceDealMembersComponent,
      TransactionWorkspaceDealFinancialsComponent,
      TransactionWorkspaceDealUsersComponent
   ],
   imports: [CommonModule, OrganizationRoutingModule, SharedModule]
})
export class OrganizationModule {}
