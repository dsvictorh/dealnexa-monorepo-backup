import { IMessage } from '@meracq/common/interfaces';
import { Validator } from '@meracq/common/utils';

import { AppUserValidations, UpdateAppUserUsernameDto } from './app-user.dtos';

export class AppUserValidator {
   public static validateAppUserAccount(dto: UpdateAppUserUsernameDto): Record<string, IMessage[]> {
      const messages: Record<string, IMessage[]> = {};

      messages.username = [];
      Validator.check(
         dto,
         messages.username,
         'Username is required',
         (value) => (value.username?.trim() ?? '') !== ''
      ) &&
         Validator.check(
            dto,
            messages.username,
            `Username cannot be longer than ${AppUserValidations.INTERNAL_USERNAME_MAX_LENGTH} characters`,
            (value) => value.username.length <= AppUserValidations.INTERNAL_USERNAME_MAX_LENGTH
         ) &&
         Validator.check(
            dto,
            messages.username,
            'Username format is not valid. Use only lowercase letters, numbers, and periods as separators',
            (value) => AppUserValidations.INTERNAL_USERNAME_POLICY.test(value.username)
         );

      return messages;
   }
}
