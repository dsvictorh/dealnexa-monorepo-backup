import { ComponentFixture, TestBed } from '@angular/core/testing';

import { TransactionWorkspaceDealHeaderComponent } from './transaction-workspace-deal-header.component';

describe('TransactionWorkspaceDealHeaderComponent', () => {
   let component: TransactionWorkspaceDealHeaderComponent;
   let fixture: ComponentFixture<TransactionWorkspaceDealHeaderComponent>;

   beforeEach(async () => {
      await TestBed.configureTestingModule({
         declarations: [TransactionWorkspaceDealHeaderComponent]
      }).compileComponents();

      fixture = TestBed.createComponent(TransactionWorkspaceDealHeaderComponent);
      component = fixture.componentInstance;
      await fixture.whenStable();
   });

   it('should create', () => {
      expect(component).toBeTruthy();
   });
});
