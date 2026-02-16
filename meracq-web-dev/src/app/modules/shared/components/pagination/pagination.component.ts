import { ChangeDetectionStrategy, Component, computed, input, output } from '@angular/core';

import { Page } from '@meracq/models';

@Component({
   selector: 'meracq-pagination',
   standalone: false,
   templateUrl: './pagination.component.html',
   styleUrl: './pagination.component.less',
   changeDetection: ChangeDetectionStrategy.OnPush
})
export class PaginationComponent {
   public readonly page = input.required<Page>();
   public readonly disabled = input<boolean>(false);
   public readonly pageChange = output<Page>();

   public readonly pages = computed(() => this.page().pages);
   public readonly currentPage = computed(() => this.page().current);
   public readonly displayedPages = computed(() => {
      const currentIsLastTwoPages = this.currentPage() + 2 > this.pages();
      const firstPage = Math.max(
         !currentIsLastTwoPages
            ? this.currentPage() - 2
            : this.currentPage() - (2 + (2 - (this.pages() - this.currentPage()))),
         1
      );

      return Array.from({ length: Math.min(this.pages(), 5) }).map((_, index) => firstPage + index);
   });

   public increase(): void {
      if (this.currentPage() < this.pages()) {
         this.pageChange.emit(new Page({ ...this.page(), current: this.currentPage() + 1 }));
      }
   }

   public decrease(): void {
      if (this.currentPage() > 1) {
         this.pageChange.emit(new Page({ ...this.page(), current: this.currentPage() - 1 }));
      }
   }

   public handlePageClick(page: number): void {
      if (this.currentPage() != page) {
         this.pageChange.emit(new Page({ ...this.page(), current: page }));
      }
   }
}
