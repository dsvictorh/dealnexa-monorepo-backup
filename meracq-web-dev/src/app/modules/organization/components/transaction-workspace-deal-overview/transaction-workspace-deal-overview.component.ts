import { ChangeDetectionStrategy, Component, input } from '@angular/core';

import { DealPermissions, dealProgressOptions, OrganizationCompanyRoles } from '@meracq/common/enums';
import { Deal, DealAccess } from '@meracq/models';

@Component({
   selector: 'meracq-transaction-workspace-deal-overview',
   standalone: false,
   templateUrl: './transaction-workspace-deal-overview.component.html',
   styleUrl: './transaction-workspace-deal-overview.component.less',
   changeDetection: ChangeDetectionStrategy.OnPush
})
export class TransactionWorkspaceDealOverviewComponent {
   public readonly deal = input.required<Deal>();
   public readonly dealAccess = input.required<DealAccess>();
   public readonly canEdit = input.required<boolean>();

   public readonly DealPermissions = DealPermissions;
   public readonly OrganizationCompanyRoles = OrganizationCompanyRoles;
   public dealProgressOptions = dealProgressOptions;
}
