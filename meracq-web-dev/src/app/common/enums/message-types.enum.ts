export enum MessageTypes {
   Neutral,
   Info,
   Success,
   Warning,
   Danger
}

export const messageTypeColors = {
   [MessageTypes.Neutral]: 'neutral',
   [MessageTypes.Info]: 'info',
   [MessageTypes.Success]: 'success',
   [MessageTypes.Warning]: 'warning',
   [MessageTypes.Danger]: 'danger'
};

export const messageTypeIcons = {
   [MessageTypes.Neutral]: 'info',
   [MessageTypes.Info]: 'info',
   [MessageTypes.Success]: 'check_circle',
   [MessageTypes.Warning]: 'warning',
   [MessageTypes.Danger]: 'cancel'
};
