import { WritableSignal } from '@angular/core';

import { MessageTypes } from '../enums';
import { IMessage } from '../interfaces';

export class Validator {
   public static check<T>(
      value: T,
      messages: IMessage[],
      text: string,
      validation: (value: T) => boolean,
      type: MessageTypes = MessageTypes.Danger
   ): boolean {
      const valid = validation(value);
      if (!valid) {
         messages.push({ text, type });
      }

      return valid;
   }

   public static isValid(validations: Record<string, IMessage[]>): boolean {
      for (const prop in validations) {
         if (validations[prop].length > 0) {
            return false;
         }
      }

      return true;
   }

   public static clean(key: string, validations: Record<string, IMessage[]>): Record<string, IMessage[]> {
      const { [key]: _ignored, ...rest } = validations;
      return rest;
   }

   public static cleanSignal(key: string, validations: WritableSignal<Record<string, IMessage[]>>): void {
      validations.update((current) => Validator.clean(key, current));
   }

   public static responseToMessages(
      responseMessages: Record<string, string[]>,
      type: MessageTypes = MessageTypes.Danger
   ): Record<string, IMessage[]> {
      const messages: Record<string, IMessage[]> = {};

      for (const prop in responseMessages) {
         messages[prop] = responseMessages[prop].map((message) => ({ text: message.removeEndingDot(), type }));
      }

      return messages;
   }
}
