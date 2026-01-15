import { ChangeDetectionStrategy, Component, inject } from '@angular/core';
import { ActivatedRoute } from '@angular/router';

@Component({
   selector: 'meracq-error',
   standalone: false,
   templateUrl: './error.component.html',
   styleUrl: './error.component.less',
   changeDetection: ChangeDetectionStrategy.OnPush
})
export class ErrorComponent {
   public code?: string;
   public title?: string;
   public description?: string;

   private readonly route = inject(ActivatedRoute);

   public constructor() {
      this.route.data.subscribe((data) => {
         this.code = data.code;
         this.title = data.title;
      });
   }
}
