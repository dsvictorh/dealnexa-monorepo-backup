export class UserValidations {
   public static readonly EMAIL_MAX_LENGTH = 254;
   public static readonly FULL_NAME_MAX_LENGTH = 128;
   public static readonly PASSWORD_MIN_LENGTH = 8;
   public static readonly PASSWORD_MAX_LENGTH = 72;
   public static readonly PASSWORD_POLICY = /^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[^a-zA-Z\d]).{8,72}$/;
   public static readonly EMAIL_POLICY = /^[A-Za-z0-9._%+-]+@[A-Za-z0-9.-]+\.[A-Za-z]{2,}$/;
}
