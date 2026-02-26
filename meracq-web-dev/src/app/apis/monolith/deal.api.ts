import { inject, Injectable } from '@angular/core';

import { Observable } from 'rxjs';
import { environment } from 'src/environments/environment';

import { FilterUserDealsDto, InsertUpdateDealDto } from '@meracq/common/dtos';
import { IApiResponse } from '@meracq/common/interfaces';
import { HttpService } from '@meracq/services';

@Injectable({
   providedIn: 'root'
})
export class DealApi {
   private readonly httpService = inject(HttpService);

   private readonly _baseUrl = (organizationId: number): string =>
      `${environment.api}/organizations/${organizationId}/deals`;

   public listUserDeals(organizationId: number, params: FilterUserDealsDto): Observable<IApiResponse> {
      return this.httpService.get(`${this._baseUrl(organizationId)}`, { accessToken: true, params });
   }

   public getWorkspaceSpace(organizationId: number, dealId: number): Observable<IApiResponse> {
      return this.httpService.get(`${this._baseUrl(organizationId)}/${dealId}/workspace`, { accessToken: true });
   }

   public insertDeal(organizationId: number, data: InsertUpdateDealDto): Observable<IApiResponse> {
      return this.httpService.post(this._baseUrl(organizationId), data, { accessToken: true });
   }

   public updateDeal(organizationId: number, dealId: number, data: InsertUpdateDealDto): Observable<IApiResponse> {
      return this.httpService.patch(`${this._baseUrl(organizationId)}/${dealId}/info`, data, {
         accessToken: true
      });
   }
}
