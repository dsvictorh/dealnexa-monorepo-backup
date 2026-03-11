import { ChangeDetectionStrategy, Component, effect, inject, input, output, signal } from '@angular/core';

import { firstValueFrom } from 'rxjs';

import { DealApi, OrganizationCompanyApi, OrganizationMemberApi } from '@meracq/apis';
import { GetDealDto, GetOrganizationCompanyDto, GetOrganizationMemberDto, GetPaginatedDto } from '@meracq/common/dtos';
import { DealValidator } from '@meracq/common/dtos/monolith/deal/deal.validators';
import {
   DealIndustries,
   dealIndustryOptions,
   DealPriorities,
   dealPriorityColors,
   dealPriorityOptions,
   dealProgressColors,
   DealProgresses,
   MessageTypes
} from '@meracq/common/enums';
import { IMessage, Option } from '@meracq/common/interfaces';
import { Validator } from '@meracq/common/utils';
import { Deal, OrganizationCompany, OrganizationMember } from '@meracq/models';
import { State } from '@meracq/state';

@Component({
   selector: 'meracq-create-update-deal',
   standalone: false,
   templateUrl: './create-update-deal.component.html',
   styleUrl: './create-update-deal.component.less',
   changeDetection: ChangeDetectionStrategy.OnPush
})
export class CreateUpdateDealComponent {
   public readonly open = input.required<boolean>();
   public readonly deal = input<Deal>(null);
   public readonly openChange = output<boolean>();
   public readonly dealChange = output<Deal>();

   public readonly dealName = signal('');
   public readonly dealSellerName = signal('');
   public readonly dealEvRangeLow = signal<number>(null);
   public readonly dealEvRangeHigh = signal<number>(null);
   public readonly dealTargetCloseDate = signal<Date>(null);
   public readonly dealOrganizationMember = signal<OrganizationMember>(null);
   public readonly dealOrganizationCompany = signal<OrganizationCompany>(null);
   public readonly dealIndustry = signal<Option<DealIndustries>>(null);
   public readonly dealPriorityId = signal<DealPriorities>(DealPriorities.P1);
   public readonly dealValidations = signal<Record<string, IMessage[]>>({});
   public readonly loading = signal(false);

   public readonly dealPriorityOptions = dealPriorityOptions;
   public readonly dealPriorityColors = dealPriorityColors;
   public readonly dealProgressColors = dealProgressColors;
   public readonly DealProgresses = DealProgresses;
   public readonly DealPriorities = DealPriorities;

   private readonly organizationId: number;

   private readonly state = inject(State);
   private readonly dealApi = inject(DealApi);
   private readonly organizationMemberApi = inject(OrganizationMemberApi);
   private readonly organizationCompanyApi = inject(OrganizationCompanyApi);
   public constructor() {
      this.organizationId = this.state.activeOrganization.value.id;

      effect(() => {
         const deal = this.deal();
         if (!this.open() || deal == null) {
            return;
         }

         this.dealName.set(deal.name);
         this.dealSellerName.set(deal.sellerName);
         this.dealEvRangeLow.set(deal.evRangeLow);
         this.dealEvRangeHigh.set(deal.evRangeHigh);
         this.dealTargetCloseDate.set(deal.targetCloseDate);
         this.dealOrganizationMember.set(deal.organizationMember);
         this.dealOrganizationCompany.set(deal.organizationCompany);
         this.dealIndustry.set(dealIndustryOptions[deal.dealIndustry.id - 1]);
         this.dealPriorityId.set(deal.dealPriority.id);
      });
   }

   public async searchOrganizationMembers(search: string): Promise<OrganizationMember[]> {
      const response = await firstValueFrom(
         this.organizationMemberApi.listOrganizationMembers(this.organizationId, {
            search,
            isSuspended: false
         })
      );

      const paginatedResult = response.data as GetPaginatedDto<GetOrganizationMemberDto>;
      return paginatedResult.items.map((item) => new OrganizationMember(item));
   }

