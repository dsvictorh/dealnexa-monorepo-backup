import { HttpEvent, HttpHandlerFn, HttpInterceptorFn, HttpRequest } from '@angular/common/http';
import { inject } from '@angular/core';

import { EMPTY, finalize, Observable, Subject, switchMap } from 'rxjs';

import { SessionApi } from '@meracq/apis';
import { RequestHeaders } from '@meracq/common/constants';
import { Interceptor } from '@meracq/common/constants/interceptor.constants';
import { TokenDataDto } from '@meracq/common/dtos';
import { SessionService } from '@meracq/services';
import { State } from '@meracq/state';

let tokensRefreshOperation: Subject<TokenDataDto | null> | null = null;

export const refreshInterceptor: HttpInterceptorFn = (req, next) => {
   const state = inject(State);
   const sessionApi = inject(SessionApi);
   const sessionService = inject(SessionService);

   try {
      const url = new URL(req.url, window.location.origin);
      const origin = `${url.protocol}//${url.host}`;

      if (Interceptor.REFRESH_ORIGINS.has(origin) && req.headers.has(RequestHeaders.AUTHORIZATION)) {
         if (tokensRefreshOperation != null) {
            return waitForRefresh(req, next);
         }

         const now = Date.now();
         const expiration = state.session.value?.expiration ?? now;
         if (expiration <= now + Interceptor.SAFETY_WINDOW_MS) {
            tokensRefreshOperation = new Subject();
            return refreshSession(req, next, state, sessionApi, sessionService);
         }
      }
   } catch {
      origin = window.location.origin;
   }

   return next(req);
};

const refreshSession = (
   req: HttpRequest<unknown>,
   next: HttpHandlerFn,
   state: State,
   sessionApi: SessionApi,
   sessionService: SessionService
): Observable<HttpEvent<unknown>> => {
   return sessionApi.refreshSession().pipe(
      switchMap((response) => {
         if (!response.success) {
            tokensRefreshOperation.next(null);
            state.closeSession();

            if (response.data != Interceptor.EXPIRED_OR_INVALID_REFRESH_TOKEN) {
               throw new Error('Session failed to refresh');
            }

            //TODO CHANGE CONSOLE LOG WITH GLOBAL MESSAGE
            console.log('Session has been terminated. Please log in again');
            return EMPTY;
         }

         const tokens = response.data as TokenDataDto;
         sessionService.sessionRefreshed.next(tokens);
         tokensRefreshOperation.next(tokens);
         return reauthorizeRequest(req, next, tokens.accessToken);
      }),
      finalize(() => {
         tokensRefreshOperation.complete();
         tokensRefreshOperation = null;
      })
   );
};

const waitForRefresh = (req: HttpRequest<unknown>, next: HttpHandlerFn): Observable<HttpEvent<unknown>> => {
   return tokensRefreshOperation.pipe(
      switchMap((tokens) => {
         if (tokens == null) {
            console.warn(`${req.url} cancelled. Refresh operation failed.`);
            return EMPTY;
         }

         return reauthorizeRequest(req, next, tokens.accessToken);
      })
   );
};

const reauthorizeRequest = (
   req: HttpRequest<unknown>,
   next: HttpHandlerFn,
   accessToken: string
): Observable<HttpEvent<unknown>> => {
   const updatedRequest = req.clone({
      headers: req.headers.set(RequestHeaders.AUTHORIZATION, `Bearer ${accessToken}`)
   });

   return next(updatedRequest);
};
