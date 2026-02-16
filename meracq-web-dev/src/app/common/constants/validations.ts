import { MessageTypes } from '../enums';

export class UserValidations {
   public static readonly EMAIL_MAX_LENGTH = 254;
   public static readonly FULL_NAME_MAX_LENGTH = 128;
   public static readonly PASSWORD_MIN_LENGTH = 8;
   public static readonly PASSWORD_MAX_LENGTH = 72;
   public static readonly PASSWORD_POLICY = /^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[^a-zA-Z\d]).{8,72}$/;
   public static readonly EMAIL_POLICY = /^[A-Za-z0-9._%+-]+@[A-Za-z0-9.-]+\.[A-Za-z]{2,}$/;

   public static readonly USER_NOT_VERIFIED = {
      type: MessageTypes.Warning,
      text: 'Not available. Email has not been verified'
   };
}

export class AppUserValidations {
   public static readonly INTERNAL_USERNAME_MAX_LENGTH = 50;
   public static readonly INTERNAL_USERNAME_POLICY = /^([a-z0-9]+\.)*[a-z0-9]+$/;
}

export class OrganizationValidations {
   public static readonly NAME_MAX_LENGTH = 50;
   public static readonly URL_MAX_LENGTH = 50;
   public static readonly URL_POLICY = /^([a-z0-9]+-)*[a-z0-9]+$/;
}
