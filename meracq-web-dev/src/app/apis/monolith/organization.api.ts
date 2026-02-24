import { inject, Injectable } from '@angular/core';

import { Observable } from 'rxjs';
import { environment } from 'src/environments/environment';

import { InsertUpdateOrganizationDto } from '@meracq/common/dtos';
import { IApiResponse } from '@meracq/common/interfaces';
import { HttpService } from '@meracq/services';

@Injectable({
   providedIn: 'root'
})
export class OrganizationApi {
   private readonly httpService = inject(HttpService);

   private readonly _baseUrl = `${environment.api}/organizations`;

   public listUserOrganizations(): Observable<IApiResponse> {
      return this.httpService.get(this._baseUrl, { accessToken: true });
   }

   public insertOrganization(data: InsertUpdateOrganizationDto): Observable<IApiResponse> {
      return this.httpService.post(this._baseUrl, data, { accessToken: true });
   }

   public updateOrganization(organizationId: number, data: InsertUpdateOrganizationDto): Observable<IApiResponse> {
      return this.httpService.put(`${this._baseUrl}/${organizationId}`, data, { accessToken: true });
   }
}
