import { Pipe, PipeTransform } from '@angular/core';

import { OrganizationMember } from '@meracq/models';

@Pipe({
   name: 'isMemberOwner',
   standalone: false
})
export class IsMemberOwnerPipe implements PipeTransform {
   public transform(member: OrganizationMember, organizationOwnerId: number): boolean {
      return member.appUser.id == organizationOwnerId;
   }
}
