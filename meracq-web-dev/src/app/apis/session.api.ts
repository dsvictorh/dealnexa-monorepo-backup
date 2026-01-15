import { inject, Injectable } from '@angular/core';

import { Observable } from 'rxjs';
import { environment } from 'src/environments/environment';

import { MfaInfoDto, UserCredentialsDto } from '@meracq/common/dtos';
import { IApiResponse } from '@meracq/common/interfaces';
import { HttpService } from '@meracq/services';

@Injectable({
   providedIn: 'root'
})
export class SessionApi {
   private readonly httpService = inject(HttpService);

   private readonly _baseUrl = `${environment.apiGatewaySession ?? environment.apiGateway}/sessions`;

   public logIn(data: UserCredentialsDto): Observable<IApiResponse> {
      return this.httpService.post(this._baseUrl, data);
   }

   public refreshSession(): Observable<IApiResponse> {
      return this.httpService.put(this._baseUrl, null, { refreshToken: true });
   }

   public startMfa(mfaToken: string): Observable<IApiResponse> {
      return this.httpService.post(`${this._baseUrl}/mfa/${mfaToken}`, null);
   }

   public completeMfa(mfaToken: string, data: MfaInfoDto): Observable<IApiResponse> {
      return this.httpService.put(`${this._baseUrl}/mfa/${mfaToken}`, data);
   }
}
