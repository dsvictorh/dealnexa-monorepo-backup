import { ChangeDetectionStrategy, Component } from '@angular/core';

@Component({
   selector: 'meracq-back-link',
   standalone: false,
   templateUrl: './back-link.component.html',
   styleUrl: './back-link.component.less',
   changeDetection: ChangeDetectionStrategy.OnPush
})
export class BackLinkComponent {}
