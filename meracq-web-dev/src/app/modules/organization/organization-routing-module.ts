import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';

import { DashboardPage } from './pages/dashboard/dashboard.page';
import { TransactionWorskpacePage } from './pages/transaction-worskpace/transaction-worskpace.page';

const routes: Routes = [
   {
      path: '',
      component: DashboardPage
   },
   {
      path: 'workspace',
      component: TransactionWorskpacePage,
      data: { title: 'Transaction Workspace' }
   }
];

@NgModule({
   imports: [RouterModule.forChild(routes)],
   exports: [RouterModule]
})
export class OrganizationRoutingModule {}
