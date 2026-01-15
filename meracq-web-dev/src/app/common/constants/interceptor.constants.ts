import { environment } from 'src/environments/environment';

export class Interceptor {
   public static readonly REFRESH_ORIGINS = new Set<string>(
      Object.keys(environment)
         .filter(
            (key) =>
               (key.startsWith('apiGateway') || key.startsWith('apiMonolith')) &&
               (environment as Record<string, unknown>)[key] != null
         )
         .map((key) => (environment as Record<string, unknown>)[key] as string)
   );
   public static readonly SAFETY_WINDOW_MS = 60000;
   public static readonly EXPIRED_OR_INVALID_REFRESH_TOKEN = 'invalid_grant';
}
