import { provideHttpClient, withInterceptors } from '@angular/common/http';
import { NgModule, provideBrowserGlobalErrorListeners } from '@angular/core';
import { BrowserModule } from '@angular/platform-browser';

import { NgxStripeModule } from 'ngx-stripe';

import { SharedModule } from '@meracq/shared/shared-module';

import { App } from './app';
import { AppRoutingModule } from './app-routing-module';
import { refreshInterceptor } from './interceptors';

@NgModule({
   declarations: [App],
   imports: [BrowserModule, AppRoutingModule, SharedModule, NgxStripeModule.forRoot()],
   providers: [provideBrowserGlobalErrorListeners(), provideHttpClient(withInterceptors([refreshInterceptor]))],
   bootstrap: [App]
})
export class AppModule {}
