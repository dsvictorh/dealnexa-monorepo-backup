import { BaseModel, PropObject } from './base.model';
import { OrganizationCompanyRole } from './organization-company-role.model';
import { OrganizationRole } from './organization-role.model';

export class DealAccess extends BaseModel {
   public readonly organizationRole?: OrganizationRole;
   public readonly organizationCompanyRole?: OrganizationCompanyRole;
   public readonly dealPermissions: number[];

   public constructor(data?: PropObject) {
      super();
      this.init(data, {
         organizationRole: [OrganizationRole],
         organizationCompanyRole: [OrganizationCompanyRole],
         dealPermissions: [Number, { isArray: true }]
      });
   }
}
