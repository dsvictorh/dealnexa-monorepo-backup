import { ComponentFixture, TestBed } from '@angular/core/testing';

import { CompanyTeamsComponent } from './company-teams.component';

describe('CompanyTeamsComponent', () => {
   let component: CompanyTeamsComponent;
   let fixture: ComponentFixture<CompanyTeamsComponent>;

   beforeEach(async () => {
      await TestBed.configureTestingModule({
         declarations: [CompanyTeamsComponent]
      }).compileComponents();

      fixture = TestBed.createComponent(CompanyTeamsComponent);
      component = fixture.componentInstance;
      await fixture.whenStable();
   });

   it('should create', () => {
      expect(component).toBeTruthy();
   });
});
