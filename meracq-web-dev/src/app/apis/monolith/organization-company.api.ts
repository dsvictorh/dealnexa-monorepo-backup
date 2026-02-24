import { inject, Injectable } from '@angular/core';

import { Observable } from 'rxjs';
import { environment } from 'src/environments/environment';

import { FilterOrganizationCompanyDto, InsertUpdateOrganizationCompanyDto } from '@meracq/common/dtos';
import { IApiResponse } from '@meracq/common/interfaces';
import { HttpService } from '@meracq/services';

@Injectable({
   providedIn: 'root'
})
export class OrganizationCompanyApi {
   private readonly httpService = inject(HttpService);

   private readonly _baseUrl = (organizationId: number): string =>
      `${environment.api}/organizations/${organizationId}/companies`;

   public listOrganizationCompanies(
      organizationId: number,
      params: FilterOrganizationCompanyDto
   ): Observable<IApiResponse> {
      return this.httpService.get(this._baseUrl(organizationId), { accessToken: true, params });
   }

   public getOrganizationCompany(organizationId: number, organizationCompanyId: number): Observable<IApiResponse> {
      return this.httpService.get(`${this._baseUrl(organizationId)}/${organizationCompanyId}`, { accessToken: true });
   }

   public insertOrganizationCompany(
      organizationId: number,
      data: InsertUpdateOrganizationCompanyDto
   ): Observable<IApiResponse> {
      return this.httpService.post(this._baseUrl(organizationId), data, { accessToken: true });
   }

   public updateOrganizationCompany(
      organizationId: number,
      organizationCompanyId: number,
      data: InsertUpdateOrganizationCompanyDto
   ): Observable<IApiResponse> {
      return this.httpService.put(`${this._baseUrl(organizationId)}/${organizationCompanyId}`, data, {
         accessToken: true
      });
   }

   public deleteOrganizationCompany(organizationId: number, organizationCompanyId: number): Observable<IApiResponse> {
      return this.httpService.delete(`${this._baseUrl(organizationId)}/${organizationCompanyId}`, {
         accessToken: true
      });
   }
}
