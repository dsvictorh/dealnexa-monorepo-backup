import { Message } from '../interfaces';
import { Validator } from '../utils';

export type MfaInfoDto = {
   oob: string;
   code: string;
};

export class MfaInfoDtoValidator {
   public static validate(dto: MfaInfoDto): Record<string, Message[]> {
      const messages: Record<string, Message[]> = {};

      //oob
      messages.oob = [];
      Validator.check(
         dto,
         messages.oob,
         'Invalid 2Factor authentication operation. Log in again',
         (value) => (value.oob?.trim() ?? '') != ''
      );

      //password
      messages.code = [];
      Validator.check(dto, messages.code, 'Code is required', (value) => (value.code?.trim() ?? '') != '');

      return messages;
   }
}
