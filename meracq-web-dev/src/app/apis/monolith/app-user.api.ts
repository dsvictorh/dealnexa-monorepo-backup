import { inject, Injectable } from '@angular/core';

import { Observable } from 'rxjs';
import { environment } from 'src/environments/environment';

import { FilterAppUserDto } from '@meracq/common/dtos';
import { IApiResponse } from '@meracq/common/interfaces';
import { HttpService } from '@meracq/services';

@Injectable({
   providedIn: 'root'
})
export class AppUserApi {
   private readonly httpService = inject(HttpService);

   private readonly _baseUrl = `${environment.api}/app-users`;

   public listAppUsers(params: FilterAppUserDto): Observable<IApiResponse> {
      return this.httpService.get(this._baseUrl, { accessToken: true, params });
   }
}
