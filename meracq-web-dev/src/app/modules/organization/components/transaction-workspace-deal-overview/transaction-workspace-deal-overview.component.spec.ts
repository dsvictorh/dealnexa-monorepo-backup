import { ComponentFixture, TestBed } from '@angular/core/testing';

import { TransactionWorkspaceDealOverviewComponent } from './transaction-workspace-deal-overview.component';

describe('TransactionWorkspaceDealOverviewComponent', () => {
   let component: TransactionWorkspaceDealOverviewComponent;
   let fixture: ComponentFixture<TransactionWorkspaceDealOverviewComponent>;

   beforeEach(async () => {
      await TestBed.configureTestingModule({
         declarations: [TransactionWorkspaceDealOverviewComponent]
      }).compileComponents();

      fixture = TestBed.createComponent(TransactionWorkspaceDealOverviewComponent);
      component = fixture.componentInstance;
      await fixture.whenStable();
   });

   it('should create', () => {
      expect(component).toBeTruthy();
   });
});
