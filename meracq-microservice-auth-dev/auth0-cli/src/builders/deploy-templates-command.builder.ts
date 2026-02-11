import { Argv } from 'yargs';

export const deployTemplatesCommandStructure: string = 'deploy-templates';
export const deployTemplatesCommandDescription: string = 'Deploys Auth0 Email Templates to Auth0 tenant using configuration files';

export function buildDeployTemplatesCommand(yargs: Argv): Argv {
   return yargs;
}
