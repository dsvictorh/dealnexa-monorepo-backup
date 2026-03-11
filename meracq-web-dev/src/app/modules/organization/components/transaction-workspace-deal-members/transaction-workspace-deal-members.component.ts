import { ChangeDetectionStrategy, Component, effect, inject, input, signal, untracked } from '@angular/core';

import { firstValueFrom } from 'rxjs';

import { DealApi } from '@meracq/apis';
import { Pagination } from '@meracq/common/constants';
import { GetDealOrganizationMemberDto, GetPaginatedDto } from '@meracq/common/dtos';
import {
   DealPermissions,
   organizationCompanyRoleLabels,
   OrganizationCompanyRoles,
   OrganizationRoles
} from '@meracq/common/enums';
import { IMessage } from '@meracq/common/interfaces';
import { Deal, DealAccess, DealOrganizationMember, Page } from '@meracq/models';
import { State } from '@meracq/state';

@Component({
   selector: 'meracq-transaction-workspace-deal-members',
   standalone: false,
   templateUrl: './transaction-workspace-deal-members.component.html',
   styleUrl: './transaction-workspace-deal-members.component.less',
   changeDetection: ChangeDetectionStrategy.OnPush
})
export class TransactionWorkspaceDealMembersComponent {
   public readonly deal = input.required<Deal>();
   public readonly dealAccess = input.required<DealAccess>();
   public readonly memberValidations = signal<Record<string, IMessage[]>>({});
   public readonly members = signal<DealOrganizationMember[]>([]);
   public readonly loading = signal(false);
   public readonly memberSearch = signal('');
   public readonly page = signal<Page>(new Page(Pagination.DEFAULT_PAGE));

   public readonly organizationCompanyRoleLabels = organizationCompanyRoleLabels;
   public readonly OrganizationRoles = OrganizationRoles;
   public readonly DealPermissions = DealPermissions;
   public readonly OrganizationCompanyRoles = OrganizationCompanyRoles;

   private readonly organizationId: number;

   private readonly dealApi = inject(DealApi);
   private readonly state = inject(State);
   public constructor() {
      this.organizationId = this.state.activeOrganization.value.id;

      effect(() => {
         const deal = this.deal();
         if (deal == null) {
            return;
         }

         this.searchDealMembers();
      });
   }

   public async searchDealMembers(): Promise<void> {
      try {
         this.loading.set(true);

         const page = untracked(this.page);
         const search = untracked(this.memberSearch);

         const response = await firstValueFrom(
            this.dealApi.listPaginatedWorkspaceDealOrganizationMembers(this.organizationId, this.deal().id, {
               search,
               page: page.current,
               size: page.size
            })
         );

         if (response.success) {
            const paginatedResult = response.data as GetPaginatedDto<GetDealOrganizationMemberDto>;
            this.members.set(paginatedResult.items.map((item) => new DealOrganizationMember(item)));
            this.page.set(new Page(paginatedResult.page));
         }
      } finally {
         this.loading.set(false);
      }
   }

   public handlePageChange(page: Page): void {
      this.page.set(page);
      void this.searchDealMembers();
   }
}
