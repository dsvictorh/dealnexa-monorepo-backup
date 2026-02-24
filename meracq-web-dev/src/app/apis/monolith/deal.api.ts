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

   private readonly _baseOrgUrl = (organizationId: number): string =>
      `${environment.api}/organizations/${organizationId}`;

   private readonly _baseUrl = (dealId: number): string => `${environment.api}/deals/${dealId}`;

   public listUserDeals(organizationId: number, params: FilterUserDealsDto): Observable<IApiResponse> {
      return this.httpService.get(`${this._baseOrgUrl(organizationId)}/deals`, { accessToken: true, params });
   }

   public getWorkspaceSpace(dealId: number): Observable<IApiResponse> {
      return this.httpService.get(`${this._baseUrl(dealId)}/workspace`, { accessToken: true });
   }

   public insertDeal(
      organizationId: number,
      organizationCompanyId: number,
      data: InsertUpdateDealDto
   ): Observable<IApiResponse> {
      return this.httpService.post(
         `${this._baseOrgUrl(organizationId)}/companies/${organizationCompanyId}/deals`,
         data,
         { accessToken: true }
      );
   }

   public updateDeal(dealId: number, data: InsertUpdateDealDto): Observable<IApiResponse> {
      return this.httpService.patch(`${this._baseUrl(dealId)}/info`, data, {
         accessToken: true
      });
   }
}
