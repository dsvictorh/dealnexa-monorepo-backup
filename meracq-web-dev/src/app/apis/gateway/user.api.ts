import { inject, Injectable } from '@angular/core';

import { Observable } from 'rxjs';
import { environment } from 'src/environments/environment';

import { UserIdentifierDto, UserPasswordDto, UserRegistrationDto, UserUpdateDto } from '@meracq/common/dtos';
import { IApiResponse } from '@meracq/common/interfaces';
import { HttpService } from '@meracq/services';

@Injectable({
   providedIn: 'root'
})
export class UserApi {
   private readonly httpService = inject(HttpService);

   private readonly _baseUrl = `${environment.apiGatewayAuth ?? environment.apiGateway}/users`;

   public registerUser(data: UserRegistrationDto): Observable<IApiResponse> {
      return this.httpService.post(this._baseUrl, data);
   }

   public updateUser(data: UserUpdateDto): Observable<IApiResponse> {
      return this.httpService.patch(this._baseUrl, data, { accessToken: true });
   }

   public updateUserPassword(data: UserPasswordDto): Observable<IApiResponse> {
      return this.httpService.patch(`${this._baseUrl}/password`, data, { accessToken: true });
   }

   public verifyUser(): Observable<IApiResponse> {
      return this.httpService.post(`${this._baseUrl}/verification`, null, { accessToken: true });
   }

   public resetPassword(data: UserIdentifierDto): Observable<IApiResponse> {
      return this.httpService.post(`${this._baseUrl}/reset`, data);
   }
}
