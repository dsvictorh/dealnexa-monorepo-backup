import { parse } from 'date-fns';

import { DealIndustries } from '@meracq/common/enums';
import { IMessage } from '@meracq/common/interfaces';
import { Validator } from '@meracq/common/utils';

import { InsertDealDto, InsertDealUserDto, UpdateDealFinancialsDto, UpdateDealInfoDto } from './deal.dtos';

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
      Validator.check(dto, messages.evRangeLow, 'EV low value is required', (value) => value.evRangeLow != null) &&
         Validator.check(
            dto,
            messages.evRangeLow,
            'EV low value must be greater than 0',
            (value) => value.evRangeLow > 0
         );

      //EV Range High
      Validator.check(dto, messages.evRangeHigh, 'EV high value is required', (value) => value.evRangeHigh != null) &&
         Validator.check(
            dto,
            messages.evRangeHigh,
            'EV high value must be greater than 0',
            (value) => value.evRangeHigh > 0
         ) &&
         Validator.check(
            dto,
            messages.evRangeHigh,
            'EV high value must be greater than or equal to low value',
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

   public static validateUpdateInfo(dto: UpdateDealInfoDto): Record<string, IMessage[]> {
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
      Validator.check(dto, messages.evRangeLow, 'EV low value is required', (value) => value.evRangeLow != null) &&
         Validator.check(dto, messages.evRangeLow, 'Low value must be greater than 0', (value) => value.evRangeLow > 0);

      //EV Range High
      Validator.check(dto, messages.evRangeHigh, 'EV high value is required', (value) => value.evRangeHigh != null) &&
         Validator.check(
            dto,
            messages.evRangeHigh,
            'EV high value must be greater than 0',
            (value) => value.evRangeHigh > 0
         ) &&
         Validator.check(
            dto,
            messages.evRangeHigh,
            'EV high value must be greater than or equal to low value',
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

   public static validateUpdateFinancials(dto: UpdateDealFinancialsDto): Record<string, IMessage[]> {
      const messages = Validator.createDtoMessagesStructure(dto);
      //EV Range Low
      Validator.check(dto, messages.evRangeLow, 'EV Low value is required', (value) => value.evRangeLow != null) &&
         Validator.check(
            dto,
            messages.evRangeLow,
            'EV Low value must be greater than 0',
            (value) => value.evRangeLow > 0
         );

      //EV Range High
      Validator.check(dto, messages.evRangeHigh, 'EV high value is required', (value) => value.evRangeHigh != null) &&
         Validator.check(
            dto,
            messages.evRangeHigh,
            'EV high value must be greater than 0',
            (value) => value.evRangeHigh > 0
         ) &&
         Validator.check(
            dto,
            messages.evRangeHigh,
            'EV high value must be greater than or equal to EV low value',
            (value) => value.evRangeHigh >= value.evRangeLow
         );

      //Potential EV Range Low
      Validator.check(
         dto,
         messages.potentialEvRangeLow,
         'EV low value must be greater than 0',
         (value) => value.potentialEvRangeLow == null || value.potentialEvRangeLow > 0
      ) &&
         Validator.check(
            dto,
            messages.potentialEvRangeLow,
            'EV low value needs to be set when EV high value is set',
            (value) => value.potentialEvRangeLow == null || value.potentialEvRangeHigh != null
         );

      //Potential EV Range High
      Validator.check(
         dto,
         messages.evRangeHigh,
         'EV high value must be greater than 0',
         (value) => value.potentialEvRangeHigh == null || value.potentialEvRangeHigh > 0
      ) &&
         Validator.check(
            dto,
            messages.potentialEvRangeHigh,
            'EV high value needs to be set when EV low value is set',
            (value) => value.potentialEvRangeHigh == null || value.potentialEvRangeLow != null
         ) &&
         Validator.check(
            dto,
            messages.potentialEvRangeHigh,
            'EV high value must be greater than or equal to EV low value',
            (value) => value.potentialEvRangeHigh >= value.potentialEvRangeLow
         );

      //Estimated Revenue
      Validator.check(
         dto,
         messages.estimatedRevenue,
         'Estimated revenue must be greater than 0',
         (value) => value.estimatedRevenue == null || value.estimatedRevenue > 0
      );

      //Estimated EBITDA
      Validator.check(
         dto,
         messages.estimatedEbitda,
         'Estimated EBITDA must be greater than 0',
         (value) => value.estimatedEbitda == null || value.estimatedEbitda > 0
      );

      return messages;
   }

   public static validateUserInsert(dto: InsertDealUserDto): Record<string, IMessage[]> {
      const messages = Validator.createDtoMessagesStructure(dto);

      //App User
      Validator.check(dto, messages.appUserId, 'User is required', (value) => value.appUserId != null);

      return messages;
   }
}
