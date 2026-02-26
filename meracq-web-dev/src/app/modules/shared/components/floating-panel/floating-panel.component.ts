import { ChangeDetectionStrategy, Component, inject, input, OnDestroy, output } from '@angular/core';

import { Subject, takeUntil } from 'rxjs';

import { State } from '@meracq/state';

@Component({
   selector: 'meracq-floating-panel',
   standalone: false,
   templateUrl: './floating-panel.component.html',
   styleUrl: './floating-panel.component.less',
   changeDetection: ChangeDetectionStrategy.OnPush,
   host: {
      '[class.active]': 'this.active()',
      '[attr.data-global-click]': 'this.globalClickId()'
   }
})
export class FloatingPanelComponent implements OnDestroy {
   public readonly active = input.required<boolean>();
   public readonly globalClickId = input.required<string>();
   public readonly activeChange = output<boolean>();

   private readonly unsubscribe: Subject<void>;

   private readonly state = inject(State);
   public constructor() {
      this.unsubscribe = new Subject();
      this.state.globalClickAttribute.pipe(takeUntil(this.unsubscribe)).subscribe((value) => {
         if (value != this.globalClickId()) {
            this.activeChange.emit(false);
         }
      });
   }

   public ngOnDestroy(): void {
      this.unsubscribe.next();
      this.unsubscribe.complete();
   }
}
