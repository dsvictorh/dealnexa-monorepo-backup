import { Argv } from 'yargs';

export const deployActionsCommandStructure: string = 'deploy-actions';
export const deployActionsCommandDescription: string = 'Deploys Auth0 Actions to Auth0 tenant using configuration files';

export function buildDeployActionsCommand(yargs: Argv): Argv {
   return yargs;
}
