import { TestBed } from '@angular/core/testing';
import { CanActivateFn } from '@angular/router';

import { mainLayoutGuard } from './main-layout-guard';

describe('mainLayoutGuard', () => {
   const executeGuard: CanActivateFn = (...guardParameters) =>
      TestBed.runInInjectionContext(() => mainLayoutGuard(...guardParameters));

   beforeEach(() => {
      TestBed.configureTestingModule({});
   });

   it('should be created', () => {
      expect(executeGuard).toBeTruthy();
   });
});
