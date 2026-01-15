export type IApiResponse = {
   httpStatusCode: number;
   success: boolean;
   messages: Record<string, string[]>;
   data: unknown;
};
