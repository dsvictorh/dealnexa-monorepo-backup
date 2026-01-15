import { CommonModule } from '@angular/common';
import { NgModule } from '@angular/core';

import { SharedModule } from '@meracq/shared/shared-module';

import { AuthRoutingModule } from './auth-routing-module';
import { ContentComponent } from './components/content/content.component';
import { LoginPage } from './pages/login/login.page';
import { SignupPage } from './pages/signup/signup.page';

@NgModule({
   declarations: [LoginPage, ContentComponent, SignupPage],
   imports: [CommonModule, AuthRoutingModule, SharedModule]
})
export class AuthModule {}
