import { UserValidations } from '../../../constants';
import { IMessage } from '../../../interfaces';
import { Validator } from '../../../utils';

export type UserRegistrationDto = {
   email: string;
   fullName: string;
   password: string;
};

export class UserRegistrationDtoValidator {
   public static validate(dto: UserRegistrationDto): Record<string, IMessage[]> {
      const messages: Record<string, IMessage[]> = {};

      //email
      messages.email = [];
      Validator.check(dto, messages.email, 'Email is required', (value) => (value.email?.trim() ?? '') != '') &&
         Validator.check(
            dto,
            messages.email,
            `Email cannot be longer than ${UserValidations.EMAIL_MAX_LENGTH}`,
            (value) => value.email.length <= UserValidations.EMAIL_MAX_LENGTH
         ) &&
         Validator.check(dto, messages.email, `Email format is not valid`, (value) =>
            UserValidations.EMAIL_POLICY.test(value.email)
         );

      //fullName
      messages.fullName = [];
      Validator.check(
         dto,
         messages.fullName,
         'Full name is required',
         (value) => (value.fullName?.trim() ?? '') != ''
      ) &&
         Validator.check(
            dto,
            messages.fullName,
            `Full name cannot be longer than ${UserValidations.FULL_NAME_MAX_LENGTH}`,
            (value) => value.fullName.length <= UserValidations.FULL_NAME_MAX_LENGTH
         );

      //password
      messages.password = [];
      Validator.check(
         dto,
         messages.password,
         'Password is required',
         (value) => (value.password?.trim() ?? '') != ''
      ) &&
         Validator.check(
            dto,
            messages.password,
            `Password must have between ${UserValidations.PASSWORD_MIN_LENGTH} and ${UserValidations.PASSWORD_MAX_LENGTH} characters`,
            (value) =>
               value.password.length >= UserValidations.PASSWORD_MIN_LENGTH &&
               value.password.length <= UserValidations.PASSWORD_MAX_LENGTH
         ) &&
         Validator.check(dto, messages.password, `Password does not meet the strenght requirements`, (value) =>
            UserValidations.PASSWORD_POLICY.test(value.password)
         );

      return messages;
   }
}
