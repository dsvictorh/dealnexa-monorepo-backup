export type FollowupDto = {
   code: string;
   metadata?: Record<string, string>;
};

export type MfaInfoDto = {
   oob: string;
   code: string;
};

export type TokenDataDto = {
   accessToken: string;
   idToken: string;
   refreshToken: string;
};
