import { BaseModel, PropObject } from './base.model';

export class OrganizationCompanyRole extends BaseModel {
   public readonly id: number;
   public readonly name: string;

   public constructor(data?: PropObject) {
      super();
      this.init(data, {
         id: [Number],
         name: [String]
      });
   }
}
