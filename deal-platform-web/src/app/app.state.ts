import { Injectable } from '@angular/core';

import { Store } from '@dealplatform/common/utils/store.util';

@Injectable({
   providedIn: 'root',
})
export class State {
   //Site Title
   readonly siteTile: Store<string>;

   constructor() {
      this.siteTile = new Store();
   }
}
