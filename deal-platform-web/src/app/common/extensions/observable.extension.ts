import { map, Observable } from 'rxjs';

import { APIResponse } from '../interfaces/api-response.interface';

declare module 'rxjs' {
   /* eslint-disable-next-line @typescript-eslint/consistent-type-definitions -- Module declaration for extension requires interface */
   interface Observable<T> {
      mapObjectResponse<I = T>(callback: (item: unknown) => I): Observable<APIResponse<I>>;
      mapArrayResponse<I = T>(callback: (item: unknown) => I): Observable<APIResponse<I[]>>;
   }
}

Observable.prototype.mapObjectResponse = function <T>(
   callback: (item: unknown) => T,
): Observable<APIResponse<T>> {
   return this.pipe(
      map((response: APIResponse<unknown>) => ({
         ...response,
         data: response.data ? callback(response?.data) : null,
      })),
   );
};

Observable.prototype.mapArrayResponse = function <T>(
   callback: (item: unknown) => T,
): Observable<APIResponse<T[]>> {
   return this.pipe(
      map((response: APIResponse<unknown[]>) => ({
         ...response,
         data: response.data?.map(callback) ?? [],
      })),
   );
};
