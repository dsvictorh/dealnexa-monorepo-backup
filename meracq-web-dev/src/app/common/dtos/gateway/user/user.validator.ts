import { MessageTypes } from '@meracq/common/enums';
import { IMessage } from '@meracq/common/interfaces';
import { Validator } from '@meracq/common/utils';

import {
   UserCredentialsDto,
   UserIdentifierDto,
   UserPasswordDto,
   UserRegistrationDto,
   UserUpdateDto
} from './user.dtos';

export class UserValidations {
   public static readonly EMAIL_MAX_LENGTH = 254;
   public static readonly FULL_NAME_MAX_LENGTH = 128;
   public static readonly PASSWORD_MIN_LENGTH = 8;
   public static readonly PASSWORD_MAX_LENGTH = 72;
   public static readonly PASSWORD_POLICY = /^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[^a-zA-Z\d]).{8,72}$/;
   public static readonly EMAIL_POLICY = /^[A-Za-z0-9._%+-]+@[A-Za-z0-9.-]+\.[A-Za-z]{2,}$/;

   public static readonly PASSWORD_STRENGTH_MESSAGE = {
      text: 'Use 8 to 72 characters with a mix of letters, numbers & symbols',
      type: MessageTypes.Neutral
   };

   public static readonly USER_NOT_VERIFIED = {
      type: MessageTypes.Warning,
      text: 'Not available. Email has not been verified'
   };
}

export class UserValidator {
   public static validateUserCredentials(dto: UserCredentialsDto): Record<string, IMessage[]> {
      const messages: Record<string, IMessage[]> = {};

      //email
      messages.email = [];
      Validator.check(dto, messages.email, 'Email is required', (value) => (value.email?.trim() ?? '') != '');

      //password
      messages.password = [];
      Validator.check(dto, messages.password, 'Password is required', (value) => (value.password?.trim() ?? '') != '');

      return messages;
   }

   public static validateUserIdentifierEmail(dto: UserIdentifierDto): Record<string, IMessage[]> {
      const messages: Record<string, IMessage[]> = {};

      messages.email = [];
      Validator.check(dto, messages.email, 'Email is required', (value) => (value.email?.trim() ?? '') !== '') &&
         Validator.check(
            dto,
            messages.email,
            `Email cannot be longer than ${UserValidations.EMAIL_MAX_LENGTH}`,
            (value) => value.email!.length <= UserValidations.EMAIL_MAX_LENGTH
         ) &&
         Validator.check(dto, messages.email, 'Email format is not valid', (value) =>
            UserValidations.EMAIL_POLICY.test(value.email!)
         );

      return messages;
   }

   public static validateUserPassword(dto: UserPasswordDto): Record<string, IMessage[]> {
      const messages: Record<string, IMessage[]> = {};

      messages.password = [];
      Validator.check(
         dto,
         messages.password,
         'Password is required',
         (value) => (value.password?.trim() ?? '') != ''
      ) &&
         Validator.check(
            dto,
            messages.password,
            `Password must have between ${UserValidations.PASSWORD_MIN_LENGTH} and ${UserValidations.PASSWORD_MAX_LENGTH} characters`,
            (value) =>
               value.password.length >= UserValidations.PASSWORD_MIN_LENGTH &&
               value.password.length <= UserValidations.PASSWORD_MAX_LENGTH
         ) &&
         Validator.check(dto, messages.password, `Password does not meet the strength requirements`, (value) =>
            UserValidations.PASSWORD_POLICY.test(value.password)
         );

      return messages;
   }

   public static validateUserRegistration(dto: UserRegistrationDto): Record<string, IMessage[]> {
      const messages: Record<string, IMessage[]> = {};

      //email
      messages.email = [];
      Validator.check(dto, messages.email, 'Email is required', (value) => (value.email?.trim() ?? '') != '') &&
         Validator.check(
            dto,
            messages.email,
            `Email cannot be longer than ${UserValidations.EMAIL_MAX_LENGTH}`,
            (value) => value.email.length <= UserValidations.EMAIL_MAX_LENGTH
         ) &&
         Validator.check(dto, messages.email, `Email format is not valid`, (value) =>
            UserValidations.EMAIL_POLICY.test(value.email)
         );

      //fullName
      messages.fullName = [];
      Validator.check(
         dto,
         messages.fullName,
         'Full name is required',
         (value) => (value.fullName?.trim() ?? '') != ''
      ) &&
         Validator.check(
            dto,
            messages.fullName,
            `Full name cannot be longer than ${UserValidations.FULL_NAME_MAX_LENGTH}`,
            (value) => value.fullName.length <= UserValidations.FULL_NAME_MAX_LENGTH
         );

      //password
      messages.password = [];
      Validator.check(
         dto,
         messages.password,
         'Password is required',
         (value) => (value.password?.trim() ?? '') != ''
      ) &&
         Validator.check(
            dto,
            messages.password,
            `Password must have between ${UserValidations.PASSWORD_MIN_LENGTH} and ${UserValidations.PASSWORD_MAX_LENGTH} characters`,
            (value) =>
               value.password.length >= UserValidations.PASSWORD_MIN_LENGTH &&
               value.password.length <= UserValidations.PASSWORD_MAX_LENGTH
         ) &&
         Validator.check(dto, messages.password, `Password does not meet the strenght requirements`, (value) =>
            UserValidations.PASSWORD_POLICY.test(value.password)
         );

      return messages;
   }

   public static validateUserUpdate(dto: UserUpdateDto): Record<string, IMessage[]> {
      const messages: Record<string, IMessage[]> = {};

      messages.email = [];
      Validator.check(dto, messages.email, 'Email is required', (value) => (value.email?.trim() ?? '') != '') &&
         Validator.check(
            dto,
            messages.email,
            `Email cannot be longer than ${UserValidations.EMAIL_MAX_LENGTH}`,
            (value) => value.email.length <= UserValidations.EMAIL_MAX_LENGTH
         ) &&
         Validator.check(dto, messages.email, `Email format is not valid`, (value) =>
            UserValidations.EMAIL_POLICY.test(value.email)
         );

      messages.fullName = [];
      Validator.check(
         dto,
         messages.fullName,
         'Full name is required',
         (value) => (value.fullName?.trim() ?? '') != ''
      ) &&
         Validator.check(
            dto,
            messages.fullName,
            `Full name cannot be longer than ${UserValidations.FULL_NAME_MAX_LENGTH}`,
            (value) => value.fullName.length <= UserValidations.FULL_NAME_MAX_LENGTH
         );

      return messages;
   }
}
