import { CommonModule } from '@angular/common';
import { NgModule } from '@angular/core';

import { SharedModule } from '@meracq/shared/shared-module';

import { BillingCustomerComponent } from './components/billing-customer/billing-customer.component';
import { CompanyMembersComponent } from './components/company-members/company-members.component';
import { CompanyTeamsComponent } from './components/company-teams/company-teams.component';
import { PaymentMethodsComponent } from './components/payment-methods/payment-methods.component';
import { SubscriptionSeatsComponent } from './components/subscription-seats/subscription-seats.component';
import { OrganizationAdminRoutingModule } from './organization-admin-routing-module';
import { CompaniesPage } from './pages/companies/companies.page';
import { CompanyPage } from './pages/company/company.page';
import { MembersPage } from './pages/members/members.page';
import { PaymentsPage } from './pages/payments/payments.page';
import { SettingsPage } from './pages/settings/settings.page';
import { TeamMembersPage } from './pages/team-members/team-members.page';
import { TeamsPage } from './pages/teams/teams.page';

@NgModule({
   declarations: [
      SettingsPage,
      MembersPage,
      CompaniesPage,
      CompanyPage,
      PaymentsPage,
      TeamsPage,
      TeamMembersPage,
      CompanyMembersComponent,
      CompanyTeamsComponent,
      SubscriptionSeatsComponent,
      BillingCustomerComponent,
      PaymentMethodsComponent
   ],
   imports: [CommonModule, OrganizationAdminRoutingModule, SharedModule]
})
export class OrganizationAdminModule {}
