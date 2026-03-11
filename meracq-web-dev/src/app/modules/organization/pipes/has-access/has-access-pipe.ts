import { Pipe, PipeTransform } from '@angular/core';

import { DealPermissions, OrganizationCompanyRoles, OrganizationRoles } from '@meracq/common/enums';
import { DealAccess } from '@meracq/models';

@Pipe({
   name: 'hasAccess',
   standalone: false
})
export class HasAccessPipe implements PipeTransform {
   public transform(
      value: DealAccess,
      options?: {
         role?: OrganizationCompanyRoles;
         permission?: DealPermissions;
      }
   ): boolean {
      const organizationCompanyRole = options?.role ?? OrganizationCompanyRoles.Write;
      const dealPermission = options?.permission ?? DealPermissions.None;

      if (value == null) {
         return false;
      }

      return (
         value.organizationRole.id == OrganizationRoles.Admin ||
         value.isDealOwner ||
         value.organizationCompanyRole.id <= organizationCompanyRole ||
         value.dealPermissions.includes(dealPermission)
      );
   }
}
