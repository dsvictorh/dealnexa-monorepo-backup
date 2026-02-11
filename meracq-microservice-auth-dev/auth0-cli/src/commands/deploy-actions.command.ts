import { Auth0Action, Auth0Config, ParsedAction, CliType } from '@interfaces';
import { Auth0Client } from '@services';
import { ConfigParser } from '@utils';



export default async function deployActions(): Promise<void> {
   const parsedActions = await ConfigParser.parse<ParsedAction>(
      './auth0/actions',
      CliType.Action
   );
   console.blue(`✓ Parsed ${parsedActions.length} action(s)`);

   const validActions = validateActions(parsedActions);

   const auth0Config: Auth0Config = {
      domain: process.env.AUTH0_DOMAIN || '',
      clientId: process.env.AUTH0_CLIENT_ID || '',
      clientSecret: process.env.AUTH0_CLIENT_SECRET || '',
      audience: process.env.AUTH0_AUDIENCE
   };

   const auth0Client = new Auth0Client(auth0Config);
   await auth0Client.authenticate();

   await auth0Client.deleteAllActions();

   console.log('Deploying actions...');
   for (const action of validActions) {
      await deployAction(action, auth0Client);
   }
}

/**
 * Validate parsed actions and filter out invalid ones
 */
function validateActions(parsedActions: ParsedAction[]): ParsedAction[] {
   const valid: ParsedAction[] = [];

   for (const action of parsedActions) {
      if (!action.config.name) {
         console.yellow(`⚠ Action skipped: missing name in config`);
         continue;
      }

      // Support both single trigger and triggers array
      const triggers = action.config.triggers || (action.config.trigger ? [action.config.trigger] : []);
      if (triggers.length === 0) {
         console.yellow(`⚠ Action "${action.config.name}" skipped: missing trigger(s) in config`);
         continue;
      }

      if (!action.code || action.code.trim() === '') {
         console.yellow(`⚠ Action "${action.config.name}" skipped: empty code`);
         continue;
      }

      valid.push(action);
   }

   return valid;
}

/**
 * Build Auth0Action from ParsedAction and deploy it
 */
async function deployAction(parsedAction: ParsedAction, auth0Client: Auth0Client): Promise<void> {
   try {
      // Support both single trigger and triggers array
      const triggers = parsedAction.config.triggers || (parsedAction.config.trigger ? [parsedAction.config.trigger] : []);
      
      for (let i = 0; i < triggers.length; i++) {
         const triggerItem = triggers[i];
         
         // Support both string triggers and object triggers {id, version}
         const triggerId = typeof triggerItem === 'string' ? triggerItem : triggerItem.id;
         const triggerVersion = typeof triggerItem === 'object' && triggerItem.version 
            ? triggerItem.version 
            : (parsedAction.config.triggerVersion || 'v3');
         
         const actionName = triggers.length > 1 
            ? `${parsedAction.config.name} #${i + 1}`
            : parsedAction.config.name;

         const auth0Action: Auth0Action = {
            name: actionName,
            code: parsedAction.code,
            runtime: parsedAction.config.runtime || 'node18',
            dependencies: parsedAction.config.dependencies || [],
            secrets: (parsedAction.config.secrets || []).map((s: string) => {
               const [name, value] = s.split(':');
               return { name, value };
            }),
            supported_triggers: [{
               id: triggerId,
               version: triggerVersion
            }]
         };

         const deployedAction = await auth0Client.deployAction(auth0Action);
         await auth0Client.deployToFlow(deployedAction.id, triggerId, actionName);

         console.green(`✓ Action "${actionName}" deployed successfully`);
      }
   } catch (error: any) {
      console.red(`✗ Failed to deploy "${parsedAction.config.name}": ${error.response?.data?.message || error.message}`);
   }
}
