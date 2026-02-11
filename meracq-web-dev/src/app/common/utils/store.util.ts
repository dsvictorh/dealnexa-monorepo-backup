import { Signal } from '@angular/core';
import { toSignal, ToSignalOptions } from '@angular/core/rxjs-interop';

import { BehaviorSubject } from 'rxjs';

type StoreSignalOptions<T> = NoInfer<Omit<ToSignalOptions<T | null>, 'requireSync'>> & {
   initialValue?: null;
};

export class Store<T> {
   protected _state: BehaviorSubject<T | null>;

   public signal(options?: StoreSignalOptions<T | null>): Signal<T | null> {
      return toSignal(this._state, { ...options, requireSync: true });
   }

   public set value(value: T | null) {
      this._state.next(value);
   }

   public get value(): T | null {
      return this._state.value;
   }

   public constructor(initial: T = null) {
      this._state = new BehaviorSubject(initial);
   }
}

export class QueuedStore<T> extends Store<T> {
   private _queue: number;

   public constructor(initial: T = null) {
      super(initial);
      this._queue = 1;
   }

   public override set value(value: T | null) {
      setTimeout(
         () => {
            this._state.next(value);
            this._queue--;
         },
         100 * (this._queue * 2)
      );
      this._queue++;
   }
}
