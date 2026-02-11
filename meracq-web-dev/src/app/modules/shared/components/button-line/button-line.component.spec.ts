import { ComponentFixture, TestBed } from '@angular/core/testing';

import { ButtonLineComponent } from './button-line.component';

describe('ButtonLineComponent', () => {
   let component: ButtonLineComponent;
   let fixture: ComponentFixture<ButtonLineComponent>;

   beforeEach(async () => {
      await TestBed.configureTestingModule({
         declarations: [ButtonLineComponent]
      }).compileComponents();

      fixture = TestBed.createComponent(ButtonLineComponent);
      component = fixture.componentInstance;
      await fixture.whenStable();
   });

   it('should create', () => {
      expect(component).toBeTruthy();
   });
});
