import { inject, Injectable } from '@angular/core';

import { jwtDecode } from 'jwt-decode';
import { Subject } from 'rxjs';

import { LocalStorage } from '@meracq/common/constants';
import { TokenDataDto } from '@meracq/common/dtos';
import { IIdToken } from '@meracq/common/interfaces';
import { Session } from '@meracq/models';
import { State } from '@meracq/state';

@Injectable({
   providedIn: 'root'
})
export class SessionService {
   public readonly sessionRefreshed: Subject<TokenDataDto>;

   private readonly state = inject(State);
   public constructor() {
      this.sessionRefreshed = new Subject();
      this.sessionRefreshed.subscribe((session) => {
         const {
            sub: id,
            name: fullName,
            email,
            email_verified: emailVerified,
            exp: expiration
         } = jwtDecode<IIdToken>(session.idToken);

         const user = {
            id,
            fullName,
            email,
            emailVerified,
            expiration,
            accessToken: session.accessToken
         };

         localStorage.setItem(LocalStorage.REFRESH_TOKEN, session.refreshToken);
         localStorage.setItem(LocalStorage.USER, JSON.stringify(user));
         this.state.userSession.value = new Session(user);
      });
   }
}
