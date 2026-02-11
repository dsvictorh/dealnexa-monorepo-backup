import { CommonModule } from '@angular/common';
import { NgModule } from '@angular/core';

import { SharedModule } from '@meracq/shared/shared-module';

import { AuthRoutingModule } from './auth-routing-module';
import { ContentComponent } from './components/content/content.component';
import { ForgotPasswordPage } from './pages/forgot-password/forgot-password.page';
import { LoginPage } from './pages/login/login.page';
import { SignupPage } from './pages/signup/signup.page';

@NgModule({
   declarations: [LoginPage, ContentComponent, SignupPage, ForgotPasswordPage],
   imports: [CommonModule, AuthRoutingModule, SharedModule]
})
export class AuthModule {}
