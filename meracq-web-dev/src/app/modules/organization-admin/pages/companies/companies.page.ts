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
   public readonly company = signal<OrganizationCompany>(null);
   public readonly companySearch = signal('');
   public readonly companyDelete = signal<OrganizationCompany>(null);
   public readonly companyDeleteConfirm = signal('');
   public readonly companyName = signal('');
   public readonly companyValidations = signal<Record<string, IMessage[]>>({});
   public readonly page = signal<Page>(new Page(Pagination.DEFAULT_PAGE));
   public readonly createUpdateCompanyModalOpen = signal(false);
   public readonly deleteCompanyModalOpen = signal(false);
   public readonly loading = signal(false);

   public readonly organizationId: number;

   private readonly state = inject(State);
   private readonly organizationCompanyApi = inject(OrganizationCompanyApi);
   public constructor() {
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
      const company = organizationCompany ?? new OrganizationCompany();

      this.company.set(company);
      this.companyName.set(company.name);

      this.createUpdateCompanyModalOpen.set(true);
   }

   public openDeleteCompanyModal(organizationCompany: OrganizationCompany): void {
      this.companyDelete.set(organizationCompany);
      this.deleteCompanyModalOpen.set(true);
   }

   public handleCreateUpdateCompanyModalClose(): void {
      this.company.set(null);
      this.companyName.set('');
      this.companyValidations.set({});
   }

   public handleDeleteCompanyModalClose(): void {
      this.companyDelete.set(null);
   }

   public async handleCreateUpdateCompanyModalSubmit(): Promise<void> {
      if (this.loading()) {
         return;
      }

      try {
         this.loading.set(true);

         const save = (this.company()?.id == null ? this.createCompany : this.updateCompany).bind(this);
         if (await save()) {
            this.createUpdateCompanyModalOpen.set(false);
            this.searchCompanies();
         }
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

      try {
         this.loading.set(true);

         const response = await firstValueFrom(
            this.organizationCompanyApi.deleteOrganizationCompany(this.organizationId, this.companyDelete().id)
         );

         if (response.success) {
            this.searchCompanies();
            this.deleteCompanyModalOpen.set(false);
            this.state.siteMessage.value = {
               text: 'Company deleted successfully',
               type: MessageTypes.Success
            };
         }
      } finally {
         this.loading.set(false);
      }
   }

   private async createCompany(): Promise<boolean> {
      const data = {
         name: this.companyName()
      };

      const validations = OrganizationCompanyValidator.validateInsertUpdate(data);
      if (!Validator.isValid(validations)) {
         this.companyValidations.set(validations);
         return false;
      }

      const response = await firstValueFrom(
         this.organizationCompanyApi.insertOrganizationCompany(this.state.activeOrganization.value.id, data)
      );

      if (!response.success) {
         this.companyValidations.set(Validator.responseToMessages(response.messages));
         this.state.siteMessage.value = {
            text: 'Company could not be created. Check the validation messages on each field',
            type: MessageTypes.Warning
         };
         return false;
      }

      this.state.siteMessage.value = {
         text: 'Company created successfully',
         type: MessageTypes.Success
      };

      return true;
   }

   private async updateCompany(): Promise<boolean> {
      const data = {
         name: this.companyName()
      };

      const validations = OrganizationCompanyValidator.validateInsertUpdate(data);
      if (!Validator.isValid(validations)) {
         this.companyValidations.set(validations);
         return false;
      }

      const response = await firstValueFrom(
         this.organizationCompanyApi.updateOrganizationCompany(this.organizationId, this.company().id, data)
      );

      if (!response.success) {
         this.companyValidations.set(Validator.responseToMessages(response.messages));
         this.state.siteMessage.value = {
            text: 'Company could not be updated. Check the validation messages on each field',
            type: MessageTypes.Warning
         };
         return false;
      }

      this.state.siteMessage.value = {
         text: 'Company updated successfully',
         type: MessageTypes.Success
      };

      return true;
   }
}
