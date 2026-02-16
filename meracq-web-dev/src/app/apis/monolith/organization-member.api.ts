import { inject, Injectable } from '@angular/core';

import { Observable } from 'rxjs';
import { environment } from 'src/environments/environment';

import {
   FilterOrganizationMemberDto,
   InsertOrganizationMemberDto,
   UpdateOrganizationMemberDto
} from '@meracq/common/dtos';
import { IApiResponse } from '@meracq/common/interfaces';
import { HttpService } from '@meracq/services';

@Injectable({
   providedIn: 'root'
})
export class OrganizationMemberApi {
   private readonly httpService = inject(HttpService);

   private readonly _baseUrl = (organizationId: number): string =>
      `${environment.api}/organizations/${organizationId}/organization-members`;

   public listOrganizationMembers(
      organizationId: number,
      params: FilterOrganizationMemberDto
   ): Observable<IApiResponse> {
      return this.httpService.get(this._baseUrl(organizationId), { accessToken: true, params });
   }

   public insertOrganizationMember(
      organizationId: number,
      data: InsertOrganizationMemberDto
   ): Observable<IApiResponse> {
      return this.httpService.post(this._baseUrl(organizationId), data, { accessToken: true });
   }

   public updateOrganizationMember(
      organizationId: number,
      organizationMemberId: number,
      data: UpdateOrganizationMemberDto
   ): Observable<IApiResponse> {
      return this.httpService.put(`${this._baseUrl(organizationId)}/${organizationMemberId}`, data, {
         accessToken: true
      });
   }

   public deleteOrganizationMember(organizationId: number, organizationMemberId: number): Observable<IApiResponse> {
      return this.httpService.delete(`${this._baseUrl(organizationId)}/${organizationMemberId}`, {
         accessToken: true
      });
   }
}
