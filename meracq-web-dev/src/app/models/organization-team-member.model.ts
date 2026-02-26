import { BaseModel, PropObject } from './base.model';
import { OrganizationCompanyRole } from './organization-company-role.model';
import { OrganizationMember } from './organization-member.model';
import { OrganizationTeam } from './organization-team.model';

export class OrganizationTeamMember extends BaseModel {
   public readonly id: number;
   public readonly organizationTeam: OrganizationTeam;
   public readonly organizationMember: OrganizationMember;
   public readonly organizationCompanyRole: OrganizationCompanyRole;

   public constructor(data?: PropObject) {
      super();
      this.init(data, {
         id: [Number],
         organizationTeam: [OrganizationTeam],
         organizationMember: [OrganizationMember],
         organizationCompanyRole: [OrganizationCompanyRole]
      });
   }
}
