import { inject, Injectable } from '@angular/core';

import { Observable } from 'rxjs';
import { environment } from 'src/environments/environment';

import { FilterUserDealsDto, InsertDealDto, UpdateDealInfoDto } from '@meracq/common/dtos';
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

   public insertDeal(organizationId: number, data: InsertDealDto): Observable<IApiResponse> {
      return this.httpService.post(this._baseUrl(organizationId), data, { accessToken: true });
   }

   public updateDealInfo(organizationId: number, dealId: number, data: UpdateDealInfoDto): Observable<IApiResponse> {
      return this.httpService.patch(`${this._baseUrl(organizationId)}/${dealId}/info`, data, {
         accessToken: true
      });
   }

   public pauseDeal(organizationId: number, dealId: number): Observable<IApiResponse> {
      return this.httpService.patch(`${this._baseUrl(organizationId)}/${dealId}/status/paused`, null, {
         accessToken: true
      });
   }

   public resumeDeal(organizationId: number, dealId: number): Observable<IApiResponse> {
      return this.httpService.patch(`${this._baseUrl(organizationId)}/${dealId}/status/active`, null, {
         accessToken: true
      });
   }

   public discontinueDeal(organizationId: number, dealId: number): Observable<IApiResponse> {
      return this.httpService.patch(`${this._baseUrl(organizationId)}/${dealId}/status/discontinued`, null, {
         accessToken: true
      });
   }

   public archiveDeal(organizationId: number, dealId: number): Observable<IApiResponse> {
      return this.httpService.patch(`${this._baseUrl(organizationId)}/${dealId}/status/archived`, null, {
         accessToken: true
      });
   }

   public moveDealToNextStage(organizationId: number, dealId: number): Observable<IApiResponse> {
      return this.httpService.patch(`${this._baseUrl(organizationId)}/${dealId}/stage/next`, null, {
         accessToken: true
      });
   }

   public moveDealToPreviousStage(organizationId: number, dealId: number): Observable<IApiResponse> {
      return this.httpService.patch(`${this._baseUrl(organizationId)}/${dealId}/stage/previous`, null, {
         accessToken: true
      });
   }
}
