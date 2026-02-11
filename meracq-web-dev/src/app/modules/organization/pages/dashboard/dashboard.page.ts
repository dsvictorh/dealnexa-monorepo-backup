import { ChangeDetectionStrategy, Component } from '@angular/core';

@Component({
   selector: 'meracq-dashboard',
   standalone: false,
   templateUrl: './dashboard.page.html',
   styleUrl: './dashboard.page.less',
   changeDetection: ChangeDetectionStrategy.OnPush
})
export class DashboardPage {}
