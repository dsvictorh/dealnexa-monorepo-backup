import { Signal } from '@angular/core';
import { toSignal, ToSignalOptions } from '@angular/core/rxjs-interop';

import { BehaviorSubject } from 'rxjs';

type StoreSignalOptions<T> = NoInfer<Omit<ToSignalOptions<T | null>, 'requireSync'>> & {
   initialValue?: null;
};

export class Store<T> {
   private _state: BehaviorSubject<T>;

   signal(options?: StoreSignalOptions<T>): Signal<T> {
      return toSignal(this._state, { ...options, requireSync: true });
   }

   set value(value: T) {
      this._state.next(value);
   }

   get value(): T {
      return this._state.value;
   }

   constructor(initial: T = null) {
      this._state = new BehaviorSubject(initial);
   }
}
