import { Message } from '../interfaces';
import { Validator } from '../utils';

export type UserCredentialsDto = {
   email: string;
   password: string;
};

export class UserCredentialsDtoValidator {
   public static validate(dto: UserCredentialsDto): Record<string, Message[]> {
      const messages: Record<string, Message[]> = {};

      //email
      messages.email = [];
      Validator.check(dto, messages.email, 'Email is required', (value) => (value.email?.trim() ?? '') != '');

      //password
      messages.password = [];
      Validator.check(dto, messages.password, 'Password is required', (value) => (value.password?.trim() ?? '') != '');

      return messages;
   }
}
