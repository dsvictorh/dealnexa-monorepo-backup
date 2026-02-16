import { effect, inject, Injectable } from '@angular/core';
import { Router } from '@angular/router';

import { jwtDecode } from 'jwt-decode';
import { Subject } from 'rxjs';

import { QueuedStore, Store } from '@meracq/common/utils/store.util';
import { Session, UserOrganization } from '@meracq/models';

import { LocalStorage } from './common/constants';
import { TokenDataDto } from './common/dtos';
import { IIdToken, IMessage } from './common/interfaces';

@Injectable({
   providedIn: 'root'
})
export class State {
   //State
   public readonly siteMessage: QueuedStore<IMessage>;
   public readonly siteTitle: Store<string>;
   public readonly userSession: Store<Session>;
   public readonly userOrganizations: Store<UserOrganization[]>;
   public readonly activeOrganization: Store<UserOrganization>;

   //Events
   public readonly globalClickAttribute: Subject<string>;
   public readonly createOrganization: Subject<void>;

   private readonly router = inject(Router);
   public constructor() {
      this.siteTitle = new Store('');
      this.siteMessage = new QueuedStore();
      this.userSession = new Store();
      this.userOrganizations = new Store([]);
      this.activeOrganization = new Store();
      this.globalClickAttribute = new Subject();
      this.createOrganization = new Subject();

      this.registerStateEffects();
   }

   public refreshSession(session: TokenDataDto): void {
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
      this.userSession.value = new Session(user);
   }

   public changeActiveOrganization(organization?: UserOrganization): void {
      if (organization != null) {
         localStorage.setItem(LocalStorage.ORGANIZATION, JSON.stringify(organization));
      } else {
         localStorage.removeItem(LocalStorage.ORGANIZATION);
      }

      this.activeOrganization.value = organization;
   }

   public logout(): void {
      localStorage.clear();
      this.activeOrganization.value = null;
      this.userOrganizations.value = [];
      this.userSession.value = null;
      this.router.navigate(['login']);
   }

   private registerStateEffects(): void {
      const activeOrganization = this.activeOrganization.signal();
      effect(() => {
         if (activeOrganization() == null) {
            localStorage.removeItem(LocalStorage.ORGANIZATION);
            return;
         }

         localStorage.setItem(LocalStorage.ORGANIZATION, JSON.stringify(activeOrganization()));
      });
   }
}
