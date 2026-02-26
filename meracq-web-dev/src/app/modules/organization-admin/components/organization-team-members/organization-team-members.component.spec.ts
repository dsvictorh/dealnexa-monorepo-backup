import { ComponentFixture, TestBed } from '@angular/core/testing';

import { OrganizationTeamMembersComponent } from './organization-team-members.component';

describe('OrganizationTeamMembersComponent', () => {
   let component: OrganizationTeamMembersComponent;
   let fixture: ComponentFixture<OrganizationTeamMembersComponent>;

   beforeEach(async () => {
      await TestBed.configureTestingModule({
         declarations: [OrganizationTeamMembersComponent]
      }).compileComponents();

      fixture = TestBed.createComponent(OrganizationTeamMembersComponent);
      component = fixture.componentInstance;
      await fixture.whenStable();
   });

   it('should create', () => {
      expect(component).toBeTruthy();
   });
});
