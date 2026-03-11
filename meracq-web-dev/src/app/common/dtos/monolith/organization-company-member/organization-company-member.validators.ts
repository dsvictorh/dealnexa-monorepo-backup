import { OrganizationCompanyRoles } from '@meracq/common/enums';
import { IMessage } from '@meracq/common/interfaces';
import { Validator } from '@meracq/common/utils';

import {
   InsertOrganizationCompanyMemberDto,
   UpdateOrganizationCompanyMemberDto
} from './organization-company-member.dtos';

export class OrganizationCompanyMemberValidator {
   public static validateInsert(dto: InsertOrganizationCompanyMemberDto): Record<string, IMessage[]> {
      const messages = Validator.createDtoMessagesStructure(dto);

      //Organization Member
      Validator.check(
         dto,
         messages.organizationMemberId,
         'User is required',
         (value) => value.organizationMemberId != null
      );

      //Organization Company Role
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

   public static validateUpdate(dto: UpdateOrganizationCompanyMemberDto): Record<string, IMessage[]> {
      const messages = Validator.createDtoMessagesStructure(dto);

      //Organization Company Role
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
