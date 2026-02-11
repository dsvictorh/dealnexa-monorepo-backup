export enum CliType {
  Action = 'Action',
  Template = 'Template',
}

export type CliTypeConfig = {
  extension: string;
  configExtension: string;
  contentKey: 'code' | 'body';
};

export const cliTypeDict: Record<CliType, CliTypeConfig> = {
  [CliType.Action]: { extension: 'action.js', configExtension: 'config.json', contentKey: 'code' },
  [CliType.Template]: { extension: 'template.html', configExtension: 'config.json', contentKey: 'body' },
};
