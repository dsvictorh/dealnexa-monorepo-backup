import { A11yModule } from '@angular/cdk/a11y';
import { CdkObserveContent } from '@angular/cdk/observers';
import { CommonModule } from '@angular/common';
import { NgModule } from '@angular/core';
import { RouterModule } from '@angular/router';

import { ButtonComponent } from './components/button/button.component';
import { ButtonLineComponent } from './components/button-line/button-line.component';
import { ErrorComponent } from './components/error/error.component';
import { FormComponent } from './components/form/form.component';
import { CheckboxComponent } from './components/form-control/checkbox/checkbox.component';
import { FormControlComponent } from './components/form-control/form-control.component';
import { PasswordComponent } from './components/form-control/password/password.component';
import { TextboxComponent } from './components/form-control/textbox/textbox.component';
import { IconComponent } from './components/icon/icon.component';
import { ModalComponent } from './components/modal/modal.component';
import { PanelComponent } from './components/panel/panel.component';
import { PanelControlsDirective } from './components/panel/panel-controls/panel-controls.directive';
import { SnackbarComponent } from './components/snackbar/snackbar.component';
import { TableComponent } from './components/table/table.component';
import { TableCellDirective } from './components/table/table-cell/table-cell.directive';
import { TableColumnComponent } from './components/table/table-column/table-column.component';
import { TableNoResultsDirective } from './components/table/table-no-results/table-no-results.directive';
import { AccessibleClickDirective } from './directives/accessible-click/accessible-click.directive';
import { TooltipDirective } from './directives/tooltip/tooltip.directive';
import { AuthLayout } from './layouts/auth/auth.layout';
import { MainLayout } from './layouts/main/main.layout';

@NgModule({
   declarations: [
      AuthLayout,
      MainLayout,
      FormControlComponent,
      TextboxComponent,
      IconComponent,
      CheckboxComponent,
      ErrorComponent,
      ButtonComponent,
      PasswordComponent,
      AccessibleClickDirective,
      SnackbarComponent,
      ModalComponent,
      TooltipDirective,
      FormComponent,
      PanelComponent,
      PanelControlsDirective,
      ButtonLineComponent,
      TableComponent,
      TableColumnComponent,
      TableCellDirective,
      TableNoResultsDirective
   ],
   imports: [CommonModule, RouterModule, A11yModule, CdkObserveContent],
   exports: [
      TextboxComponent,
      IconComponent,
      CheckboxComponent,
      ButtonComponent,
      PasswordComponent,
      AccessibleClickDirective,
      SnackbarComponent,
      ModalComponent,
      TooltipDirective,
      FormComponent,
      PanelComponent,
      PanelControlsDirective,
      TableComponent,
      TableColumnComponent,
      TableCellDirective,
      TableNoResultsDirective
   ]
})
export class SharedModule {}
