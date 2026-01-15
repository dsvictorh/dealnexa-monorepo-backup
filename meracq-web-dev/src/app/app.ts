import { ChangeDetectionStrategy, Component, effect, inject, Renderer2 } from '@angular/core';
import { Title } from '@angular/platform-browser';

import { State } from './app.state';
import { LocalStorage } from './common/constants';
import { Session } from './models';

import './common/extensions';

@Component({
   selector: 'meracq-root',
   templateUrl: './app.html',
   standalone: false,
   styleUrl: './app.less',
   changeDetection: ChangeDetectionStrategy.OnPush
})
export class App {
   private readonly renderer = inject(Renderer2);

   private readonly _keepFocusElements: Record<string, (element?: HTMLElement) => boolean> = {
      INPUT: (element) => !['checkbox'].includes((element as HTMLInputElement).type),
      TEXTAREA: () => true,
      SELECT: () => true
   };

   public constructor() {
      const state = inject(State);
      const titleService = inject(Title);

      const user = localStorage.getItem(LocalStorage.USER);
      if (user != null) {
         state.session.value = new Session(JSON.parse(user));
      }

      const siteTitle = state.siteTitle.signal();
      effect(() => {
         const title = siteTitle();
         titleService.setTitle(`${title ? title + ' | ' : ''}DealNexa`);
      });

      this.renderer.listen('document', 'click', this.blurOnClick.bind(this), {
         capture: true
      });
   }

   private blurOnClick(): void {
      const active = document.activeElement as HTMLElement | null;

      if (!this._keepFocusElements[active?.tagName ?? '']?.(active)) {
         active.blur();
      }
   }
}
