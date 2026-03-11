import { ComponentFixture, TestBed } from '@angular/core/testing';

import { TransactionWorkspaceDealMembersComponent } from './transaction-workspace-deal-members.component';

describe('TransactionWorkspaceDealMembersComponent', () => {
   let component: TransactionWorkspaceDealMembersComponent;
   let fixture: ComponentFixture<TransactionWorkspaceDealMembersComponent>;

   beforeEach(async () => {
      await TestBed.configureTestingModule({
         declarations: [TransactionWorkspaceDealMembersComponent]
      }).compileComponents();

      fixture = TestBed.createComponent(TransactionWorkspaceDealMembersComponent);
      component = fixture.componentInstance;
      await fixture.whenStable();
   });

   it('should create', () => {
      expect(component).toBeTruthy();
   });
});
