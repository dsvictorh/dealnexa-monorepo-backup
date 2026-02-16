import { BaseModel, PropObject } from './base.model';

export class Page extends BaseModel {
   public readonly count: number;
   public readonly pages: number;
   public readonly current: number;
   public readonly size: number;

   public constructor(data?: PropObject) {
      super();
      this.init(data, {
         count: [Number],
         pages: [Number],
         current: [Number],
         size: [Number]
      });
   }
}
