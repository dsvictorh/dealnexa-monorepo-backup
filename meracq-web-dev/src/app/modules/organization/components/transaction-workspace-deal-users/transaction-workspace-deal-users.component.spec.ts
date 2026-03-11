import { ComponentFixture, TestBed } from '@angular/core/testing';

import { TransactionWorkspaceDealUsersComponent } from './transaction-workspace-deal-users.component';

describe('TransactionWorkspaceDealUsersComponent', () => {
   let component: TransactionWorkspaceDealUsersComponent;
   let fixture: ComponentFixture<TransactionWorkspaceDealUsersComponent>;

   beforeEach(async () => {
      await TestBed.configureTestingModule({
         declarations: [TransactionWorkspaceDealUsersComponent]
      }).compileComponents();

      fixture = TestBed.createComponent(TransactionWorkspaceDealUsersComponent);
      component = fixture.componentInstance;
      await fixture.whenStable();
   });

   it('should create', () => {
      expect(component).toBeTruthy();
   });
});
