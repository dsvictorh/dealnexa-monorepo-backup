export enum MessageType {
   Neutral,
   Success,
   Warning,
   Danger
}

export const messageTypeField = {
   [MessageType.Neutral]: 'neutral',
   [MessageType.Success]: 'success',
   [MessageType.Warning]: 'warning',
   [MessageType.Danger]: 'danger'
};
