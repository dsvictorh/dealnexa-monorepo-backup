import { OrganizationRoles } from '@meracq/common/enums';
import { IMessage } from '@meracq/common/interfaces';
import { Validator } from '@meracq/common/utils';

import { InsertOrganizationMemberDto, UpdateOrganizationMemberDto } from './organization-member.dtos';

export class InsertOrganizationMemberDtoValidator {
   public static validate(dto: InsertOrganizationMemberDto): Record<string, IMessage[]> {
      const messages = Validator.createDtoMessagesStructure(dto);

      //Internal Username
      Validator.check(dto, messages.appUserId, 'App user is required', (value) => value.appUserId != null);

      //Organization Role
      Validator.check(
         dto,
         messages.organizationRoleId,
         'Organization role is required',
         (value) => value.organizationRoleId != null
      ) &&
         Validator.check(
            dto,
            messages.organizationRoleId,
            `Organization role is not a valid option`,
            (value) => OrganizationRoles[value.organizationRoleId] != null
         );

      return messages;
   }
}

export class UpdateOrganizationMemberDtoValidator {
   public static validate(dto: UpdateOrganizationMemberDto): Record<string, IMessage[]> {
      const messages = Validator.createDtoMessagesStructure(dto);

      //Organization Role
      Validator.check(
         dto,
         messages.organizationRoleId,
         'Organization role is required',
         (value) => value.organizationRoleId != null
      ) &&
         Validator.check(
            dto,
            messages.organizationRoleId,
            `Organization role is not a valid option`,
            (value) => OrganizationRoles[value.organizationRoleId] != null
         );

      //Is Suspended
      Validator.check(dto, messages.isSuspended, 'Is suspended is required', (value) => value.isSuspended != null);

      return messages;
   }
}
