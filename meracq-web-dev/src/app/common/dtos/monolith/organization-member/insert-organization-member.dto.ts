import { OrganizationRoles } from '@meracq/common/enums';
import { IMessage } from '@meracq/common/interfaces';
import { Validator } from '@meracq/common/utils';

export type InsertOrganizationMemberDto = {
   appUserId: number;
   organizationRoleId: number;
};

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
