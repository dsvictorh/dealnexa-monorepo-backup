import { IMessage } from '../../../interfaces';
import { Validator } from '../../../utils';

export type MfaInfoDto = {
   oob: string;
   code: string;
};

export class MfaInfoDtoValidator {
   public static validate(dto: MfaInfoDto): Record<string, IMessage[]> {
      const messages: Record<string, IMessage[]> = {};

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
