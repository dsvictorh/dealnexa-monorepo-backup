import { inject, Injectable } from '@angular/core';

import { Observable } from 'rxjs';
import { environment } from 'src/environments/environment';

import { InsertOrganizationDto, UpdateOrganizationDto } from '@meracq/common/dtos';
import { IApiResponse } from '@meracq/common/interfaces';
import { HttpService } from '@meracq/services';

@Injectable({
   providedIn: 'root'
})
export class OrganizationApi {
   private readonly httpService = inject(HttpService);

   private readonly _baseUrl = `${environment.api}/organizations`;

   public listUserOrganizations(silentError: boolean = false): Observable<IApiResponse> {
      return this.httpService.get(this._baseUrl, { accessToken: true, silentError });
   }

   public insertOrganization(data: InsertOrganizationDto): Observable<IApiResponse> {
      return this.httpService.post(this._baseUrl, data, { accessToken: true });
   }

   public updateOrganization(organizationId: number, data: UpdateOrganizationDto): Observable<IApiResponse> {
      return this.httpService.put(`${this._baseUrl}/${organizationId}`, data, { accessToken: true });
   }
}
