import { BaseModel, PropObject } from './base.model';
import { OrganizationCompanyRole } from './organization-company-role.model';
import { OrganizationMember } from './organization-member.model';

export class OrganizationCompanyMember extends BaseModel {
   public readonly id: number;
   public readonly organizationMember: OrganizationMember;
   public readonly organizationCompanyRole: OrganizationCompanyRole;
   public readonly isSuspended: boolean;

   public constructor(data?: PropObject) {
      super();
      this.init(data, {
         id: [Number],
         organizationMember: [OrganizationMember],
         organizationCompanyRole: [OrganizationCompanyRole],
         isSuspended: [Boolean]
      });
   }
}
