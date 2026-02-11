# Models

The models unit consists of data holding objects that can be used to store a structured value in state managament, rxjs Observables and component signals.

## Generate & Export New Model

All model files need to be formatted with the suffix `.model.ts`.

Ensure that the newly created models are exported accordingly on `index.ts`.

### New Model Blueprint

To create a new model ensure to always extends from **BaseModel**, set the constructor with a single **data** parameter and use the appropriate **init()** function to automate structure verification of any model object:

```ts
import { BaseModel, PropObject } from './base.model';

export class ClassName extends BaseModel {
   public property: Type;

   //The data parameter allows for either leaving the
   //value as null to create a new instance with all
   //empty objects or deep copying all values in the
   //provided data object that actually matches with
   //a property in the model, while ignoring all others.
   constructor(data?: PropObject) {
      super();
      //init() handles all the magic
      this.init(data, {
         property: [Type, descriptors]
      });
   }
}
```

### Sample Model

**user.model.ts**:

```ts
import { BaseModel, PropObject } from './base.model';
import { Account } from './role.model';
import { Role } from './role.model';

export class User extends BaseModel {
   public name: string;
   public lastLogin: Date;
   //Account and Role models follow the
   //same convention to allow recursive
   //creation of all the required structure
   //based on the single data object received
   //at the top level
   public account: Account;
   public roles: Role[];

   constructor(data?: PropObject) {
      super();
      this.init(data, {
         name: [String],
         lastLogin: [Date],
         account: [Account],
         roles: [Role, { isArray: true }]
      });
   }
}
```
