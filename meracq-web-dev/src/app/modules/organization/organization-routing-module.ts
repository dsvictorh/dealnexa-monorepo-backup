import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';

import { DashboardPage } from './pages/dashboard/dashboard.page';
import { TransactionWorkspaceDealPage } from './pages/transaction-workspace-deal/transaction-workspace-deal.page';
import { TransactionWorskpacePage } from './pages/transaction-worskpace/transaction-worskpace.page';

const routes: Routes = [
   {
      path: '',
      component: DashboardPage,
      data: { title: 'Overview' }
   },
   {
      path: 'workspace',
      component: TransactionWorskpacePage,
      data: { title: 'Transaction Workspace' }
   },
   {
      path: 'workspace/:dealId',
      component: TransactionWorkspaceDealPage
   }
];

@NgModule({
   imports: [RouterModule.forChild(routes)],
   exports: [RouterModule]
})
export class OrganizationRoutingModule {}
