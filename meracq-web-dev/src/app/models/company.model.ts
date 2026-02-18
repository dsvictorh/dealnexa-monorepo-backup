import { BaseModel, PropObject } from './base.model';

export class Company extends BaseModel {
   public readonly id: number;
   public readonly name: string;
   public readonly url: string;

   public constructor(data?: PropObject) {
      super();
      this.init(data, {
         id: [Number],
         name: [String],
         url: [String]
      });
   }
}
