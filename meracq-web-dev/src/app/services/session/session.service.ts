import { inject, Injectable } from '@angular/core';

import { jwtDecode } from 'jwt-decode';
import { Subject } from 'rxjs';

import { LocalStorage } from '@meracq/common/constants';
import { TokenDataDto } from '@meracq/common/dtos';
import { IdToken } from '@meracq/common/interfaces';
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
            sub: userId,
            name: fullName,
            email,
            email_verified: emailVerified,
            picture,
            organizations: membership,
            exp: expiration
         } = jwtDecode<IdToken>(session.idToken);

         const organizations = Object.fromEntries(
            Object.keys(membership).map((key) => {
               const { organization_id: organizationId, owner_id: ownerId, roles, permissions } = membership[key];

               return [
                  key,
                  {
                     organizationId,
                     ownerId,
                     roles,
                     permissions
                  }
               ];
            })
         );

         const user = {
            userId,
            fullName,
            email,
            emailVerified,
            picture,
            organizations,
            expiration,
            accessToken: session.accessToken
         };

         localStorage.setItem(LocalStorage.REFRESH_TOKEN, session.refreshToken);
         localStorage.setItem(LocalStorage.USER, JSON.stringify(user));
         this.state.session.value = new Session(user);
      });
   }
}
