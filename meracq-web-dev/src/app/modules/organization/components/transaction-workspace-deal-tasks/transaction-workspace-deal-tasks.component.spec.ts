import { ComponentFixture, TestBed } from '@angular/core/testing';

import { TransactionWorkspaceDealTasksComponent } from './transaction-workspace-deal-tasks.component';

describe('TransactionWorkspaceDealTasksComponent', () => {
   let component: TransactionWorkspaceDealTasksComponent;
   let fixture: ComponentFixture<TransactionWorkspaceDealTasksComponent>;

   beforeEach(async () => {
      await TestBed.configureTestingModule({
         declarations: [TransactionWorkspaceDealTasksComponent]
      }).compileComponents();

      fixture = TestBed.createComponent(TransactionWorkspaceDealTasksComponent);
      component = fixture.componentInstance;
      await fixture.whenStable();
   });

   it('should create', () => {
      expect(component).toBeTruthy();
   });
});
