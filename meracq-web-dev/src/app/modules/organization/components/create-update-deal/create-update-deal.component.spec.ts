import { ComponentFixture, TestBed } from '@angular/core/testing';

import { CreateUpdateDealComponent } from './create-update-deal.component';

describe('CreateUpdateDealComponent', () => {
   let component: CreateUpdateDealComponent;
   let fixture: ComponentFixture<CreateUpdateDealComponent>;

   beforeEach(async () => {
      await TestBed.configureTestingModule({
         declarations: [CreateUpdateDealComponent]
      }).compileComponents();

      fixture = TestBed.createComponent(CreateUpdateDealComponent);
      component = fixture.componentInstance;
      await fixture.whenStable();
   });

   it('should create', () => {
      expect(component).toBeTruthy();
   });
});
