import { UserValidations } from '../../../constants';
import { IMessage } from '../../../interfaces';
import { Validator } from '../../../utils';

export type UserPasswordDto = {
   password: string;
};

export class UserPasswordDtoValidator {
   public static validate(dto: UserPasswordDto): Record<string, IMessage[]> {
      const messages: Record<string, IMessage[]> = {};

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
         Validator.check(dto, messages.password, `Password does not meet the strength requirements`, (value) =>
            UserValidations.PASSWORD_POLICY.test(value.password)
         );

      return messages;
   }
}
