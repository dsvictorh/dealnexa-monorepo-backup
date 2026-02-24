import { IMessage } from '@meracq/common/interfaces';
import { Validator } from '@meracq/common/utils';

import { InsertUpdateOrganizationDto } from './organization.dtos';

export class OrganizationValidations {
   public static readonly NAME_MAX_LENGTH = 50;
   public static readonly URL_MAX_LENGTH = 50;
   public static readonly URL_POLICY = /^([a-z0-9]+-)*[a-z0-9]+$/;
}

export class OrganizationValidator {
   public static validateInsertUpdate(dto: InsertUpdateOrganizationDto): Record<string, IMessage[]> {
      const messages = Validator.createDtoMessagesStructure(dto);

      //Name
      Validator.check(dto, messages.name, 'Name is required', (value) => (value.name?.trim() ?? '') != '') &&
         Validator.check(
            dto,
            messages.name,
            `Name cannot be longer than ${OrganizationValidations.NAME_MAX_LENGTH}`,
            (value) => value.name.length <= OrganizationValidations.NAME_MAX_LENGTH
         );

      //Url
      Validator.check(dto, messages.url, 'Url is required', (value) => (value.url?.trim() ?? '') != '') &&
         Validator.check(
            dto,
            messages.url,
            `Url cannot be longer than ${OrganizationValidations.URL_MAX_LENGTH}`,
            (value) => value.url.length <= OrganizationValidations.URL_MAX_LENGTH
         ) &&
         Validator.check(
            dto,
            messages.url,
            `Url must contain only lowercase letters and numbers separated by hyphens`,
            (value) => OrganizationValidations.URL_POLICY.test(value.url)
         );

      return messages;
   }
}
