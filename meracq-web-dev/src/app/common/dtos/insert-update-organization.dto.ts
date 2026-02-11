import { OrganizationValidations } from '../constants';
import { IMessage } from '../interfaces';
import { Validator } from '../utils';

export type InsertUpdateOrganizationDto = {
   name: string;
   url: string;
   internalUsername: string;
};

export class InsertUpdateOrganizationDtoValidator {
   public static validate(dto: InsertUpdateOrganizationDto): Record<string, IMessage[]> {
      const messages: Record<string, IMessage[]> = {};

      //name
      messages.name = [];
      Validator.check(dto, messages.name, 'Name is required', (value) => (value.name?.trim() ?? '') != '') &&
         Validator.check(
            dto,
            messages.name,
            `Name cannot be longer than ${OrganizationValidations.NAME_MAX_LENGTH}`,
            (value) => value.name.length <= OrganizationValidations.NAME_MAX_LENGTH
         );

      //url
      messages.url = [];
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

      //internalUsername
      messages.internalUsername = [];
      Validator.check(
         dto,
         messages.internalUsername,
         'Internal username is required',
         (value) => (value.internalUsername?.trim() ?? '') != ''
      ) &&
         Validator.check(
            dto,
            messages.internalUsername,
            `Internal username cannot be longer than ${OrganizationValidations.INTERNAL_USERNAME_MAX_LENGTH}`,
            (value) => value.internalUsername.length <= OrganizationValidations.INTERNAL_USERNAME_MAX_LENGTH
         ) &&
         Validator.check(
            dto,
            messages.internalUsername,
            `Internal username must contain only lowercase letters and numbers separated by dots`,
            (value) => OrganizationValidations.INTERNAL_USERNAME_POLICY.test(value.internalUsername)
         );

      return messages;
   }
}
