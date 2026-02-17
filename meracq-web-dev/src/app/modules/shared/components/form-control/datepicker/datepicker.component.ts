import {
   ChangeDetectionStrategy,
   Component,
   ComponentRef,
   computed,
   effect,
   ElementRef,
   inject,
   input,
   signal,
   viewChild
} from '@angular/core';

import { format, isValid, parse } from 'date-fns';
import { Subject, takeUntil } from 'rxjs';
import { v4 as uuid } from 'uuid';

import { Months } from '@meracq/common/enums';
import { State } from '@meracq/state';

import { IconComponent } from '../../icon/icon.component';
import { FormControlBase } from '../form-control.base';

@Component({
   selector: 'meracq-datepicker',
   standalone: false,
   templateUrl: './datepicker.component.html',
   styleUrl: './datepicker.component.less',
   changeDetection: ChangeDetectionStrategy.OnPush
})
export class DatepickerComponent extends FormControlBase<Date> {
   public readonly placeholder = input<string>();

   public readonly inputValue = signal('');
   public readonly calendarOpen = signal(false);
   public readonly calendarMonth = signal(0);
   public readonly calendarYear = signal(0);

   public readonly calendarMonthName = computed(() => format(this.currentMonthFirstDay(), 'MMMM'));
   public readonly currentMonthFirstDay = computed(() => new Date(this.calendarYear(), this.calendarMonth(), 1));
   public readonly currentMonthLastDay = computed(() => {
      const date = new Date(this.calendarYear(), this.calendarMonth() + 1, 1);
      date.setDate(date.getDate() - 1);

      return date;
   });

   public readonly calendarStart = computed(() => {
      const date = this.currentMonthFirstDay();
      date.setDate(1 - date.getDay());

      return date;
   });

   public readonly calendarEnd = computed(() => {
      const date = new Date(this.calendarYear(), this.calendarMonth() + 1, 1);
      date.setDate(7 - date.getDay());

      return date;
   });

   public readonly previousMonthWeekdays = computed(
      () => this.currentMonthFirstDay().getDay() - this.calendarStart().getDay()
   );
   public readonly previousMonthDays = computed(() =>
      Array.from({ length: this.previousMonthWeekdays() }, (_, i) => this.calendarStart().getDate() + i)
   );
   public readonly currentMonthDays = computed(() =>
      Array.from({ length: this.currentMonthLastDay().getDate() }, (_, i) => i + 1)
   );
   public readonly nextMonthWeekdays = computed(
      () => this.calendarEnd().getDay() - this.currentMonthLastDay().getDay()
   );
   public readonly nextMonthDays = computed(() => Array.from({ length: this.nextMonthWeekdays() }, (_, i) => i + 1));
   public readonly isSameMonthAndYear = computed(
      () => this.value().getMonth() == this.calendarMonth() && this.value().getFullYear() == this.calendarYear()
   );

   public readonly toggle = viewChild<ComponentRef<IconComponent>>('toggle');
   public readonly calendar = viewChild<ElementRef>('calendar');

   public readonly globalClickId: string;
   public readonly datePattern: string;
   public readonly datePatternRegex: RegExp;

   private readonly unsubscribe: Subject<void>;

   private readonly state = inject(State);
   public constructor() {
      super();

      this.globalClickId = uuid();
      this.datePattern = 'MM/dd/yyyy';
      this.datePatternRegex = /^\d{1,2}\/\d{1,2}\/\d{4}$/;
      this.unsubscribe = new Subject();
      this.state.globalClickAttribute.pipe(takeUntil(this.unsubscribe)).subscribe((value) => {
         if (value != this.globalClickId) {
            this.calendarOpen.set(false);
         }
      });

      effect(() => {
         this.inputValue.set(this.value() != null ? format(this.value(), this.datePattern) : '');

         const calendarDate = this.value() ?? new Date();
         this.calendarMonth.set(calendarDate.getMonth());
         this.calendarYear.set(calendarDate.getFullYear());
      });

      effect(() => {
         if (!this.calendarOpen()) {
            const date = this.value() ?? new Date();
            this.calendarMonth.set(date.getMonth());
            this.calendarYear.set(date.getFullYear());
            return;
         }

         setTimeout(() => this.calendar().nativeElement.focus());
      });
   }

   public override getEventValue(e: Event): Date {
      const value = (e.target as HTMLInputElement).value;

      if (!this.datePatternRegex.test(value)) {
         return null;
      }

      const parsed = parse(value, this.datePattern, new Date());
      return isValid(parsed) ? parsed : null;
   }

   public override handleInput(e: Event): void {
      this.inputValue.set((e.target as HTMLInputElement).value);

      const date = this.getEventValue(e);
      if (date != null) {
         this.valueChange.emit(date);
      }

      this.input.emit(e as InputEvent);
   }

   public override handleChange(e: Event): void {
      const date = this.getEventValue(e);
      if (date == null) {
         this.valueChange.emit(null);
         this.inputValue.set('');
      }
   }

   public selectDay(day: number): void {
      const date = new Date(this.calendarYear(), this.calendarMonth(), day);
      this.valueChange.emit(date);
      this.calendarOpen.set(false);
   }

   public increaseDay(amount: number): void {
      const date = new Date(
         this.calendarYear(),
         this.calendarMonth(),
         this.value()?.getDate() ?? this.currentMonthFirstDay().getDate()
      );
      date.setDate(date.getDate() + amount);

      this.valueChange.emit(date);
   }

   public decreaseDay(amount: number): void {
      const date = new Date(
         this.calendarYear(),
         this.calendarMonth(),
         this.value()?.getDate() ?? this.currentMonthLastDay().getDate()
      );
      date.setDate(date.getDate() - amount);

      this.valueChange.emit(date);
   }

   public increaseMonth(): void {
      this.calendarMonth.update((prev) => {
         if (prev >= Months.December) {
            this.calendarYear.update((prevYear) => prevYear + 1);

            return Months.January;
         }

         return prev + 1;
      });
   }

   public decreaseMonth(): void {
      this.calendarMonth.update((prev) => {
         if (prev <= Months.January) {
            this.calendarYear.update((prevYear) => prevYear - 1);

            return Months.December;
         }

         return prev - 1;
      });
   }
}
