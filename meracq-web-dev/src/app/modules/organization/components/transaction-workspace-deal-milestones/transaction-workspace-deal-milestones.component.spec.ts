import { ComponentFixture, TestBed } from '@angular/core/testing';

import { TransactionWorkspaceDealMilestonesComponent } from './transaction-workspace-deal-milestones.component';

describe('TransactionWorkspaceDealMilestonesComponent', () => {
   let component: TransactionWorkspaceDealMilestonesComponent;
   let fixture: ComponentFixture<TransactionWorkspaceDealMilestonesComponent>;

   beforeEach(async () => {
      await TestBed.configureTestingModule({
         declarations: [TransactionWorkspaceDealMilestonesComponent]
      }).compileComponents();

      fixture = TestBed.createComponent(TransactionWorkspaceDealMilestonesComponent);
      component = fixture.componentInstance;
      await fixture.whenStable();
   });

   it('should create', () => {
      expect(component).toBeTruthy();
   });
});
