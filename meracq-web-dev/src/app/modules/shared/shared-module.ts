import { CommonModule } from '@angular/common';
import { NgModule } from '@angular/core';
import { RouterModule } from '@angular/router';

import {
   ButtonComponent,
   CheckboxComponent,
   ErrorComponent,
   FormControlComponent,
   IconComponent,
   PasswordComponent,
   TextboxComponent
} from './components';
import { AuthLayout, MainLayout } from './layouts';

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
      PasswordComponent
   ],
   imports: [CommonModule, RouterModule],
   exports: [TextboxComponent, IconComponent, CheckboxComponent, ButtonComponent, PasswordComponent]
})
export class SharedModule {}
