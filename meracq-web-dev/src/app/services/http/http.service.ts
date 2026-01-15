import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';

import { catchError, finalize, Observable, of, timeout, TimeoutError } from 'rxjs';
import { environment } from 'src/environments/environment';

import { LocalStorage, RequestHeaders } from '@meracq/common/constants';
import { IApiResponse, IHttpOptions } from '@meracq/common/interfaces';
import { State } from '@meracq/state';

@Injectable({
   providedIn: 'root'
})
export class HttpService {
   private readonly httpClient = inject(HttpClient);
   private readonly state = inject(State);

   private readonly _takingTooLongSeconds: number;

   public constructor() {
      this._takingTooLongSeconds = environment.takingTooLongSeconds;
   }

   public get(url: string, options?: IHttpOptions): Observable<IApiResponse> {
      const tooLong = this.setTakingLongTimeout();
      const query = this.getQuery(options?.params);

      return this.httpClient
         .get<IApiResponse>(`${url}${query ? '?' + query : ''}`, {
            headers: this.getHeaders(options)
         })
         .pipe(
            timeout(this._takingTooLongSeconds * 3 * 1000),
            catchError((error) => this.handleError(error)),
            finalize(() => clearTimeout(tooLong))
         );
   }

   public post(url: string, data?: unknown, options?: IHttpOptions): Observable<IApiResponse> {
      const tooLong = this.setTakingLongTimeout();
      const query = this.getQuery(options?.params);

      return this.httpClient
         .post<IApiResponse>(`${url}${query ? '?' + query : ''}`, data, {
            headers: this.getHeaders(options)
         })
         .pipe(
            timeout(this._takingTooLongSeconds * 3 * 1000),
            catchError((error) => this.handleError(error)),
            finalize(() => clearTimeout(tooLong))
         );
   }

   public put(url: string, data?: unknown, options?: IHttpOptions): Observable<IApiResponse> {
      const tooLong = this.setTakingLongTimeout();
      const query = this.getQuery(options?.params);

      return this.httpClient
         .put<IApiResponse>(`${url}${query ? '?' + query : ''}`, data, {
            headers: this.getHeaders(options)
         })
         .pipe(
            timeout(this._takingTooLongSeconds * 3 * 1000),
            catchError((error) => this.handleError(error)),
            finalize(() => clearTimeout(tooLong))
         );
   }

   public patch(url: string, data?: unknown, options?: IHttpOptions): Observable<IApiResponse> {
      const tooLong = this.setTakingLongTimeout();
      const query = this.getQuery(options?.params);

      return this.httpClient
         .patch<IApiResponse>(`${url}${query ? '?' + query : ''}`, data, {
            headers: this.getHeaders(options)
         })
         .pipe(
            timeout(this._takingTooLongSeconds * 3 * 1000),
            catchError((error) => this.handleError(error)),
            finalize(() => clearTimeout(tooLong))
         );
   }

   public delete(url: string, options?: IHttpOptions): Observable<IApiResponse> {
      const tooLong = this.setTakingLongTimeout();
      const query = this.getQuery(options?.params);

      return this.httpClient
         .delete<IApiResponse>(`${url}${query ? '?' + query : ''}`, {
            headers: this.getHeaders(options)
         })
         .pipe(
            timeout(this._takingTooLongSeconds * 3 * 1000),
            catchError((error) => this.handleError(error)),
            finalize(() => clearTimeout(tooLong))
         );
   }

   private setTakingLongTimeout(): NodeJS.Timeout {
      return setTimeout(() => {
         //TODO CHANGE CONSOLE LOG WITH GLOBAL MESSAGE
         console.log('Action taking too long');
      }, this._takingTooLongSeconds * 1000);
   }

   private handleError(response: Error): Observable<IApiResponse> {
      if (response instanceof HttpErrorResponse) {
         if (response.status == 0) {
            //TODO CHANGE CONSOLE LOG WITH GLOBAL MESSAGE
            console.log('Failed to connect to server');
         } else if (response.status == 500) {
            console.warn(`HttpService ${response.status}: ${JSON.stringify(response.error.data, null, 3)}`);
            //TODO CHANGE CONSOLE LOG WITH GLOBAL MESSAGE
            console.log(response.error.messages['global']?.[0] ?? 'An unexpected error has occurred');
         }

         return of(response.error);
      } else if (response instanceof TimeoutError) {
         //TODO CHANGE CONSOLE LOG WITH GLOBAL MESSAGE
         console.log('Failed to connect to server');
      }

      console.warn(`HttpService: ${JSON.stringify(response.message, null, 3)}`);
      //TODO CHANGE CONSOLE LOG WITH GLOBAL MESSAGE
      console.log('An unexpected error has occurred');
      return of({ httpStatusCode: null, success: false, messages: {}, data: null });
   }

   private getHeaders(options?: IHttpOptions): Record<string, string | string[]> {
      return {
         [RequestHeaders.CONTENT_TYPE]: 'application/json',
         ...(options?.accessToken && { [RequestHeaders.AUTHORIZATION]: `Bearer ${this.state.session.value}` }),
         ...(options?.refreshToken && { [RequestHeaders.REFRESH]: localStorage.getItem(LocalStorage.REFRESH_TOKEN) })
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
