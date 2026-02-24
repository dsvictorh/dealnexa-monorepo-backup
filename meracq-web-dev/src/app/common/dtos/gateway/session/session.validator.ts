import { IMessage } from '@meracq/common/interfaces';
import { Validator } from '@meracq/common/utils';

import { MfaInfoDto } from './session.dtos';

export class SessionValidator {
   public static validateMfaInfo(dto: MfaInfoDto): Record<string, IMessage[]> {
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
