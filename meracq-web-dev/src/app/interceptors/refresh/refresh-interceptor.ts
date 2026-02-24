import { HttpEvent, HttpHandlerFn, HttpInterceptorFn, HttpRequest } from '@angular/common/http';
import { inject } from '@angular/core';

import { catchError, EMPTY, finalize, Observable, Subject, switchMap, throwError, timeout } from 'rxjs';
import { environment } from 'src/environments/environment';

import { SessionApi } from '@meracq/apis';
import { RequestHeaders } from '@meracq/common/constants';
import { Interceptor } from '@meracq/common/constants/interceptor.constants';
import { TokenDataDto } from '@meracq/common/dtos';
import { MessageTypes } from '@meracq/common/enums';
import { State } from '@meracq/state';

let tokensRefreshOperation: Subject<TokenDataDto | null> | null = null;

export const refreshInterceptor: HttpInterceptorFn = (req, next) => {
   const state = inject(State);
   const sessionApi = inject(SessionApi);

   try {
      const url = new URL(req.url, window.location.origin);
      const origin = `${url.protocol}//${url.host}`;

      if (Interceptor.API_ORIGINS.has(origin)) {
         if (req.headers.has(RequestHeaders.AUTHORIZATION)) {
            if (tokensRefreshOperation != null) {
               return waitForRefresh(req, next, state);
            }

            const now = Date.now();
            const expiration = state.userSession.value?.expiration ?? now;
            if (expiration <= (now + Interceptor.SAFETY_WINDOW_MS) / 1000) {
               tokensRefreshOperation = new Subject();
               return refreshSession(req, next, state, sessionApi);
            }
         }

         return timeRequest(next(req), state, false);
      }
   } catch (error) {
      console.error('HTTP Interceptor failed. Gather details on the next error log...');
      return throwError(() => error);
   }

   return next(req);
};

const refreshSession = (
   req: HttpRequest<unknown>,
   next: HttpHandlerFn,
   state: State,
   sessionApi: SessionApi
): Observable<HttpEvent<unknown>> => {
   return timeRequest(
      sessionApi.refreshSession().pipe(
         catchError(() => {
            state.siteMessage.value = {
               text: 'Your session failed to refresh unexpectedly. Please log in again or contact support',
               type: MessageTypes.Warning
            };
            tokensRefreshOperation.next(null);
            state.logout();
            return EMPTY;
         }),
         switchMap((response) => {
            if (!response.success) {
               tokensRefreshOperation.next(null);
               state.logout();
               return EMPTY;
            }

            const tokens = response.data as TokenDataDto;
            state.refreshSession(tokens);
            tokensRefreshOperation.next(tokens);
            return reauthorizeRequest(req, next, tokens.accessToken, state);
         }),
         finalize(() => {
            tokensRefreshOperation = null;
         })
      ),
      state,
      true
   );
};

const waitForRefresh = (
   req: HttpRequest<unknown>,
   next: HttpHandlerFn,
   state: State
): Observable<HttpEvent<unknown>> => {
   return tokensRefreshOperation.pipe(
      switchMap((tokens) => {
         if (tokens == null) {
            console.warn(`${req.url} cancelled. Refresh operation failed.`);
            return EMPTY;
         }

         return reauthorizeRequest(req, next, tokens.accessToken, state);
      })
   );
};

const reauthorizeRequest = (
   req: HttpRequest<unknown>,
   next: HttpHandlerFn,
   accessToken: string,
   state: State
): Observable<HttpEvent<unknown>> => {
   const updatedRequest = req.clone({
      headers: req.headers.set(RequestHeaders.AUTHORIZATION, `Bearer ${accessToken}`)
   });

   return timeRequest(next(updatedRequest), state, false);
};

const timeRequest = (
   reqObservable: Observable<HttpEvent<unknown>>,
   state: State,
   fromInterceptor: boolean
): Observable<HttpEvent<unknown>> => {
   const tooLong = setTakingLongTimeout(state, fromInterceptor);

   return reqObservable.pipe(
      timeout(environment.takingTooLongSeconds * 3 * 1000),
      finalize(() => clearTimeout(tooLong))
   );
};

const setTakingLongTimeout = (state: State, fromInterceptor: boolean): NodeJS.Timeout | null => {
   if (fromInterceptor) {
      return null;
   }

   return setTimeout(() => {
      state.siteMessage.value = {
         text: 'The server taking longer than usual to respond. Please wait...',
         type: MessageTypes.Warning
      };
   }, environment.takingTooLongSeconds * 1000);
};
