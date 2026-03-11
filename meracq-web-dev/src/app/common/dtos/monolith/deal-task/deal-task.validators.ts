import { DealTaskStatuses } from '@meracq/common/enums';
import { IMessage } from '@meracq/common/interfaces';
import { Validator } from '@meracq/common/utils';

import { InsertUpdateDealTaskDto } from './deal-task.dtos';

export class DealTaskValidations {
   public static readonly NAME_MAX_LENGTH = 50;
   public static readonly NOTES_MAX_LENGTH = 500;
}

export class DealTaskValidator {
   public static validateInsertUpdate(dto: InsertUpdateDealTaskDto): Record<string, IMessage[]> {
      const messages = Validator.createDtoMessagesStructure(dto);

      //Name
      Validator.check(dto, messages.name, 'Name is required', (value) => (value.name?.trim() ?? '') != '') &&
         Validator.check(
            dto,
            messages.name,
            `Name cannot be longer than ${DealTaskValidations.NAME_MAX_LENGTH} character`,
            (value) => value.name.length <= DealTaskValidations.NAME_MAX_LENGTH
         );

      //Notes
      Validator.check(
         dto,
         messages.notes,
         `Notes cannot be longer than ${DealTaskValidations.NOTES_MAX_LENGTH} characters`,
         (value) => (value.notes?.length ?? 0) <= DealTaskValidations.NOTES_MAX_LENGTH
      );

      //Due Date
      Validator.check(dto, messages.dueDate, 'Due date is required', (value) => value.dueDate != null);

      //Deal Task Status
      Validator.check(
         dto,
         messages.dealTaskStatusId,
         'Status is required',
         (value) => value.dealTaskStatusId != null
      ) &&
         Validator.check(
            dto,
            messages.dealTaskStatusId,
            `Status is not a valid option`,
            (value) => DealTaskStatuses[value.dealTaskStatusId] != null
         );

      return messages;
   }
}
