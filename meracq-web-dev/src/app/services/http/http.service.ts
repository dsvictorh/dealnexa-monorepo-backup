import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';

import { catchError, Observable, of, TimeoutError } from 'rxjs';

import { Interceptor, LocalStorage, RequestHeaders } from '@meracq/common/constants';
import { MessageTypes } from '@meracq/common/enums';
import { IApiResponse, IHttpOptions } from '@meracq/common/interfaces';
import { State } from '@meracq/state';

@Injectable({
   providedIn: 'root'
})
export class HttpService {
   private readonly httpClient = inject(HttpClient);
   private readonly state = inject(State);

   public get(url: string, options?: IHttpOptions): Observable<IApiResponse> {
      const query = this.getQuery(options?.params);

      return this.httpClient
         .get<IApiResponse>(`${url}${query ? '?' + query : ''}`, {
            headers: this.getHeaders(options)
         })
         .pipe(catchError((error) => this.handleError(error, url, options)));
   }

   public post(url: string, data?: unknown, options?: IHttpOptions): Observable<IApiResponse> {
      const query = this.getQuery(options?.params);

      return this.httpClient
         .post<IApiResponse>(`${url}${query ? '?' + query : ''}`, data, {
            headers: this.getHeaders(options)
         })
         .pipe(catchError((error) => this.handleError(error, url, options)));
   }

   public put(url: string, data?: unknown, options?: IHttpOptions): Observable<IApiResponse> {
      const query = this.getQuery(options?.params);

      return this.httpClient
         .put<IApiResponse>(`${url}${query ? '?' + query : ''}`, data, {
            headers: this.getHeaders(options)
         })
         .pipe(catchError((error) => this.handleError(error, url, options)));
   }

   public patch(url: string, data?: unknown, options?: IHttpOptions): Observable<IApiResponse> {
      const query = this.getQuery(options?.params);

      return this.httpClient
         .patch<IApiResponse>(`${url}${query ? '?' + query : ''}`, data, {
            headers: this.getHeaders(options)
         })
         .pipe(catchError((error) => this.handleError(error, url, options)));
   }

   public delete(url: string, options?: IHttpOptions): Observable<IApiResponse> {
      const query = this.getQuery(options?.params);

      return this.httpClient
         .delete<IApiResponse>(`${url}${query ? '?' + query : ''}`, {
            headers: this.getHeaders(options)
         })
         .pipe(catchError((error) => this.handleError(error, url, options)));
   }

   private handleError(response: Error, url: string, options?: IHttpOptions): Observable<IApiResponse> {
      if (response instanceof HttpErrorResponse) {
         if (response.status == 0) {
            if (!options?.silentError) {
               this.state.siteMessage.value = {
                  text: 'Failed to connect to server',
                  type: MessageTypes.Danger
               };
            }
         } else {
            if (response.error.data != null) {
               console.warn(`HttpService ${response.status}: ${JSON.stringify(response.error.data, null, 3)}`);
            }

            const message = response.error.messages['global']?.[0];
            switch (response.status) {
               case 401:
                  if (Interceptor.API_ORIGINS.has(url) && (options?.accessToken || options?.refreshToken)) {
                     if (!options?.silentError) {
                        this.state.siteMessage.value = {
                           text: message ?? 'Your session has expired. Please log in again',
                           type: MessageTypes.Warning
                        };
                     }

                     this.state.logout();
                  } else if (message != null && !options?.silentError) {
                     this.state.siteMessage.value = {
                        text: message,
                        type: MessageTypes.Danger
                     };
                  }
                  break;
               default:
                  if (message != null && !options?.silentError) {
                     this.state.siteMessage.value = {
                        text: message,
                        type: MessageTypes.Danger
                     };
                  } else if (!options?.silentError) {
                     this.state.siteMessage.value = {
                        text: 'An unexpected error occurred in the server',
                        type: MessageTypes.Danger
                     };
                  }
                  break;
            }

            return of(response.error);
         }
      } else if (response instanceof TimeoutError && !options?.silentError) {
         this.state.siteMessage.value = {
            text: 'Failed to connect to server',
            type: MessageTypes.Danger
         };
      } else if (!options?.silentError) {
         this.state.siteMessage.value = {
            text: 'An unexpected error occurred',
            type: MessageTypes.Danger
         };
      }

      console.error(`HttpService: ${JSON.stringify(response.message, null, 3)}`);
      return of({ httpStatusCode: null, success: false, messages: {}, data: null });
   }

   private getHeaders(options?: IHttpOptions): Record<string, string | string[]> {
      const accessToken = this.state.userSession.value?.accessToken;
      const refreshToken = localStorage.getItem(LocalStorage.REFRESH_TOKEN);

      return {
         [RequestHeaders.CONTENT_TYPE]: 'application/json',
         ...(options?.accessToken &&
            accessToken != null && { [RequestHeaders.AUTHORIZATION]: `Bearer ${accessToken}` }),
         ...(options?.refreshToken && refreshToken != null && { [RequestHeaders.REFRESH]: refreshToken })
      };
   }

   private getQuery(params: Record<string, unknown>, prefix: string = null): string {
      let query = '';

      for (const prop in params) {
         const param = params[prop];

         if (Array.isArray(param)) {
            for (const value of param) {
               query += this.getQueryParam(prop, value, prefix);
            }
         } else if (param != null && typeof param === 'object' && !(param instanceof Date)) {
            query += `${!query ? '' : '&'}${this.getQuery(param as Record<string, unknown>, prop)}`;
         } else {
            query += this.getQueryParam(prop, param, prefix);
         }
      }

      return query;
   }

   private getQueryParam(prop: string, param: unknown, prefix?: string): string {
      prop = prefix != null ? `${prefix}.${prop}` : prop;

      if (param == null) {
         return `${prop}=&`;
      } else if (param instanceof Date) {
         return `${prop}=${param.toISOString()}&`;
      } else {
         return `${prop}=${param}&`;
      }
   }
}
