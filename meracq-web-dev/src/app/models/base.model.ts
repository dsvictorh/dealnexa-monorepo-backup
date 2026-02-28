import { isValid, parse } from 'date-fns';

// eslint-disable-next-line @typescript-eslint/no-explicit-any -- any to ensure all objects with constructor fit the type
type Constructable = new (...args: any[]) => unknown;

type Primitive = StringConstructor | NumberConstructor | BooleanConstructor | BigIntConstructor | SymbolConstructor;

type Prop = Constructable | Primitive;
type Dictionary = Record<string | number | symbol, Prop>;

export type PropObject = Record<string, unknown>;

// Base model class ensures all models are always deep copied and that any object with partial
// or full number of properties can be copied into the model's values while ensuring all non-included
// properties are still defined as null or as the appropiate instance with no set values, avoiding
// the need of constant null checks based on null or undefined properties because of incomplete object definitions
export class BaseModel {
   private static _primitives: Primitive[] = [String, Number, Boolean, BigInt, Symbol];

   protected init(
      data: PropObject | null,
      props: Record<
         string,
         [prop: Prop, descriptors?: { isArray?: boolean; isDictionary?: boolean; isDateOnly?: boolean }]
      >
   ): void {
      // Deep copy values
      data = data ? structuredClone(data) : {};

      // Iterate over all properties of derived class to ensure the model's structure
      for (const key in props) {
         const [prop, { isArray = false, isDictionary = false, isDateOnly = false } = {}] = props[key];
         const obj = this as Record<string, unknown>;

         if (isDictionary) {
            const subObj = {} as Record<string, unknown>;
            const subData = data[key] as Dictionary;
            for (const subkey in subData) {
               this.initializeProp(subObj, subkey, subData[subkey], prop, isArray, isDateOnly);
            }

            obj[key] = subObj;
         } else {
            this.initializeProp(obj, key, data[key], prop, isArray, isDateOnly);
         }
      }
   }

   private initializeProp(
      obj: Record<string, unknown>,
      key: string,
      value: unknown,
      prop: Prop,
      isArray: boolean,
      isDateOnly: boolean
   ): void {
      if (isArray) {
         obj[key] = (value as unknown[])?.map((item: unknown) => this.getNewProp(item, prop, isDateOnly)) ?? [];
      } else {
         obj[key] = this.getNewProp(value, prop, isDateOnly);
      }
   }

   private getNewProp(value: unknown, type: Prop, isDateOnly: boolean): unknown {
      if (BaseModel._primitives.includes(type as Primitive)) {
         return value ?? null;
      }

      if (type == Date) {
         if (value == null) {
            return null;
         }

         if (!isDateOnly) {
            return new Date(value as string | number | Date);
         }

         if (typeof value == 'string') {
            const parsed = parse(value, 'yyyy-MM-dd', new Date());
            if (!isValid(parsed)) {
               console.warn(
                  'Returning Invalid Date: Attempted to pass a date string without the correct format {yyyy-MM-dd} to a property with isDateOnly descriptor'
               );
            }

            return parsed;
         }

         const date = new Date(value as number | Date);
         date.setHours(0, 0, 0, 0);

         return date;
      }

      return new (type as Constructable).prototype.constructor(value);
   }
}
