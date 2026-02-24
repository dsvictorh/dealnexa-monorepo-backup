import { BaseModel, PropObject } from './base.model';
import { OrganizationTeam } from './organization-team.model';

export class OrganizationCompanyTeam extends BaseModel {
   public readonly id: number;
   public readonly organizationTeam: OrganizationTeam;

   public constructor(data?: PropObject) {
      super();
      this.init(data, {
         id: [Number],
         organizationTeam: [OrganizationTeam]
      });
   }
}
