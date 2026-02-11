import { MessageTypes } from '../enums';

export type IMessage = {
   text: string;
   type: MessageTypes;
   action?: {
      text: string;
      do: () => void;
   };
};