   public async searchOrganizationCompanies(search: string): Promise<OrganizationCompany[]> {
      const response = await firstValueFrom(
         this.organizationCompanyApi.listOrganizationCompanies(this.organizationId, {
            search
         })
      );

      const paginatedResult = response.data as GetPaginatedDto<GetOrganizationCompanyDto>;
      return paginatedResult.items.map((item) => new OrganizationCompany(item));
   }

   public async searchDealIndustries(search: string): Promise<Option<DealIndustries>[]> {
      return dealIndustryOptions.filter((item) => item.label.toLowerCase().includes(search.toLowerCase()));
   }

   public handleCreateUpdateTaskModalClose(): void {
      this.dealName.set('');
      this.dealSellerName.set('');
      this.dealEvRangeLow.set(null);
      this.dealEvRangeHigh.set(null);
      this.dealTargetCloseDate.set(null);
      this.dealOrganizationMember.set(null);
      this.dealOrganizationCompany.set(null);
      this.dealIndustry.set(null);
      this.dealPriorityId.set(DealPriorities.P1);
      this.dealValidations.set({});
   }

   public async handleCreateDealModalSubmit(): Promise<void> {
      if (this.loading()) {
         return;
      }

      try {
         this.loading.set(true);
         const save = (this.deal()?.id == null ? this.createDeal : this.updateDeal).bind(this);
         const data = await save();
         if (data != null) {
            const deal = new Deal(data);

            this.openChange.emit(false);
            this.dealChange.emit(deal);
         }
      } finally {
         this.loading.set(false);
      }
   }

   public cleanValidation(key: string): void {
      Validator.cleanSignal(key, this.dealValidations);
   }

   private async createDeal(): Promise<GetDealDto> {
      const data = {
         name: this.dealName(),
         sellerName: this.dealSellerName(),
         evRangeLow: this.dealEvRangeLow(),
         evRangeHigh: this.dealEvRangeHigh(),
         targetCloseDate: this.dealTargetCloseDate()?.toDateOnlyDto(),
         organizationMemberId: this.dealOrganizationMember()?.id,
         organizationCompanyId: this.dealOrganizationCompany()?.id,
         dealIndustryId: this.dealIndustry()?.value,
         dealPriorityId: this.dealPriorityId()
      };

      const validations = DealValidator.validateInsert(data);
      if (!Validator.isValid(validations)) {
         this.dealValidations.set(validations);
         return null;
      }

      const response = await firstValueFrom(this.dealApi.insertDeal(this.organizationId, data));

      if (!response.success) {
         this.dealValidations.set(Validator.responseToMessages(response.messages));
         this.state.siteMessage.value = {
            text: 'Deal could not be created. Check the validation messages on each field',
            type: MessageTypes.Warning
         };
         return null;
      }

      this.state.siteMessage.value = {
         text: 'Deal created successfully',
         type: MessageTypes.Success
      };

      return response.data as GetDealDto;
   }

   private async updateDeal(): Promise<GetDealDto> {
      const data = {
         name: this.dealName(),
         sellerName: this.dealSellerName(),
         evRangeLow: this.dealEvRangeLow(),
         evRangeHigh: this.dealEvRangeHigh(),
         targetCloseDate: this.dealTargetCloseDate()?.toDateOnlyDto(),
         organizationMemberId: this.dealOrganizationMember()?.id,
         dealIndustryId: this.dealIndustry()?.value,
         dealPriorityId: this.dealPriorityId()
      };

      const validations = DealValidator.validateUpdateInfo(data);
      if (!Validator.isValid(validations)) {
         this.dealValidations.set(validations);
         return null;
      }

      const response = await firstValueFrom(this.dealApi.updateDealInfo(this.organizationId, this.deal().id, data));

      if (!response.success) {
         this.dealValidations.set(Validator.responseToMessages(response.messages));
         this.state.siteMessage.value = {
            text: 'Deal could not be updated. Check the validation messages on each field',
            type: MessageTypes.Warning
         };
         return null;
      }

      this.state.siteMessage.value = {
         text: 'Deal updated successfully',
         type: MessageTypes.Success
      };

      return response.data as GetDealDto;
   }
}
