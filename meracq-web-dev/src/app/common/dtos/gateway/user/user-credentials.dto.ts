import { IMessage } from '../../../interfaces';
import { Validator } from '../../../utils';

export type UserCredentialsDto = {
   email: string;
   password: string;
};

export class UserCredentialsDtoValidator {
   public static validate(dto: UserCredentialsDto): Record<string, IMessage[]> {
      const messages: Record<string, IMessage[]> = {};

      //email
      messages.email = [];
      Validator.check(dto, messages.email, 'Email is required', (value) => (value.email?.trim() ?? '') != '');

      //password
      messages.password = [];
      Validator.check(dto, messages.password, 'Password is required', (value) => (value.password?.trim() ?? '') != '');

      return messages;
   }
}
