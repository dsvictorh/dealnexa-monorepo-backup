import { UserValidations } from '../../../constants';
import { IMessage } from '../../../interfaces';
import { Validator } from '../../../utils';

export type UserUpdateDto = {
   email: string;
   fullName: string;
};

export class UserUpdateDtoValidator {
   public static validate(dto: UserUpdateDto): Record<string, IMessage[]> {
      const messages: Record<string, IMessage[]> = {};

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

      return messages;
   }
}
