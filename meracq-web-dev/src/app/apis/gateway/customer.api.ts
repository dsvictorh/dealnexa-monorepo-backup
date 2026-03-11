import { inject, Injectable } from '@angular/core';

import { Observable } from 'rxjs';
import { environment } from 'src/environments/environment';

import { CreateCustomerDto, UpdateCustomerDto } from '@meracq/common/dtos';
import { IApiResponse } from '@meracq/common/interfaces';
import { HttpService } from '@meracq/services';

@Injectable({ providedIn: 'root' })
export class CustomerApi {
   private readonly httpService = inject(HttpService);
   private readonly _baseUrl = (organizationId: number): string =>
      `${environment.apiGatewayPayments ?? environment.apiGateway}/organizations/${organizationId}/customer`;

   public createCustomer(organizationId: number, data: CreateCustomerDto): Observable<IApiResponse> {
      return this.httpService.post(`${this._baseUrl(organizationId)}`, data, { accessToken: true });
   }

   public getCustomer(organizationId: number): Observable<IApiResponse> {
      return this.httpService.get(`${this._baseUrl(organizationId)}`, { accessToken: true });
   }

   public updateCustomer(organizationId: number, data: UpdateCustomerDto): Observable<IApiResponse> {
      return this.httpService.patch(`${this._baseUrl(organizationId)}`, data, { accessToken: true });
   }
}
