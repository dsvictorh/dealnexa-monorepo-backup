import { ChangeDetectionStrategy, Component, inject, OnDestroy, signal } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';

import { firstValueFrom, Subject, takeUntil } from 'rxjs';

import { OrganizationTeamApi } from '@meracq/apis';
import { GetOrganizationTeamDto } from '@meracq/common/dtos';
import { MessageTypes } from '@meracq/common/enums';
import { OrganizationTeam } from '@meracq/models';
import { State } from '@meracq/state';

@Component({
   selector: 'meracq-team-members',
   standalone: false,
   templateUrl: './team-members.page.html',
   styleUrl: './team-members.page.less',
   changeDetection: ChangeDetectionStrategy.OnPush
})
export class TeamMembersPage implements OnDestroy {
   public readonly team = signal<OrganizationTeam>(null);

   public readonly organizationId: number;

   private readonly unsubscribe = new Subject<void>();

   private readonly route = inject(ActivatedRoute);
   private readonly router = inject(Router);
   private readonly state = inject(State);
   private readonly organizationTeamApi = inject(OrganizationTeamApi);
   public constructor() {
      this.organizationId = this.state.activeOrganization.value.id;
      this.unsubscribe = new Subject();

      this.route.paramMap.pipe(takeUntil(this.unsubscribe)).subscribe((params) => {
         this.loadTeam(parseInt(params.get('organizationTeamId')));
      });
   }

   public ngOnDestroy(): void {
      this.unsubscribe.next();
      this.unsubscribe.complete();
   }

   public async loadTeam(organizationTeamId: number): Promise<void> {
      const response = await firstValueFrom(
         this.organizationTeamApi.getOrganizationTeam(this.organizationId, organizationTeamId)
      );

      if (!response.success) {
         this.state.siteMessage.value = {
            text: 'Failed to load team members. Returning to teams list',
            type: MessageTypes.Danger
         };

         this.router.navigate(['..', { relativeTo: this.route }]);
         return;
      }

      const team = new OrganizationTeam(response.data as GetOrganizationTeamDto);

      this.state.siteTitle.value = team.name;
      this.team.set(team);
   }
}
