import { inject, Injectable } from '@angular/core';

import { Observable } from 'rxjs';
import { environment } from 'src/environments/environment';

import {
   FilterPaginatedDto,
   InsertOrganizationTeamMemberDto,
   UpdateOrganizationTeamMemberDto
} from '@meracq/common/dtos';
import { IApiResponse } from '@meracq/common/interfaces';
import { HttpService } from '@meracq/services';

@Injectable({
   providedIn: 'root'
})
export class OrganizationTeamMemberApi {
   private readonly httpService = inject(HttpService);

   private readonly _baseUrl = (organizationId: number, organizationTeamId: number): string =>
      `${environment.api}/organizations/${organizationId}/teams/${organizationTeamId}/members`;

   public listOrganizationTeamMembers(
      organizationId: number,
      organizationTeamId: number,
      params: FilterPaginatedDto
   ): Observable<IApiResponse> {
      return this.httpService.get(this._baseUrl(organizationId, organizationTeamId), { accessToken: true, params });
   }

   public insertOrganizationTeamMember(
      organizationId: number,
      organizationTeamId: number,
      data: InsertOrganizationTeamMemberDto
   ): Observable<IApiResponse> {
      return this.httpService.post(this._baseUrl(organizationId, organizationTeamId), data, { accessToken: true });
   }

   public updateOrganizationTeamMember(
      organizationId: number,
      organizationTeamId: number,
      organizationTeamMemberId: number,
      data: UpdateOrganizationTeamMemberDto
   ): Observable<IApiResponse> {
      return this.httpService.put(
         `${this._baseUrl(organizationId, organizationTeamId)}/${organizationTeamMemberId}`,
         data,
         { accessToken: true }
      );
   }

   public deleteOrganizationTeamMember(
      organizationId: number,
      organizationTeamId: number,
      organizationTeamMemberId: number
   ): Observable<IApiResponse> {
      return this.httpService.delete(
         `${this._baseUrl(organizationId, organizationTeamId)}/${organizationTeamMemberId}`,
         { accessToken: true }
      );
   }
}
