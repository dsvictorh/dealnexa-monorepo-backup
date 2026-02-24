import { inject, Injectable } from '@angular/core';

import { Observable } from 'rxjs';
import { environment } from 'src/environments/environment';

import { InsertOrganizationCompanyTeamDto } from '@meracq/common/dtos';
import { IApiResponse } from '@meracq/common/interfaces';
import { HttpService } from '@meracq/services';

@Injectable({
   providedIn: 'root'
})
export class OrganizationCompanyTeamApi {
   private readonly httpService = inject(HttpService);

   private readonly _baseUrl = (organizationId: number, organizationCompanyId: number): string =>
      `${environment.api}/organizations/${organizationId}/companies/${organizationCompanyId}/teams`;

   public listOrganizationCompanyTeams(
      organizationId: number,
      organizationCompanyId: number
   ): Observable<IApiResponse> {
      return this.httpService.get(this._baseUrl(organizationId, organizationCompanyId), { accessToken: true });
   }

   public insertOrganizationCompanyTeam(
      organizationId: number,
      organizationCompanyId: number,
      data: InsertOrganizationCompanyTeamDto
   ): Observable<IApiResponse> {
      return this.httpService.post(this._baseUrl(organizationId, organizationCompanyId), data, { accessToken: true });
   }

   public deleteOrganizationCompanyTeam(
      organizationId: number,
      organizationCompanyId: number,
      organizationTeamId: number
   ): Observable<IApiResponse> {
      return this.httpService.delete(`${this._baseUrl(organizationId, organizationCompanyId)}/${organizationTeamId}`, {
         accessToken: true
      });
   }
}
