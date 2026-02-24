import { inject, Injectable } from '@angular/core';

import { Observable } from 'rxjs';
import { environment } from 'src/environments/environment';

import {
   FilterOrganizationCompanyMemberDto,
   InsertOrganizationCompanyMemberDto,
   UpdateOrganizationCompanyMemberDto
} from '@meracq/common/dtos';
import { IApiResponse } from '@meracq/common/interfaces';
import { HttpService } from '@meracq/services';

@Injectable({
   providedIn: 'root'
})
export class OrganizationCompanyMemberApi {
   private readonly httpService = inject(HttpService);

   private readonly _baseUrl = (organizationId: number, organizationCompanyId: number): string =>
      `${environment.api}/organizations/${organizationId}/companies/${organizationCompanyId}/members`;

   public listOrganizationCompanyMembers(
      organizationId: number,
      organizationCompanyId: number,
      params: FilterOrganizationCompanyMemberDto
   ): Observable<IApiResponse> {
      return this.httpService.get(this._baseUrl(organizationId, organizationCompanyId), { accessToken: true, params });
   }

   public insertOrganizationCompanyMember(
      organizationId: number,
      organizationCompanyId: number,
      data: InsertOrganizationCompanyMemberDto
   ): Observable<IApiResponse> {
      return this.httpService.post(this._baseUrl(organizationId, organizationCompanyId), data, { accessToken: true });
   }

   public updateOrganizationCompanyMember(
      organizationId: number,
      organizationCompanyId: number,
      organizationCompanyMemberId: number,
      data: UpdateOrganizationCompanyMemberDto
   ): Observable<IApiResponse> {
      return this.httpService.put(
         `${this._baseUrl(organizationId, organizationCompanyId)}/${organizationCompanyMemberId}`,
         data,
         {
            accessToken: true
         }
      );
   }

   public deleteOrganizationCompanyMember(
      organizationId: number,
      organizationCompanyId: number,
      organizationCompanyMemberId: number
   ): Observable<IApiResponse> {
      return this.httpService.delete(
         `${this._baseUrl(organizationId, organizationCompanyId)}/${organizationCompanyMemberId}`,
         {
            accessToken: true
         }
      );
   }
}
