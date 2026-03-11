import { A11yModule } from '@angular/cdk/a11y';
import { CdkObserveContent } from '@angular/cdk/observers';
import { CommonModule } from '@angular/common';
import { NgModule } from '@angular/core';
import { RouterModule } from '@angular/router';

import { NgxStripeModule } from 'ngx-stripe';

import { BackLinkComponent } from './components/back-link/back-link.component';
import { ButtonComponent } from './components/button/button.component';
import { ButtonLineComponent } from './components/button-line/button-line.component';
import { ChipComponent } from './components/chip/chip.component';
import { ErrorComponent } from './components/error/error.component';
import { FloatingPanelComponent } from './components/floating-panel/floating-panel.component';
import { FormComponent } from './components/form/form.component';
import { CheckboxComponent } from './components/form-control/checkbox/checkbox.component';
import { DatepickerComponent } from './components/form-control/datepicker/datepicker.component';
import { FormControlComponent } from './components/form-control/form-control.component';
import { PasswordComponent } from './components/form-control/password/password.component';
import { PaymentCardComponent } from './components/form-control/payment-card/payment-card.component';
import { SelectComponent } from './components/form-control/select/select.component';
import { TextareaComponent } from './components/form-control/textarea/textarea.component';
import { TextboxComponent } from './components/form-control/textbox/textbox.component';
import { TypeaheadComponent } from './components/form-control/typeahead/typeahead.component';
import { IconComponent } from './components/icon/icon.component';
import { ModalComponent } from './components/modal/modal.component';
import { PaginationComponent } from './components/pagination/pagination.component';
import { PanelComponent } from './components/panel/panel.component';
import { PanelScrollableAreaDirective } from './components/panel/panel-scrollable-area/panel-scrollable-area.directive';
import { PanelControlsComponent } from './components/panel-controls/panel-controls.component';
import { PanelGridComponent } from './components/panel-grid/panel-grid.component';
import { SidePanelComponent } from './components/side-panel/side-panel.component';
import { SnackbarComponent } from './components/snackbar/snackbar.component';
import { TableComponent } from './components/table/table.component';
import { TableCellDirective } from './components/table/table-cell/table-cell.directive';
import { TableColumnComponent } from './components/table/table-column/table-column.component';
import { TableNoResultsDirective } from './components/table/table-no-results/table-no-results.directive';
import { AccessibleClickDirective } from './directives/accessible-click/accessible-click.directive';
import { DeferDirective } from './directives/defer/defer.directive';
import { ScrollIntoViewDirective } from './directives/scroll-into-view/scroll-into-view.directive';
import { TooltipDirective } from './directives/tooltip/tooltip.directive';
import { AuthLayout } from './layouts/auth/auth.layout';
import { MainLayout } from './layouts/main/main.layout';
import { DateColorPipe } from './pipes/date-color/date-color-pipe';
import { IsMemberOwnerPipe } from './pipes/is-member-owner/is-member-owner-pipe';
import { IsTodayPipe } from './pipes/is-today/is-today-pipe';
import { ToAgoPipe } from './pipes/to-ago/to-ago-pipe';
import { ToDisplayDatePipe } from './pipes/to-display-date/to-display-date-pipe';
import { ToMoneyPipe } from './pipes/to-money/to-money-pipe';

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
      ButtonLineComponent,
      PasswordComponent,
      PaymentCardComponent,
      AccessibleClickDirective,
      SnackbarComponent,
      ModalComponent,
      TooltipDirective,
      FormComponent,
      PanelComponent,
      PanelControlsComponent,
      PanelGridComponent,
      TableComponent,
      TableColumnComponent,
      TableCellDirective,
      TableNoResultsDirective,
      SelectComponent,
      PaginationComponent,
      IsMemberOwnerPipe,
      DeferDirective,
      TypeaheadComponent,
      DatepickerComponent,
      PanelScrollableAreaDirective,
      BackLinkComponent,
      SidePanelComponent,
      ChipComponent,
      ScrollIntoViewDirective,
      ToAgoPipe,
      ToMoneyPipe,
      FloatingPanelComponent,
      ToDisplayDatePipe,
      IsTodayPipe,
      TextareaComponent,
      DateColorPipe
   ],
   imports: [CommonModule, RouterModule, A11yModule, CdkObserveContent, NgxStripeModule],
   exports: [
      TextboxComponent,
      IconComponent,
      CheckboxComponent,
      ButtonComponent,
      ButtonLineComponent,
      PasswordComponent,
      PaymentCardComponent,
      AccessibleClickDirective,
      SnackbarComponent,
      ModalComponent,
      TooltipDirective,
      FormComponent,
      PanelComponent,
      PanelControlsComponent,
      PanelGridComponent,
      TableComponent,
      TableColumnComponent,
      TableCellDirective,
      TableNoResultsDirective,
      SelectComponent,
      PaginationComponent,
      IsMemberOwnerPipe,
      DeferDirective,
      TypeaheadComponent,
      DatepickerComponent,
      PanelScrollableAreaDirective,
      BackLinkComponent,
      SidePanelComponent,
      ChipComponent,
      ScrollIntoViewDirective,
      ToAgoPipe,
      ToMoneyPipe,
      FloatingPanelComponent,
      ToDisplayDatePipe,
      IsTodayPipe,
      TextareaComponent,
      DateColorPipe
   ]
})
export class SharedModule {}
