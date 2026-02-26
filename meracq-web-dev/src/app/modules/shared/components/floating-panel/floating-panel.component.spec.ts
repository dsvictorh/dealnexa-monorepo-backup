import { ComponentFixture, TestBed } from '@angular/core/testing';

import { FloatingPanelComponent } from './floating-panel.component';

describe('FloatingMenuComponent', () => {
   let component: FloatingPanelComponent;
   let fixture: ComponentFixture<FloatingPanelComponent>;

   beforeEach(async () => {
      await TestBed.configureTestingModule({
         declarations: [FloatingPanelComponent]
      }).compileComponents();

      fixture = TestBed.createComponent(FloatingPanelComponent);
      component = fixture.componentInstance;
      await fixture.whenStable();
   });

   it('should create', () => {
      expect(component).toBeTruthy();
   });
});
