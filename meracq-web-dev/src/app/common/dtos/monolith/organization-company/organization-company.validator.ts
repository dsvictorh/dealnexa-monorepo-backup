import { IMessage } from '@meracq/common/interfaces';
import { Validator } from '@meracq/common/utils';

import { InsertUpdateOrganizationCompanyDto } from './organization-company.dtos';

export class OrganizationCompanyValidations {
   public static readonly NAME_MAX_LENGTH = 50;
}

export class OrganizationCompanyValidator {
   public static validateInsertUpdate(dto: InsertUpdateOrganizationCompanyDto): Record<string, IMessage[]> {
      const messages = Validator.createDtoMessagesStructure(dto);

      //Name
      Validator.check(dto, messages.name, 'Name is required', (value) => (value.name?.trim() ?? '') != '') &&
         Validator.check(
            dto,
            messages.name,
            `Name cannot be longer than ${OrganizationCompanyValidations.NAME_MAX_LENGTH}`,
            (value) => value.name.length <= OrganizationCompanyValidations.NAME_MAX_LENGTH
         );

      return messages;
   }
}
