import { ChangeDetectionStrategy, Component } from '@angular/core';

@Component({
   selector: 'meracq-main',
   standalone: false,
   templateUrl: './main.layout.html',
   styleUrl: './main.layout.less',
   changeDetection: ChangeDetectionStrategy.OnPush
})
export class MainLayout {}
