import { OrganizationCompanyRoles } from '@meracq/common/enums';
import { IMessage } from '@meracq/common/interfaces';
import { Validator } from '@meracq/common/utils';

import { InsertOrganizationTeamMemberDto, UpdateOrganizationTeamMemberDto } from './organization-team-member.dtos';

export class OrganizationTeamMemberValidator {
   public static validateInsert(dto: InsertOrganizationTeamMemberDto): Record<string, IMessage[]> {
      const messages = Validator.createDtoMessagesStructure(dto);

      // Organization Member
      Validator.check(
         dto,
         messages.organizationMemberId,
         'User is required',
         (value) => value.organizationMemberId != null
      );

      // Organization Company Role
      Validator.check(
         dto,
         messages.organizationCompanyRoleId,
         'Role is required',
         (value) => value.organizationCompanyRoleId != null
      ) &&
         Validator.check(
            dto,
            messages.organizationCompanyRoleId,
            'Role is not a valid option',
            (value) => OrganizationCompanyRoles[value.organizationCompanyRoleId] != null
         );

      return messages;
   }

   public static validateUpdate(dto: UpdateOrganizationTeamMemberDto): Record<string, IMessage[]> {
      const messages = Validator.createDtoMessagesStructure(dto);

      // Organization Company Role
      Validator.check(
         dto,
         messages.organizationCompanyRoleId,
         'Role is required',
         (value) => value.organizationCompanyRoleId != null
      ) &&
         Validator.check(
            dto,
            messages.organizationCompanyRoleId,
            'Role is not a valid option',
            (value) => OrganizationCompanyRoles[value.organizationCompanyRoleId] != null
         );

      return messages;
   }
}
