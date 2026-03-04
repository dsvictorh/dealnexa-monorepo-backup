import { parse } from 'date-fns';

import { DealIndustries } from '@meracq/common/enums';
import { IMessage } from '@meracq/common/interfaces';
import { Validator } from '@meracq/common/utils';

import { InsertDealDto, UpdateDealInfoDto } from './deal.dtos';

export class DealValidations {
   public static readonly NAME_MAX_LENGTH = 50;
   public static readonly SELLER_NAME_MAX_LENGTH = 500;
}

export class DealValidator {
   public static validateInsert(dto: InsertDealDto): Record<string, IMessage[]> {
      const messages = Validator.createDtoMessagesStructure(dto);

      //Name
      Validator.check(dto, messages.name, 'Name is required', (value) => (value.name?.trim() ?? '') != '') &&
         Validator.check(
            dto,
            messages.name,
            `Name cannot be longer than ${DealValidations.NAME_MAX_LENGTH} character`,
            (value) => value.name.length <= DealValidations.NAME_MAX_LENGTH
         );

      //Seller Name
      Validator.check(
         dto,
         messages.sellerName,
         `Seller Name cannot be longer than ${DealValidations.SELLER_NAME_MAX_LENGTH} characters`,
         (value) => (value.sellerName?.length ?? 0) <= DealValidations.SELLER_NAME_MAX_LENGTH
      );

      //EV Range Low
      Validator.check(dto, messages.evRangeLow, 'Low value is required', (value) => value.evRangeLow != null) &&
         Validator.check(dto, messages.evRangeLow, 'Low value must be greater than 0', (value) => value.evRangeLow > 0);

      //EV Range High
      Validator.check(dto, messages.evRangeHigh, 'Hight value is required', (value) => value.evRangeHigh != null) &&
         Validator.check(
            dto,
            messages.evRangeHigh,
            'High value must be greater than 0',
            (value) => value.evRangeHigh > 0
         ) &&
         Validator.check(
            dto,
            messages.evRangeHigh,
            'High value must be greater than or equal to low value',
            (value) => value.evRangeHigh >= value.evRangeLow
         );

      //Organization Member
      Validator.check(
         dto,
         messages.organizationMemberId,
         'Owner is required',
         (value) => value.organizationMemberId != null
      );

      //Organization Company
      Validator.check(
         dto,
         messages.organizationCompanyId,
         'Portfolio company is required',
         (value) => value.organizationCompanyId != null
      );

      //Deal Industry
      Validator.check(dto, messages.dealIndustryId, 'Industry is required', (value) => value.dealIndustryId != null) &&
         Validator.check(
            dto,
            messages.dealIndustryId,
            `Industry is not a valid option`,
            (value) => DealIndustries[value.dealIndustryId] != null
         );

      //Deal Priority
      Validator.check(dto, messages.dealPriorityId, 'Priority is required', (value) => value.dealPriorityId != null) &&
         Validator.check(
            dto,
            messages.dealPriorityId,
            `Priority is not a valid option`,
            (value) => DealIndustries[value.dealPriorityId] != null
         );

      //Target Close Date
      Validator.check(
         dto,
         messages.targetCloseDate,
         'Target close date is required',
         (value) => value.targetCloseDate != null
      ) &&
         Validator.check(
            dto,
            messages.targetCloseDate,
            `Target close date must be a later date`,
            (value) => parse(value.targetCloseDate, 'yyyy-MM-dd', new Date()) > new Date()
         );

      return messages;
   }

   public static validateUpdate(dto: UpdateDealInfoDto): Record<string, IMessage[]> {
      const messages = Validator.createDtoMessagesStructure(dto);

      //Name
      Validator.check(dto, messages.name, 'Name is required', (value) => (value.name?.trim() ?? '') != '') &&
         Validator.check(
            dto,
            messages.name,
            `Name cannot be longer than ${DealValidations.NAME_MAX_LENGTH} character`,
            (value) => value.name.length <= DealValidations.NAME_MAX_LENGTH
         );

      //Seller Name
      Validator.check(
         dto,
         messages.sellerName,
         `Seller Name cannot be longer than ${DealValidations.SELLER_NAME_MAX_LENGTH} characters`,
         (value) => (value.sellerName?.length ?? 0) <= DealValidations.SELLER_NAME_MAX_LENGTH
      );

      //EV Range Low
      Validator.check(dto, messages.evRangeLow, 'Low value is required', (value) => value.evRangeLow != null) &&
         Validator.check(dto, messages.evRangeLow, 'Low value must be greater than 0', (value) => value.evRangeLow > 0);

      //EV Range High
      Validator.check(dto, messages.evRangeHigh, 'Hight value is required', (value) => value.evRangeHigh != null) &&
         Validator.check(
            dto,
            messages.evRangeHigh,
            'High value must be greater than 0',
            (value) => value.evRangeHigh > 0
         ) &&
         Validator.check(
            dto,
            messages.evRangeHigh,
            'High value must be greater than or equal to low value',
            (value) => value.evRangeHigh >= value.evRangeLow
         );

      //Organization Member
      Validator.check(
         dto,
         messages.organizationMemberId,
         'Owner is required',
         (value) => value.organizationMemberId != null
      );

      //Deal Industry
      Validator.check(dto, messages.dealIndustryId, 'Industry is required', (value) => value.dealIndustryId != null) &&
         Validator.check(
            dto,
            messages.dealIndustryId,
            `Industry is not a valid option`,
            (value) => DealIndustries[value.dealIndustryId] != null
         );

      //Deal Priority
      Validator.check(dto, messages.dealPriorityId, 'Priority is required', (value) => value.dealPriorityId != null) &&
         Validator.check(
            dto,
            messages.dealPriorityId,
            `Priority is not a valid option`,
            (value) => DealIndustries[value.dealPriorityId] != null
         );

      //Target Close Date
      Validator.check(
         dto,
         messages.targetCloseDate,
         'Target close date is required',
         (value) => value.targetCloseDate != null
      ) &&
         Validator.check(
            dto,
            messages.targetCloseDate,
            `Target close date must be a later date`,
            (value) => parse(value.targetCloseDate, 'yyyy-MM-dd', new Date()) > new Date()
         );

      return messages;
   }
}
