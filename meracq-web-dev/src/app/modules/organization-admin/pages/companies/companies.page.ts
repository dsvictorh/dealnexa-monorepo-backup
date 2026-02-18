import { ChangeDetectionStrategy, Component, inject, OnInit, signal } from '@angular/core';

import { firstValueFrom } from 'rxjs';

import { CompanyApi } from '@meracq/apis';
import { Pagination } from '@meracq/common/constants';
import { GetCompanyDto, GetPaginatedDto, InsertUpdateCompanyDtoValidator } from '@meracq/common/dtos';
import { MessageTypes } from '@meracq/common/enums';
import { IMessage } from '@meracq/common/interfaces';
import { Validator } from '@meracq/common/utils';
import { Company, Page } from '@meracq/models';
import { State } from '@meracq/state';

@Component({
   selector: 'meracq-companies',
   standalone: false,
   templateUrl: './companies.page.html',
   styleUrl: './companies.page.less',
   changeDetection: ChangeDetectionStrategy.OnPush
})
export class CompaniesPage implements OnInit {
   public readonly companies = signal<Company[]>([]);
   public readonly company = signal<Company>(null);
   public readonly companySearch = signal('');
   public readonly companyDelete = signal<Company>(null);
   public readonly companyDeleteConfirm = signal('');
   public readonly companyName = signal('');
   public readonly companyUrl = signal('');
   public readonly companyValidations = signal<Record<string, IMessage[]>>({});
   public readonly page = signal<Page>(new Page(Pagination.DEFAULT_PAGE));
   public readonly createUpdateCompanyModalOpen = signal(false);
   public readonly deleteCompanyModalOpen = signal(false);
   public readonly loading = signal(false);

   public readonly organizationId: number;

   private readonly state = inject(State);
   private readonly organizationCompanyApi = inject(CompanyApi);
   public constructor() {
      this.organizationId = this.state.activeOrganization.value.id;
   }

   public ngOnInit(): void {
      this.searchCompanies();
   }

   public async searchCompanies(): Promise<void> {
      try {
         this.loading.set(true);
         const response = await firstValueFrom(
            this.organizationCompanyApi.listCompanies(this.organizationId, {
               search: this.companySearch(),
               page: this.page().current,
               size: this.page().size
            })
         );

         if (response.success) {
            const paginatedResult = response.data as GetPaginatedDto<GetCompanyDto>;
            this.companies.set(paginatedResult.items.map((item) => new Company(item)));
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

   public openCreateUpdateCompanyModal(organizationCompany?: Company): void {
      const company = organizationCompany ?? new Company();

      this.company.set(company);
      this.companyName.set(company.name);
      this.companyUrl.set(company.url);

      this.createUpdateCompanyModalOpen.set(true);
   }

   public openDeleteCompanyModal(organizationCompany: Company): void {
      this.companyDelete.set(organizationCompany);
      this.deleteCompanyModalOpen.set(true);
   }

   public handleCreateUpdateCompanyModalClose(): void {
      this.company.set(null);
      this.companyName.set('');
      this.companyUrl.set('');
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

         const response = await firstValueFrom(this.organizationCompanyApi.deleteCompany(this.companyDelete().id));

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
         name: this.companyName(),
         url: this.companyUrl()
      };

      const validations = InsertUpdateCompanyDtoValidator.validate(data);
      if (!Validator.isValid(validations)) {
         this.companyValidations.set(validations);
         return false;
      }

      const response = await firstValueFrom(
         this.organizationCompanyApi.insertCompany(this.state.activeOrganization.value.id, data)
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
         name: this.companyName(),
         url: this.companyUrl()
      };

      const validations = InsertUpdateCompanyDtoValidator.validate(data);
      if (!Validator.isValid(validations)) {
         this.companyValidations.set(validations);
         return false;
      }

      const response = await firstValueFrom(this.organizationCompanyApi.updateCompany(this.company().id, data));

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
