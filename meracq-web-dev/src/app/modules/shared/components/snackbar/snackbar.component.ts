import { ChangeDetectionStrategy, Component, computed, effect, input, signal } from '@angular/core';

import { v4 as uuid } from 'uuid';

import { messageTypeColors, messageTypeIcons } from '@meracq/common/enums';
import { IMessage } from '@meracq/common/interfaces';

@Component({
   selector: 'meracq-snackbar',
   standalone: false,
   templateUrl: './snackbar.component.html',
   styleUrl: './snackbar.component.less',
   changeDetection: ChangeDetectionStrategy.OnPush
})
export class SnackbarComponent {
   public readonly messages = input<IMessage | IMessage[]>();
   public readonly timeout = input<number>();
   public readonly maxDisplay = input<number>();
   public readonly slim = input<boolean>(false);
   public readonly closeable = input<boolean>(false);

   public readonly activeMessages = signal<{ id: string; message: IMessage; closing: boolean }[]>([]);
   public readonly displayMessages = computed(() =>
      (this.maxDisplay() == null ? this.activeMessages() : this.activeMessages().slice(0, this.maxDisplay())).reverse()
   );

   public messageTypeColors = messageTypeColors;
   public messageTypeIcons = messageTypeIcons;

   private readonly timeouts: Record<string, NodeJS.Timeout>;

   public constructor() {
      this.timeouts = {};

      effect(() => {
         if (this.messages() != null) {
            if (Array.isArray(this.messages())) {
               this.activeMessages.set([]);
               for (const message of this.messages() as IMessage[]) {
                  this.setMessage(message);
               }
            } else {
               this.setMessage(this.messages() as IMessage);
            }
         }
      });
   }

   private setMessage(message: IMessage): void {
      const id = uuid();

      if (this.timeout() != null) {
         const timeout = setTimeout(() => this.close(id), this.timeout());
         this.timeouts[id] = timeout;
      }

      this.activeMessages.update((current) => [{ id, message, closing: false }, ...current]);
   }

   public close(id: string): void {
      this.activeMessages.update((current) =>
         current.map((item) => (item.id == id ? { ...item, closing: true } : item))
      );
      clearTimeout(this.timeouts[id]);
      delete this.timeouts[id];

      setTimeout(() => {
         this.activeMessages.update((current) => current.filter((item) => item.id != id));
      }, 300);
   }

   public do(id: string, action: () => void): void {
      action();
      this.close(id);
   }
}
