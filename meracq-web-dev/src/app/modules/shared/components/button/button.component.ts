import { ChangeDetectionStrategy, Component, computed, inject, input, output } from '@angular/core';
import { Router } from '@angular/router';

import { AccessibleClickEvent } from '@meracq/common/interfaces';

@Component({
   selector: 'meracq-button',
   standalone: false,
   templateUrl: './button.component.html',
   styleUrl: './button.component.less',
   changeDetection: ChangeDetectionStrategy.OnPush
})
export class ButtonComponent {
   public readonly type = input<'button' | 'submit'>('button');
   public readonly link = input<string>(null);
   public readonly size = input<'medium' | 'large' | 'small'>('medium');
   public readonly variation = input<'flat' | 'primary' | 'secondary' | 'tertiary' | 'inverted'>('flat');
   public readonly color = input<'default' | 'danger'>('default');
   public readonly iconLeft = input<string>('');
   public readonly fullWidth = input<boolean>(false);
   public readonly loading = input<boolean>(false);
   public readonly disabled = input<boolean>(false);
   public readonly clicked = output<AccessibleClickEvent>();

   public readonly classes = computed(() => [this.size(), this.variation(), this.color()]);

   private readonly router = inject(Router);

   public handleClick(e: AccessibleClickEvent): void {
      this.clicked.emit(e);
   }

   public handleSpacebar(): void {
      if (this.link() != null) {
         this.router.navigate([this.link()]);
      }
   }
}
