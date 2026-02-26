import { inject, Injectable } from '@angular/core';

import { Observable } from 'rxjs';
import { environment } from 'src/environments/environment';

import { FilterOrganizationTeamDto, InsertUpdateOrganizationTeamDto } from '@meracq/common/dtos';
import { IApiResponse } from '@meracq/common/interfaces';
import { HttpService } from '@meracq/services';

@Injectable({
   providedIn: 'root'
})
export class OrganizationTeamApi {
   private readonly httpService = inject(HttpService);

   private readonly _baseUrl = (organizationId: number): string =>
      `${environment.api}/organizations/${organizationId}/teams`;

   public listOrganizationTeams(organizationId: number, params: FilterOrganizationTeamDto): Observable<IApiResponse> {
      return this.httpService.get(this._baseUrl(organizationId), { accessToken: true, params });
   }

   public getOrganizationTeam(organizationId: number, organizationTeamId: number): Observable<IApiResponse> {
      return this.httpService.get(`${this._baseUrl(organizationId)}/${organizationTeamId}`, { accessToken: true });
   }

   public insertOrganizationTeam(
      organizationId: number,
      data: InsertUpdateOrganizationTeamDto
   ): Observable<IApiResponse> {
      return this.httpService.post(this._baseUrl(organizationId), data, { accessToken: true });
   }

   public updateOrganizationTeam(
      organizationId: number,
      organizationTeamId: number,
      data: InsertUpdateOrganizationTeamDto
   ): Observable<IApiResponse> {
      return this.httpService.put(`${this._baseUrl(organizationId)}/${organizationTeamId}`, data, {
         accessToken: true
      });
   }

   public deleteOrganizationTeam(organizationId: number, organizationTeamId: number): Observable<IApiResponse> {
      return this.httpService.delete(`${this._baseUrl(organizationId)}/${organizationTeamId}`, {
         accessToken: true
      });
   }
}
