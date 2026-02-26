import { ChangeDetectionStrategy, Component, inject, OnInit, signal } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';

import { firstValueFrom } from 'rxjs';

import { DealApi, OrganizationCompanyApi, OrganizationMemberApi } from '@meracq/apis';
import {
   GetOrganizationCompanyDto,
   GetOrganizationMemberDto,
   GetPaginatedDto,
   GetUserDealDto
} from '@meracq/common/dtos';
import { DealValidator } from '@meracq/common/dtos/monolith/deal/deal.validators';
import {
   DealIndustries,
   dealIndustryOptions,
   DealPriorities,
   dealPriorityColors,
   dealPriorityOptions,
   dealProgressColors,
   DealProgresses,
   DealStatusses,
   MessageTypes
} from '@meracq/common/enums';
import { IMessage, Option } from '@meracq/common/interfaces';
import { Validator } from '@meracq/common/utils';
import { Deal, OrganizationCompany, OrganizationMember } from '@meracq/models';
import { State } from '@meracq/state';

@Component({
   selector: 'meracq-transaction-worskpace',
   standalone: false,
   templateUrl: './transaction-worskpace.page.html',
   styleUrl: './transaction-worskpace.page.less',
   changeDetection: ChangeDetectionStrategy.OnPush
})
export class TransactionWorskpacePage implements OnInit {
   public readonly deals = signal<Deal[]>([]);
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
   public readonly createDealModalOpen = signal(false);
   public readonly loading = signal(false);

   public readonly organizationId: number;
   public readonly dealPriorityOptions = dealPriorityOptions;
   public readonly dealPriorityColors = dealPriorityColors;
   public readonly dealProgressColors = dealProgressColors;
   public readonly DealProgresses = DealProgresses;
   public readonly DealPriorities = DealPriorities;

   private readonly route = inject(ActivatedRoute);
   private readonly router = inject(Router);
   private readonly state = inject(State);
   private readonly dealApi = inject(DealApi);
   private readonly organizationMemberApi = inject(OrganizationMemberApi);
   private readonly organizationCompanyApi = inject(OrganizationCompanyApi);
   public constructor() {
      this.organizationId = this.state.activeOrganization.value.id;
   }

   public ngOnInit(): void {
      this.loadDeals();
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

   public goToDeal(deal: Deal): void {
      this.router.navigate([deal.id], { relativeTo: this.route });
   }

   public async handleCreateDealModalSubmit(): Promise<void> {
      if (this.loading()) {
         return;
      }

      try {
         this.loading.set(true);
         const data = {
            name: this.dealName(),
            sellerName: this.dealSellerName(),
            evRangeLow: this.dealEvRangeLow(),
            evRangeHigh: this.dealEvRangeHigh(),
            targetCloseDate: this.dealTargetCloseDate().toDateOnlyDto(),
            organizationMemberId: this.dealOrganizationMember()?.id,
            organizationCompanyId: this.dealOrganizationCompany()?.id,
            dealIndustryId: this.dealIndustry()?.value,
            dealPriorityId: this.dealPriorityId()
         };

         const validations = DealValidator.validateInsertUpdate(data);
         if (!Validator.isValid(validations)) {
            this.dealValidations.set(validations);
            return;
         }

         const response = await firstValueFrom(this.dealApi.insertDeal(this.organizationId, data));

         if (!response.success) {
            this.dealValidations.set(Validator.responseToMessages(response.messages));
            this.state.siteMessage.value = {
               text: 'Deal could not be added. Check the validation messages on each field',
               type: MessageTypes.Warning
            };
            return;
         }

         this.state.siteMessage.value = {
            text: 'Deal added successfully',
            type: MessageTypes.Success
         };

         const deal = new Deal(response.data as GetUserDealDto);

         this.createDealModalOpen.set(false);
         this.goToDeal(deal);
      } finally {
         this.loading.set(false);
      }
   }

   public cleanValidation(key: string): void {
      Validator.cleanSignal(key, this.dealValidations);
   }

   private async loadDeals(): Promise<void> {
      try {
         this.loading.set(true);

         const response = await firstValueFrom(
            this.dealApi.listUserDeals(this.organizationId, {
               dealStatusId: [DealStatusses.Active, DealStatusses.Discontinued]
            })
         );

         const deals = (response.data as GetUserDealDto[]).map((item) => new Deal(item));
         this.deals.set(deals);
      } finally {
         this.loading.set(false);
      }
   }
}
