import { ComponentFixture, TestBed } from '@angular/core/testing';

import { TransactionWorkspaceDealFinancialsComponent } from './transaction-workspace-deal-financials.component';

describe('TransactionWorkspaceDealFinancialsComponent', () => {
   let component: TransactionWorkspaceDealFinancialsComponent;
   let fixture: ComponentFixture<TransactionWorkspaceDealFinancialsComponent>;

   beforeEach(async () => {
      await TestBed.configureTestingModule({
         declarations: [TransactionWorkspaceDealFinancialsComponent]
      }).compileComponents();

      fixture = TestBed.createComponent(TransactionWorkspaceDealFinancialsComponent);
      component = fixture.componentInstance;
      await fixture.whenStable();
   });

   it('should create', () => {
      expect(component).toBeTruthy();
   });
});
