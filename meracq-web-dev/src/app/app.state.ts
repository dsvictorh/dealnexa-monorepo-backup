import { effect, inject, Injectable } from '@angular/core';
import { Router } from '@angular/router';

import { Subject } from 'rxjs';

import { QueuedStore, Store } from '@meracq/common/utils/store.util';
import { Organization, Session } from '@meracq/models';

import { LocalStorage } from './common/constants';
import { IMessage } from './common/interfaces';

@Injectable({
   providedIn: 'root'
})
export class State {
   //State
   public readonly siteMessage: QueuedStore<IMessage>;
   public readonly siteTitle: Store<string>;
   public readonly userSession: Store<Session>;
   public readonly userOrganizations: Store<Organization[]>;
   public readonly activeOrganization: Store<Organization>;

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
