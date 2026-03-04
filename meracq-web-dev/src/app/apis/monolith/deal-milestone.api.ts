import { inject, Injectable } from '@angular/core';

import { Observable } from 'rxjs';
import { environment } from 'src/environments/environment';

import { InsertUpdateDealMilestoneDto } from '@meracq/common/dtos';
import { IApiResponse } from '@meracq/common/interfaces';
import { HttpService } from '@meracq/services';

@Injectable({
   providedIn: 'root'
})
export class DealMilestoneApi {
   private readonly httpService = inject(HttpService);

   private readonly _baseUrl = (dealId: number): string => `${environment.api}/deals/${dealId}/milestones`;

   public listDealMilestones(dealId: number): Observable<IApiResponse> {
      return this.httpService.get(this._baseUrl(dealId), { accessToken: true });
   }

   public insertDealMilestone(dealId: number, data: InsertUpdateDealMilestoneDto): Observable<IApiResponse> {
      return this.httpService.post(this._baseUrl(dealId), data, { accessToken: true });
   }

   public updateDealMilestone(
      dealId: number,
      dealMilestoneId: number,
      data: InsertUpdateDealMilestoneDto
   ): Observable<IApiResponse> {
      return this.httpService.put(`${this._baseUrl(dealId)}/${dealMilestoneId}`, data, { accessToken: true });
   }

   public deleteDealMilestone(dealId: number, dealMilestoneId: number): Observable<IApiResponse> {
      return this.httpService.delete(`${this._baseUrl(dealId)}/${dealMilestoneId}`, { accessToken: true });
   }
}
