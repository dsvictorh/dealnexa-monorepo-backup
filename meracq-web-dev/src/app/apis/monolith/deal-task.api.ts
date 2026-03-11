import { inject, Injectable } from '@angular/core';

import { Observable } from 'rxjs';
import { environment } from 'src/environments/environment';

import { InsertUpdateDealTaskDto } from '@meracq/common/dtos';
import { IApiResponse } from '@meracq/common/interfaces';
import { HttpService } from '@meracq/services';

@Injectable({
   providedIn: 'root'
})
export class DealTaskApi {
   private readonly httpService = inject(HttpService);

   private readonly _baseUrl = (dealId: number): string => `${environment.api}/deals/${dealId}/tasks`;

   public listDealTasks(dealId: number): Observable<IApiResponse> {
      return this.httpService.get(this._baseUrl(dealId), { accessToken: true });
   }

   public insertDealTask(dealId: number, data: InsertUpdateDealTaskDto): Observable<IApiResponse> {
      return this.httpService.post(this._baseUrl(dealId), data, { accessToken: true });
   }

   public updateDealTask(dealId: number, dealTaskId: number, data: InsertUpdateDealTaskDto): Observable<IApiResponse> {
      return this.httpService.put(`${this._baseUrl(dealId)}/${dealTaskId}`, data, { accessToken: true });
   }

   public deleteDealTask(dealId: number, dealTaskId: number): Observable<IApiResponse> {
      return this.httpService.delete(`${this._baseUrl(dealId)}/${dealTaskId}`, { accessToken: true });
   }
}
