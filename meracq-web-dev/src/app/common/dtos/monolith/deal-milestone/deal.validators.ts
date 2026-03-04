import { DealMilestoneStatuses } from '@meracq/common/enums';
import { IMessage } from '@meracq/common/interfaces';
import { Validator } from '@meracq/common/utils';

import { InsertUpdateDealMilestoneDto } from './deal-milestone.dtos';

export class DealMilestoneValidations {
   public static readonly NAME_MAX_LENGTH = 50;
   public static readonly NOTES_MAX_LENGTH = 500;
}

export class DealMilestoneValidator {
   public static validateInsertUpdate(dto: InsertUpdateDealMilestoneDto): Record<string, IMessage[]> {
      const messages = Validator.createDtoMessagesStructure(dto);

      //Name
      Validator.check(dto, messages.name, 'Name is required', (value) => (value.name?.trim() ?? '') != '') &&
         Validator.check(
            dto,
            messages.name,
            `Name cannot be longer than ${DealMilestoneValidations.NAME_MAX_LENGTH} character`,
            (value) => value.name.length <= DealMilestoneValidations.NAME_MAX_LENGTH
         );

      //Notes
      Validator.check(
         dto,
         messages.notes,
         `Notes cannot be longer than ${DealMilestoneValidations.NOTES_MAX_LENGTH} characters`,
         (value) => (value.notes?.length ?? 0) <= DealMilestoneValidations.NOTES_MAX_LENGTH
      );

      //Due Date
      Validator.check(dto, messages.dueDate, 'Due date is required', (value) => value.dueDate != null);

      //Deal Milestone Status
      Validator.check(
         dto,
         messages.dealMilestoneStatusId,
         'Status is required',
         (value) => value.dealMilestoneStatusId != null
      ) &&
         Validator.check(
            dto,
            messages.dealMilestoneStatusId,
            `Status is not a valid option`,
            (value) => DealMilestoneStatuses[value.dealMilestoneStatusId] != null
         );

      return messages;
   }
}
