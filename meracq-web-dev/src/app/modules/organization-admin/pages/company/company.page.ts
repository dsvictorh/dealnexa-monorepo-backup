import { ChangeDetectionStrategy, Component, effect, inject, OnDestroy, signal } from '@angular/core';
import { ActivatedRoute } from '@angular/router';

import { firstValueFrom, Subject, takeUntil } from 'rxjs';

import { OrganizationCompanyApi } from '@meracq/apis';
import { GetOrganizationCompanyDto } from '@meracq/common/dtos';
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
   private readonly state = inject(State);
   private readonly organizationCompanyApi = inject(OrganizationCompanyApi);
   public constructor() {
      this.organizationId = this.state.activeOrganization.value.id;
      this.unsubscribe = new Subject();

      this.route.paramMap.pipe(takeUntil(this.unsubscribe)).subscribe((params) => {
         this.loadCompany(parseInt(params.get('organizationCompanyId')));
      });

      effect(() => {
         if (this.company() != null) {
            this.state.siteTitle.value = this.company().name;
         }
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

      this.company.set(new OrganizationCompany(response.data as GetOrganizationCompanyDto));
   }
}
