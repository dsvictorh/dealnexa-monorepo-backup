import { UserValidations } from '../../../constants';
import { IMessage } from '../../../interfaces';
import { Validator } from '../../../utils';

export type UserIdentifierDto = {
   userId?: string;
   email?: string;
};

export class UserIdentifierDtoValidator {
   public static validateEmail(dto: UserIdentifierDto): Record<string, IMessage[]> {
      const messages: Record<string, IMessage[]> = {};

      messages.email = [];
      Validator.check(dto, messages.email, 'Email is required', (value) => (value.email?.trim() ?? '') !== '') &&
         Validator.check(
            dto,
            messages.email,
            `Email cannot be longer than ${UserValidations.EMAIL_MAX_LENGTH}`,
            (value) => value.email!.length <= UserValidations.EMAIL_MAX_LENGTH
         ) &&
         Validator.check(dto, messages.email, 'Email format is not valid', (value) =>
            UserValidations.EMAIL_POLICY.test(value.email!)
         );

      return messages;
   }
}
