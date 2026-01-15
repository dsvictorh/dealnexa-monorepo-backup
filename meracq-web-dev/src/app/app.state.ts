import { inject, Injectable } from '@angular/core';
import { Router } from '@angular/router';

import { Store } from '@meracq/common/utils/store.util';
import { Session } from '@meracq/models';

@Injectable({
   providedIn: 'root'
})
export class State {
   //Site Title
   public readonly siteTitle: Store<string>;

   //Session
   public readonly session: Store<Session>;

   private readonly router = inject(Router);

   public constructor() {
      this.siteTitle = new Store();
      this.session = new Store();
   }

   public closeSession(): void {
      localStorage.clear();
      this.session.value = null;
      this.router.navigate(['login']);
   }
}
