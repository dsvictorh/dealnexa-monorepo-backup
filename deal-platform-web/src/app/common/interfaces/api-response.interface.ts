export type APIResponse<T> = {
   httpStatusCode: number;
   success: boolean;
   messages: string[]; //TODO: How to handle message or messages?
   data: T;
};
