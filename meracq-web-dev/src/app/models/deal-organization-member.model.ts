import { AppUser } from './app-user.model';
import { PropObject } from './base.model';
import { OrganizationCompanyRole } from './organization-company-role.model';
import { OrganizationRole } from './organization-role.model';
import { OrganizationTeam } from './organization-team.model';

export class DealOrganizationMember extends AppUser {
   public readonly organizationRole: OrganizationRole;
   public readonly organizationCompanyRole: OrganizationCompanyRole;
   public readonly organizationTeam?: OrganizationTeam;

   public constructor(data?: PropObject) {
      super(data);
      this.init(data, {
         organizationRole: [OrganizationRole],
         organizationCompanyRole: [OrganizationCompanyRole],
         organizationTeam: [OrganizationTeam]
      });
   }
}
