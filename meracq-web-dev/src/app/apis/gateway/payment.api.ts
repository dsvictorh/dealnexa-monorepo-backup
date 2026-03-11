import { inject, Injectable } from '@angular/core';

import { Observable } from 'rxjs';
import { environment } from 'src/environments/environment';

import { CreatePaymentMethodDto, EditPaymentMethodDto, ReplacePaymentMethodDto } from '@meracq/common/dtos';
import { IApiResponse } from '@meracq/common/interfaces';
import { HttpService } from '@meracq/services';

@Injectable({ providedIn: 'root' })
export class PaymentApi {
   private readonly httpService = inject(HttpService);
   private readonly _baseUrl = (organizationId: number): string =>
      `${environment.apiGatewayPayments ?? environment.apiGateway}/organizations/${organizationId}/payment-methods`;

   public createPaymentMethod(organizationId: number, data: CreatePaymentMethodDto): Observable<IApiResponse> {
      return this.httpService.post(`${this._baseUrl(organizationId)}`, data, { accessToken: true });
   }

   public listPaymentMethods(organizationId: number): Observable<IApiResponse> {
      return this.httpService.get(`${this._baseUrl(organizationId)}`, { accessToken: true });
   }

   public deletePaymentMethod(organizationId: number, paymentMethodId: string): Observable<IApiResponse> {
      return this.httpService.delete(`${this._baseUrl(organizationId)}/${paymentMethodId}`, { accessToken: true });
   }

   public setDefaultPaymentMethod(organizationId: number, paymentMethodId: string): Observable<IApiResponse> {
      return this.httpService.put(
         `${this._baseUrl(organizationId)}/${paymentMethodId}/default`,
         {},
         { accessToken: true }
      );
   }

   public replacePaymentMethod(
      organizationId: number,
      paymentMethodId: string,
      data: ReplacePaymentMethodDto
   ): Observable<IApiResponse> {
      return this.httpService.put(`${this._baseUrl(organizationId)}/${paymentMethodId}`, data, {
         accessToken: true
      });
   }

   public editPaymentMethod(
      organizationId: number,
      paymentMethodId: string,
      data: EditPaymentMethodDto
   ): Observable<IApiResponse> {
      return this.httpService.patch(`${this._baseUrl(organizationId)}/${paymentMethodId}`, data, { accessToken: true });
   }
}
