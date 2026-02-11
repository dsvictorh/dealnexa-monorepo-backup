import { TestBed } from '@angular/core/testing';
import { CanActivateFn } from '@angular/router';

import { activeOrganizationGuard } from './active-organization-guard';

describe('activeOrganizationGuard', () => {
   const executeGuard: CanActivateFn = (...guardParameters) =>
      TestBed.runInInjectionContext(() => activeOrganizationGuard(...guardParameters));

   beforeEach(() => {
      TestBed.configureTestingModule({});
   });

   it('should be created', () => {
      expect(executeGuard).toBeTruthy();
   });
});
