import { ChangeDetectionStrategy, Component } from '@angular/core';

@Component({
   selector: 'meracq-panel-controls',
   standalone: false,
   templateUrl: './panel-controls.component.html',
   styleUrl: './panel-controls.component.less',
   changeDetection: ChangeDetectionStrategy.OnPush
})
export class PanelControlsComponent {}
