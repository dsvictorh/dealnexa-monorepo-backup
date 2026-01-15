import { ChangeDetectionStrategy, Component } from '@angular/core';

@Component({
   selector: 'meracq-auth',
   standalone: false,
   templateUrl: './auth.layout.html',
   styleUrl: './auth.layout.less',
   changeDetection: ChangeDetectionStrategy.OnPush
})
export class AuthLayout {}
