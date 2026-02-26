import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';

import { catchError, EMPTY, Observable, of } from 'rxjs';

import { LocalStorage, RequestHeaders } from '@meracq/common/constants';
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
         .pipe(catchError((error) => this.handleError(error, options)));
   }

   public post(url: string, data?: unknown, options?: IHttpOptions): Observable<IApiResponse> {
      const query = this.getQuery(options?.params);

      return this.httpClient
         .post<IApiResponse>(`${url}${query ? '?' + query : ''}`, data, {
            headers: this.getHeaders(options)
         })
         .pipe(catchError((error) => this.handleError(error, options)));
   }

   public put(url: string, data?: unknown, options?: IHttpOptions): Observable<IApiResponse> {
      const query = this.getQuery(options?.params);

      return this.httpClient
         .put<IApiResponse>(`${url}${query ? '?' + query : ''}`, data, {
            headers: this.getHeaders(options)
         })
         .pipe(catchError((error) => this.handleError(error, options)));
   }

   public patch(url: string, data?: unknown, options?: IHttpOptions): Observable<IApiResponse> {
      const query = this.getQuery(options?.params);

      return this.httpClient
         .patch<IApiResponse>(`${url}${query ? '?' + query : ''}`, data, {
            headers: this.getHeaders(options)
         })
         .pipe(catchError((error) => this.handleError(error, options)));
   }

   public delete(url: string, options?: IHttpOptions): Observable<IApiResponse> {
      const query = this.getQuery(options?.params);

      return this.httpClient
         .delete<IApiResponse>(`${url}${query ? '?' + query : ''}`, {
            headers: this.getHeaders(options)
         })
         .pipe(catchError((error) => this.handleError(error, options)));
   }

   private handleError(response: Error, options?: IHttpOptions): Observable<IApiResponse> {
      if (!(response instanceof HttpErrorResponse)) {
         this.state.siteMessage.value = {
            text: 'An unexpected error occurred',
            type: MessageTypes.Danger
         };

         throw response;
      }

      if (response.status == 0) {
         this.state.siteMessage.value = {
            text: 'Failed to connect to server',
            type: MessageTypes.Danger
         };

         throw response;
      }

      const fieldMessages = Object.keys(response.error?.messages ?? {});
      if (fieldMessages.some((key) => key != 'global')) {
         return of(response.error);
      }

      if (response.error.data != null) {
         console.warn(`HttpService ${response.status}: ${JSON.stringify(response.error.data, null, 3)}`);
      }

      const message = response.error.messages['global']?.[0];
      switch (response.status) {
         case 401:
            if (options?.accessToken || options?.refreshToken) {
               this.state.logout();
               this.state.siteMessage.value = {
                  text: message ?? 'Your session has expired. Please log in again',
                  type: MessageTypes.Warning
               };

               return EMPTY;
            }
            break;
         case 404:
            return of(response.error);
      }

      this.state.siteMessage.value = {
         text: message ?? 'An unexpected error occurred',
         type: MessageTypes.Danger
      };

      throw response;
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
