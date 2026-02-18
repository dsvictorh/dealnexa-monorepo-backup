export type UserCredentialsDto = {
   email: string;
   password: string;
};

export type UserIdentifierDto = {
   userId?: string;
   email?: string;
};

export type UserPasswordDto = {
   password: string;
};

export type UserRegistrationDto = {
   email: string;
   fullName: string;
   password: string;
};

export type UserUpdateDto = {
   email: string;
   fullName: string;
};
