import { MessageType } from '../enums';
import { Message } from '../interfaces';

export class Validator {
   public static check<T>(
      value: T,
      messages: Message[],
      text: string,
      validation: (value: T) => boolean,
      type: MessageType = MessageType.Danger
   ): boolean {
      const valid = validation(value);
      if (!valid) {
         messages.push({ text, type });
      }

      return valid;
   }

   public static isValid(validations: Record<string, Message[]>): boolean {
      for (const prop in validations) {
         if (validations[prop].length > 0) {
            return false;
         }
      }

      return true;
   }

   public static clean(key: string, validations: Record<string, Message[]>): Record<string, Message[]> {
      const { [key]: _ignored, ...rest } = validations;
      return rest;
   }

   public static responseToMessages(
      responseMessages: Record<string, string[]>,
      type: MessageType = MessageType.Danger
   ): Record<string, Message[]> {
      const messages: Record<string, Message[]> = {};

      for (const prop in responseMessages) {
         messages[prop] = responseMessages[prop].map((message) => ({ text: message.removeEndingDot(), type }));
      }

      return messages;
   }
}
