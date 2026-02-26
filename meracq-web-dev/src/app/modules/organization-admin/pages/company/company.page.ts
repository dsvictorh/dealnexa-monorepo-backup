import { ChangeDetectionStrategy, Component, inject, OnDestroy, signal } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';

import { firstValueFrom, Subject, takeUntil } from 'rxjs';

import { OrganizationCompanyApi } from '@meracq/apis';
import { GetOrganizationCompanyDto } from '@meracq/common/dtos';
import { MessageTypes } from '@meracq/common/enums';
import { OrganizationCompany } from '@meracq/models';
import { State } from '@meracq/state';

@Component({
   selector: 'meracq-company',
   standalone: false,
   templateUrl: './company.page.html',
   styleUrl: './company.page.less',
   changeDetection: ChangeDetectionStrategy.OnPush
})
export class CompanyPage implements OnDestroy {
   public readonly company = signal<OrganizationCompany>(null);

   public readonly organizationId: number;

   private readonly unsubscribe: Subject<void>;

   private readonly route = inject(ActivatedRoute);
   private readonly router = inject(Router);
   private readonly state = inject(State);
   private readonly organizationCompanyApi = inject(OrganizationCompanyApi);
   public constructor() {
      this.organizationId = this.state.activeOrganization.value.id;
      this.unsubscribe = new Subject();

      this.route.paramMap.pipe(takeUntil(this.unsubscribe)).subscribe((params) => {
         this.loadCompany(parseInt(params.get('organizationCompanyId')));
      });
   }

   public ngOnDestroy(): void {
      this.unsubscribe.next();
      this.unsubscribe.complete();
   }

   public async loadCompany(organizationCompanyId: number): Promise<void> {
      const response = await firstValueFrom(
         this.organizationCompanyApi.getOrganizationCompany(this.organizationId, organizationCompanyId)
      );

      if (!response.success) {
         this.state.siteMessage.value = {
            text: 'Failed to load portfolio company. Returning to company list',
            type: MessageTypes.Danger
         };

         this.router.navigate(['..'], { relativeTo: this.route });
         return;
      }

      const company = new OrganizationCompany(response.data as GetOrganizationCompanyDto);

      this.state.siteTitle.value = company.name;
      this.company.set(company);
   }
}
