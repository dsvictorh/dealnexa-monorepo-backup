import { IMessage } from '@meracq/common/interfaces';
import { Validator } from '@meracq/common/utils';

import { InsertUpdateOrganizationTeamDto } from './organization-team.dtos';

export class OrganizationTeamValidations {
   public static readonly NAME_MAX_LENGTH = 50;
}

export class OrganizationTeamValidator {
   public static validateInsertUpdate(dto: InsertUpdateOrganizationTeamDto): Record<string, IMessage[]> {
      const messages = Validator.createDtoMessagesStructure(dto);

      // Name
      Validator.check(dto, messages.name, 'Name is required', (value) => (value.name?.trim() ?? '') != '') &&
         Validator.check(
            dto,
            messages.name,
            `Name cannot be longer than ${OrganizationTeamValidations.NAME_MAX_LENGTH}`,
            (value) => value.name.length <= OrganizationTeamValidations.NAME_MAX_LENGTH
         );

      return messages;
   }
}
