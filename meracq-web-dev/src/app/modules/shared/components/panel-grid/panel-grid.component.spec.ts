import { ComponentFixture, TestBed } from '@angular/core/testing';

import { PanelGridComponent } from './panel-grid.component';

describe('PanelGridComponent', () => {
   let component: PanelGridComponent;
   let fixture: ComponentFixture<PanelGridComponent>;

   beforeEach(async () => {
      await TestBed.configureTestingModule({
         declarations: [PanelGridComponent]
      }).compileComponents();

      fixture = TestBed.createComponent(PanelGridComponent);
      component = fixture.componentInstance;
      await fixture.whenStable();
   });

   it('should create', () => {
      expect(component).toBeTruthy();
   });
});
