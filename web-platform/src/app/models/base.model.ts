type Constructable = new (...args: unknown[]) => unknown;

type Primitive =
   | StringConstructor
   | NumberConstructor
   | BooleanConstructor
   | BigIntConstructor
   | SymbolConstructor;

type Prop = Constructable | Primitive;

export type PropObject = Record<string, unknown>;

// Base model class ensures all models are always deep copied and that any object with partial
// or full number of properties can be copied into the model's values while ensuring all non-included
// properties are still defined as null or as the appropiate instance with no set values, avoiding
// the need of constant null checks based on null or undefined properties because of incomplete object definitions
export class BaseModel {
   private static _primitives: Primitive[] = [String, Number, Boolean, BigInt, Symbol];

   protected init(data: PropObject, props: { [key: string]: Prop | Prop[] }): void {
      // Deep copy values
      data = data ? JSON.parse(JSON.stringify(data)) : {};

      // Iterate over all properties of derived class to ensure the model's structure
      for (const key in props) {
         const prop = props[key];

         if (Array.isArray(prop)) {
            (this as Record<string, unknown>)[key] =
               (data[key] as unknown[])?.map((item: unknown) => this.getNewProp(item, prop[0])) ??
               [];
         } else {
            (this as Record<string, unknown>)[key] = this.getNewProp(data[key], prop);
         }
      }
   }

   private getNewProp(value: unknown, type?: Prop): unknown {
      if (BaseModel._primitives.includes(type as Primitive)) {
         return value ?? null;
      }

      if (type == Date) {
         return value != null ? new Date(value as number | string | Date) : null;
      }

      return new (type as Constructable).prototype.constructor(value);
   }
}
