import { TestBed } from '@angular/core/testing';
import { CanActivateFn } from '@angular/router';

import { organizationRoleGuard } from './organization-role-guard';

describe('organizationRoleGuard', () => {
   const executeGuard: CanActivateFn = (...guardParameters) =>
      TestBed.runInInjectionContext(() => organizationRoleGuard(...guardParameters));

   beforeEach(() => {
      TestBed.configureTestingModule({});
   });

   it('should be created', () => {
      expect(executeGuard).toBeTruthy();
   });
});
