import { ChangeDetectionStrategy, Component, inject, signal } from '@angular/core';
import { Router } from '@angular/router';

import { firstValueFrom } from 'rxjs';

import { OrganizationApi } from '@meracq/apis';
import { GetUserOrganizationDto, OrganizationCompanyValidator } from '@meracq/common/dtos';
import { MessageTypes } from '@meracq/common/enums';
import { IMessage } from '@meracq/common/interfaces';
import { Validator } from '@meracq/common/utils';
import { UserOrganization } from '@meracq/models';
import { State } from '@meracq/state';

@Component({
   selector: 'meracq-settings',
   standalone: false,
   templateUrl: './settings.page.html',
   styleUrl: './settings.page.less',
   changeDetection: ChangeDetectionStrategy.OnPush
})
export class SettingsPage {
   public readonly organizationName = signal('');
   public readonly organizationUrl = signal('');
   public readonly organizationValidations = signal<Record<string, IMessage[]>>({});
   public readonly loading = signal(false);

   private readonly organizationApi = inject(OrganizationApi);
   private readonly state = inject(State);
   private readonly router = inject(Router);
   public constructor() {
      this.organizationName.set(this.state.activeOrganization.value!.name);
      this.organizationUrl.set(this.state.activeOrganization.value!.url);
   }

   public cleanValidation(key: string): void {
      Validator.cleanSignal(key, this.organizationValidations);
   }

   private async reloadOrganizations(): Promise<void> {
      const response = await firstValueFrom(this.organizationApi.listUserOrganizations());
      if (response.success) {
         const organizations = (response.data as GetUserOrganizationDto[]).map((item) => new UserOrganization(item));
         this.state.userOrganizations.value = organizations;
      }
   }

   public async saveOrganization(): Promise<void> {
      if (this.loading()) {
         return;
      }

      try {
         this.loading.set(true);

         const dto = {
            name: this.organizationName(),
            url: this.organizationUrl()
         };

         const validations = OrganizationCompanyValidator.validateInsertUpdate(dto);
         if (!Validator.isValid(validations)) {
            this.organizationValidations.set(validations);
            return;
         }

         const response = await firstValueFrom(
            this.organizationApi.updateOrganization(this.state.activeOrganization.value.id, dto)
         );
         if (!response.success) {
            this.organizationValidations.set(Validator.responseToMessages(response.messages));
            this.state.siteMessage.value = {
               text: 'Organization could not be updated. Check the validation messages on each field',
               type: MessageTypes.Warning
            };
            return;
         }

         this.state.siteMessage.value = {
            text: 'Organization updated successfully',
            type: MessageTypes.Success
         };

         await this.reloadOrganizations();

         const organization = new UserOrganization(response.data as GetUserOrganizationDto);
         this.state.activeOrganization.value = organization;
         this.router.navigate(['organization', organization.url, 'admin', 'settings']);
      } finally {
         this.loading.set(false);
      }
   }
}
