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

      //Internal Username
      Validator.check(
         dto,
         messages.organizationMemberId,
         'Organization member is required',
         (value) => value.organizationMemberId != null
      );

      //OrganizationCompany Role
      Validator.check(
         dto,
         messages.organizationCompanyRoleId,
         'Company role is required',
         (value) => value.organizationCompanyRoleId != null
      ) &&
         Validator.check(
            dto,
            messages.organizationCompanyRoleId,
            `Company role is not a valid option`,
            (value) => OrganizationCompanyRoles[value.organizationCompanyRoleId] != null
         );

      return messages;
   }

   public static validateUpdate(dto: UpdateOrganizationCompanyMemberDto): Record<string, IMessage[]> {
      const messages = Validator.createDtoMessagesStructure(dto);

      //OrganizationCompany Role
      Validator.check(
         dto,
         messages.organizationCompanyRoleId,
         'Company role is required',
         (value) => value.organizationCompanyRoleId != null
      ) &&
         Validator.check(
            dto,
            messages.organizationCompanyRoleId,
            `Company role is not a valid option`,
            (value) => OrganizationCompanyRoles[value.organizationCompanyRoleId] != null
         );

      return messages;
   }
}
