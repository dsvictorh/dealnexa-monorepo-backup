import { IMessage } from '@meracq/common/interfaces';
import { Validator } from '@meracq/common/utils';

import { InsertOrganizationCompanyTeamDto } from './organization-company-team.dtos';

export class OrganizationCompanyTeamValidations {
   public static readonly NAME_MAX_LENGTH = 50;
}

export class OrganizationCompanyTeamValidator {
   public static validateInsert(dto: InsertOrganizationCompanyTeamDto): Record<string, IMessage[]> {
      const messages = Validator.createDtoMessagesStructure(dto);

      // Organization Team
      Validator.check(dto, messages.organizationTeamId, 'Organization team is required', (value) => value != null);

      return messages;
   }
}
