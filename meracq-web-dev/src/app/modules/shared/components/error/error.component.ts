import { ChangeDetectionStrategy, Component, inject, signal } from '@angular/core';
import { ActivatedRoute } from '@angular/router';

@Component({
   selector: 'meracq-error',
   standalone: false,
   templateUrl: './error.component.html',
   styleUrl: './error.component.less',
   changeDetection: ChangeDetectionStrategy.OnPush
})
export class ErrorComponent {
   public readonly code = signal('');
   public readonly title = signal('');
   public readonly description = signal('');

   private readonly route = inject(ActivatedRoute);
   public constructor() {
      this.route.data.subscribe((data) => {
         this.code.set(data.code);
         this.title.set(data.title);
         this.description.set(data.description);
      });
   }
}
