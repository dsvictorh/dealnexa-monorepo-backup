import { ChangeDetectionStrategy, Component, inject, OnInit, signal, untracked } from '@angular/core';

import { firstValueFrom } from 'rxjs';

import { OrganizationCompanyApi } from '@meracq/apis';
import { Pagination } from '@meracq/common/constants';
import { GetOrganizationCompanyDto, GetPaginatedDto, OrganizationCompanyValidator } from '@meracq/common/dtos';
import { MessageTypes } from '@meracq/common/enums';
import { IMessage } from '@meracq/common/interfaces';
import { Validator } from '@meracq/common/utils';
import { OrganizationCompany, Page } from '@meracq/models';
import { State } from '@meracq/state';

@Component({
   selector: 'meracq-companies',
   standalone: false,
   templateUrl: './companies.page.html',
   styleUrl: './companies.page.less',
   changeDetection: ChangeDetectionStrategy.OnPush
})
export class CompaniesPage implements OnInit {
   public readonly companies = signal<OrganizationCompany[]>([]);
   public readonly companySearch = signal('');
   public readonly companyDelete = signal<OrganizationCompany>(null);
   public readonly companyDeleteConfirm = signal('');
   public readonly companyId = signal<number>(null);
   public readonly companyName = signal('');
   public readonly companyValidations = signal<Record<string, IMessage[]>>({});
   public readonly page = signal<Page>(new Page(Pagination.DEFAULT_PAGE));
   public readonly createUpdateCompanyModalOpen = signal(false);
   public readonly deleteCompanyModalOpen = signal(false);
   public readonly loading = signal(false);

   public readonly deleteMessage: IMessage;

   private readonly organizationId: number;

   private readonly state = inject(State);
   private readonly organizationCompanyApi = inject(OrganizationCompanyApi);
   public constructor() {
      this.deleteMessage = {
         text: 'Performing this action will archive all deals belonging to the company. All stakeholders and members will lose access to any deal belonging to it',
         type: MessageTypes.Warning
      };

      this.organizationId = this.state.activeOrganization.value.id;
   }

   public ngOnInit(): void {
      this.searchCompanies();
   }

   public async searchCompanies(): Promise<void> {
      try {
         this.loading.set(true);

         const search = untracked(this.companySearch);
         const page = untracked(this.page);
         const response = await firstValueFrom(
            this.organizationCompanyApi.listOrganizationCompanies(this.organizationId, {
               search,
               page: page.current,
               size: page.size
            })
         );

         if (response.success) {
            const paginatedResult = response.data as GetPaginatedDto<GetOrganizationCompanyDto>;
            this.companies.set(paginatedResult.items.map((item) => new OrganizationCompany(item)));
            this.page.set(new Page(paginatedResult.page));
         }
      } finally {
         this.loading.set(false);
      }
   }

   public handlePageChange(page: Page): void {
      this.page.set(page);
      this.searchCompanies();
   }

   public openCreateUpdateCompanyModal(organizationCompany?: OrganizationCompany): void {
      this.createUpdateCompanyModalOpen.set(true);

      if (organizationCompany == null) {
         return;
      }

      this.companyId.set(organizationCompany.id);
      this.companyName.set(organizationCompany.name);
   }

   public openDeleteCompanyModal(organizationCompany: OrganizationCompany): void {
      this.companyDelete.set(organizationCompany);
      this.deleteCompanyModalOpen.set(true);
   }

   public handleCreateUpdateCompanyModalClose(): void {
      this.companyId.set(null);
      this.companyName.set('');
      this.companyValidations.set({});
   }

   public handleDeleteCompanyModalClose(): void {
      this.companyDeleteConfirm.set('');
      this.companyDelete.set(null);
   }

   public async handleCreateUpdateCompanyModalSubmit(): Promise<void> {
      if (this.loading()) {
         return;
      }

      try {
         this.loading.set(true);

         const isNew = this.companyId() == null;
         const data = {
            name: this.companyName()
         };

         const validations = OrganizationCompanyValidator.validateInsertUpdate(data);
         if (!Validator.isValid(validations)) {
            this.companyValidations.set(validations);
            return;
         }

         const response = await firstValueFrom(
            isNew
               ? this.organizationCompanyApi.insertOrganizationCompany(this.organizationId, data)
               : this.organizationCompanyApi.updateOrganizationCompany(this.organizationId, this.companyId(), data)
         );

         if (!response.success) {
            this.companyValidations.set(Validator.responseToMessages(response.messages));
            this.state.siteMessage.value = {
               text: `Company could not be ${isNew ? 'created' : 'updated'}. Check the validation messages on each field`,
               type: MessageTypes.Warning
            };
            return;
         }

         this.searchCompanies();
         this.createUpdateCompanyModalOpen.set(false);
         this.state.siteMessage.value = {
            text: `Company ${isNew ? 'created' : 'updated'} successfully`,
            type: MessageTypes.Success
         };
      } finally {
         this.loading.set(false);
      }
   }

   public cleanValidation(key: string): void {
      Validator.cleanSignal(key, this.companyValidations);
   }

   public async deleteCompany(): Promise<void> {
      if (this.loading() || this.companyDelete() == null) {
         return;
      }

      //TODO: cancel all subscription payments through a background worker in the payment  microservice for all deals in this company.
      try {
         this.loading.set(true);

         await firstValueFrom(
            this.organizationCompanyApi.deleteOrganizationCompany(this.organizationId, this.companyDelete().id)
         );

         this.searchCompanies();
         this.deleteCompanyModalOpen.set(false);
         this.state.siteMessage.value = {
            text: 'Company deleted successfully',
            type: MessageTypes.Success
         };
      } finally {
         this.loading.set(false);
      }
   }
}
