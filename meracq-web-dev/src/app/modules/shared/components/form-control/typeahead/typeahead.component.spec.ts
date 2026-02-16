import { ComponentFixture, TestBed } from '@angular/core/testing';

import { TypeaheadComponent } from './typeahead.component';

describe('TypeaheadComponent', () => {
   let component: TypeaheadComponent;
   let fixture: ComponentFixture<TypeaheadComponent>;

   beforeEach(async () => {
      await TestBed.configureTestingModule({
         declarations: [TypeaheadComponent]
      }).compileComponents();

      fixture = TestBed.createComponent(TypeaheadComponent);
      component = fixture.componentInstance;
      await fixture.whenStable();
   });

   it('should create', () => {
      expect(component).toBeTruthy();
   });
});
