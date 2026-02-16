import { ComponentFixture, TestBed } from '@angular/core/testing';

import { PanelControlsComponent } from './panel-controls.component';

describe('PanelControlsComponent', () => {
   let component: PanelControlsComponent;
   let fixture: ComponentFixture<PanelControlsComponent>;

   beforeEach(async () => {
      await TestBed.configureTestingModule({
         declarations: [PanelControlsComponent]
      }).compileComponents();

      fixture = TestBed.createComponent(PanelControlsComponent);
      component = fixture.componentInstance;
      await fixture.whenStable();
   });

   it('should create', () => {
      expect(component).toBeTruthy();
   });
});
