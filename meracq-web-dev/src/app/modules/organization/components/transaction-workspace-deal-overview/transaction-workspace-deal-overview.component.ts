import { ChangeDetectionStrategy, Component, input } from '@angular/core';

import { Deal } from '@meracq/models';

@Component({
   selector: 'meracq-transaction-workspace-deal-overview',
   standalone: false,
   templateUrl: './transaction-workspace-deal-overview.component.html',
   styleUrl: './transaction-workspace-deal-overview.component.less',
   changeDetection: ChangeDetectionStrategy.OnPush
})
export class TransactionWorkspaceDealOverviewComponent {
   public readonly deal = input.required<Deal>();
}
