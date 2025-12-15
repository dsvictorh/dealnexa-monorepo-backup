import { ChangeDetectionStrategy, Component, effect, inject, Signal } from '@angular/core';
import { Title } from '@angular/platform-browser';

import { State } from './app.state';

import '@meracq/common/extensions';

@Component({
   selector: 'meracq-root',
   templateUrl: './app.html',
   standalone: false,
   styleUrl: './app.less',
   changeDetection: ChangeDetectionStrategy.OnPush,
})
export class App {
   private readonly siteTitle: Signal<string>;

   private readonly state = inject(State);
   private readonly title = inject(Title);

   constructor() {
      this.siteTitle = this.state.siteTile.signal();
      effect(() => {
         const title = this.siteTitle();
         this.title.setTitle(`${title ? title + ' | ' : ''}DealNexa`);
      });

      setTimeout(() => {
         this.state.siteTile.value = 'Test';
      }, 5000);
   }
}
