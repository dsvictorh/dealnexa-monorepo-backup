import { inject, Injectable } from '@angular/core';

import { Observable } from 'rxjs';
import { environment } from 'src/environments/environment';

import { FilterCompanyDto, InsertUpdateCompanyDto } from '@meracq/common/dtos';
import { IApiResponse } from '@meracq/common/interfaces';
import { HttpService } from '@meracq/services';

@Injectable({
   providedIn: 'root'
})
export class CompanyApi {
   private readonly httpService = inject(HttpService);

   private readonly _orgBaseUrl = (organizationId: number): string =>
      `${environment.api}/organizations/${organizationId}/companies`;

   private readonly _baseUrl = `${environment.api}/companies`;

   public listCompanies(organizationId: number, params: FilterCompanyDto): Observable<IApiResponse> {
      return this.httpService.get(this._orgBaseUrl(organizationId), { accessToken: true, params });
   }

   public insertCompany(organizationId: number, data: InsertUpdateCompanyDto): Observable<IApiResponse> {
      return this.httpService.post(this._orgBaseUrl(organizationId), data, { accessToken: true });
   }

   public updateCompany(companyId: number, data: InsertUpdateCompanyDto): Observable<IApiResponse> {
      return this.httpService.put(`${this._baseUrl}/${companyId}`, data, {
         accessToken: true
      });
   }

   public deleteCompany(companyId: number): Observable<IApiResponse> {
      return this.httpService.delete(`${this._baseUrl}/${companyId}`, {
         accessToken: true
      });
   }
}
