import { ChangeDetectionStrategy, Component, effect, inject, Renderer2, Signal } from '@angular/core';
import { Title } from '@angular/platform-browser';
import { ActivatedRoute, Data, NavigationEnd, Router } from '@angular/router';

import { filter } from 'rxjs';

import { State } from './app.state';
import { LocalStorage } from './common/constants';
import { IMessage } from './common/interfaces';
import { Organization, Session } from './models';

import './common/extensions';

@Component({
   selector: 'meracq-root',
   templateUrl: './app.html',
   standalone: false,
   styleUrl: './app.less',
   changeDetection: ChangeDetectionStrategy.OnPush
})
export class App {
   public readonly message: Signal<IMessage>;

   private readonly _keepFocusElements: Record<string, (element?: HTMLElement) => boolean> = {
      INPUT: (element) => !['checkbox'].includes((element as HTMLInputElement).type),
      TEXTAREA: () => true,
      SELECT: () => true
   };

   private readonly route = inject(ActivatedRoute);
   private readonly renderer = inject(Renderer2);
   private readonly state = inject(State);
   public constructor() {
      const router = inject(Router);
      const titleService = inject(Title);

      const user = localStorage.getItem(LocalStorage.USER);
      if (user != null) {
         this.state.userSession.value = new Session(JSON.parse(user));
      }

      const organization = localStorage.getItem(LocalStorage.ORGANIZATION);
      if (organization != null) {
         this.state.activeOrganization.value = new Organization(JSON.parse(organization));
      }

      const siteTitle = this.state.siteTitle.signal();
      effect(() => {
         const title = siteTitle();
         titleService.setTitle(`${title ? title + ' | ' : ''}DealNexa`);
      });

      this.renderer.listen('document', 'click', this.handleGlobalClick.bind(this), {
         capture: true
      });

      this.renderer.listen('document', 'keydown', this.handleGlobalKeydown.bind(this), {
         capture: true
      });

      router.events.pipe(filter((e): e is NavigationEnd => e instanceof NavigationEnd)).subscribe(() => {
         const routeData = this.getRouteData();
         this.state.siteTitle.value = routeData.title;
      });

      this.message = this.state.siteMessage.signal();
   }

   private handleGlobalClick(e: MouseEvent): void {
      const active = document.activeElement as HTMLElement | null;
      if (!this._keepFocusElements[active?.tagName ?? '']?.(active)) {
         active.blur();
      }

      this.state.globalClickAttribute.next(
         (e.target as HTMLElement).closest('[data-global-click]')?.getAttribute('data-global-click')
      );
   }

   private handleGlobalKeydown(e: KeyboardEvent): void {
      if (e.key == 'Enter' || e.key == ' ') {
         this.state.globalClickAttribute.next(
            (e.target as HTMLElement).closest('[data-global-click]')?.getAttribute('data-global-click')
         );
      }
   }

   private getRouteData(): Data {
      const data: Data = {};

      let route = this.route.snapshot;
      while (route?.firstChild) {
         route = route.firstChild;
         Object.assign(data, route.data);
      }

      return data;
   }
}
