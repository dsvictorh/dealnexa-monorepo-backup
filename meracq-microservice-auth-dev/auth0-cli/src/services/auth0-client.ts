import axios, { AxiosInstance } from 'axios';
import { Auth0Config, Auth0Action, DeployedAction } from '@interfaces';

export class Auth0Client {
   private accessToken: string | null = null;
   private httpClient: AxiosInstance;
   private config: Auth0Config;

   constructor(config: Auth0Config) {
      this.config = config;
      this.httpClient = axios.create({
         baseURL: `https://${config.domain}`,
         timeout: 30000,
         headers: {
            'Content-Type': 'application/json'
         }
      });
   }

   private async delay(ms: number): Promise<void> {
      await new Promise(resolve => setTimeout(resolve, ms));
   }

   /**
    * Step 1: Get Access Token
    * Authenticates with Auth0 Management API using client credentials
    */
   async authenticate(): Promise<string> {
      try {
         const response = await axios.post(`https://${this.config.domain}/oauth/token`, {
            client_id: this.config.clientId,
            client_secret: this.config.clientSecret,
            audience: this.config.audience || `https://${this.config.domain}/api/v2/`,
            grant_type: 'client_credentials'
         });

         this.accessToken = response.data.access_token;
         this.httpClient.defaults.headers.common['Authorization'] = `Bearer ${this.accessToken}`;
         console.blue('✓ Authenticated with Auth0 Management API');
         return this.accessToken;
      } catch (error: any) {
         console.red(`✗ Authentication failed: ${error.response?.data?.error_description || error.message}`);
         return '';
      }
   }

   /**
    * Deploy Action - Create
    */
   async deployAction(action: Auth0Action): Promise<DeployedAction> {
      console.blue(`Creating new action: ${action.name}`);
      return await this.createAction(action);
   }

   /**
    * Create a new action
    */
   private async createAction(action: Auth0Action): Promise<DeployedAction> {
      const response = await this.httpClient.post('/api/v2/actions/actions', {
         name: action.name,
         code: action.code,
         runtime: action.runtime,
         supported_triggers: action.supported_triggers,
         dependencies: action.dependencies,
         secrets: action.secrets
      });

      console.green(`✓ Action "${action.name}" created successfully`);
      
      await this.waitForActionBuild(response.data.id, action.name);
      await this.httpClient.post(`/api/v2/actions/actions/${response.data.id}/deploy`);
      console.green(`✓ Action "${action.name}" deployed`);
      return response.data;
   }

   /**
    * Wait for an action to be built - uses incremental delays for efficiency
    */
   private async waitForActionBuild(actionId: string, actionName: string, maxAttempts: number = 10): Promise<void> {
      console.yellow(`Building action "${actionName}"`);
      
      for (let attempt = 0; attempt < maxAttempts; attempt++) {
         const response = await this.httpClient.get(`/api/v2/actions/actions/${actionId}`);
         const status = response.data.status;
         
         if (status === 'built') {
            console.green(`✓ Action "${actionName}" built successfully`);
            return;
         }
         
         if (status === 'failed') {
            console.red(`✗ Action "${actionName}" build failed`);
            return;
         }
         
         // Incremental delay: 1s, 2s, 3s, 4s...
         const delayMs = 1000 * (attempt + 1);
         console.blue(`⏳ Still building, checking again in ${delayMs/1000}s...`);
         await this.delay(delayMs);
      }
      
      console.red(`✗ Action "${actionName}" build timeout after ${maxAttempts} checks`);
   }

   /**
    * Step 3: Deploy to Flow
    * Adds the action to the specified trigger flow
    */
   async deployToFlow(actionId: string, triggerId: string, displayName: string): Promise<void> {
      try {
         // Get current flow bindings
         const flowResponse = await this.httpClient.get(`/api/v2/actions/triggers/${triggerId}/bindings`);
         const currentBindings = flowResponse.data.bindings || [];

         // Build new bindings array with existing + new action
         const newBindings = [
            ...currentBindings.map((b: any) => ({
               ref: { type: 'action_id', value: b.action.id },
               display_name: b.display_name
            })),
            {
               ref: { type: 'action_id', value: actionId },
               display_name: displayName
            }
         ];

         await this.httpClient.patch(`/api/v2/actions/triggers/${triggerId}/bindings`, {
            bindings: newBindings
         });
         console.green(`✓ Action deployed to ${triggerId} flow`);
         await this.delay(1000);
      } catch (error: any) {
         console.red(`✗ Failed to deploy to flow: ${error.response?.data?.message || error.message}`);
      }
   }

   /**
    * Deploy email template
    */
   async deployTemplate(templateName: string, templateData: any): Promise<void> {
      try {
         await this.httpClient.put(`/api/v2/email-templates/${templateName}`, templateData);
         console.green(`✓ Email template "${templateName}" deployed successfully`);
      } catch (error: any) {
         console.red(`✗ Failed to deploy template "${templateName}": ${error.response?.data?.message || error.message}`);
      }
   }

   /**
    * Remove all actions from triggers and delete them
    */
   async deleteAllActions(): Promise<void> {
      try {
         console.log('Cleaning up Auth0 actions...');

         const actionsResponse = await this.httpClient.get('/api/v2/actions/actions');
         const actions = actionsResponse.data.actions || [];

         if (actions.length === 0) {
            console.blue('✓ No actions found to delete');
            return;
         }

         // Get all triggers and clear only those with bindings
         const triggersResponse = await this.httpClient.get('/api/v2/actions/triggers');
         const triggers = triggersResponse.data.triggers || [];

         for (const trigger of triggers) {
            await this.delay(1000);
            const bindingsResponse = await this.httpClient.get(`/api/v2/actions/triggers/${trigger.id}/bindings`);
            const bindings = bindingsResponse.data.bindings || [];

            if (bindings.length > 0) {
               await this.httpClient.patch(`/api/v2/actions/triggers/${trigger.id}/bindings`, {
                  bindings: []
               });
               console.yellow(`✓ Cleared ${bindings.length} action(s) from ${trigger.id}`);
            }
         }

         console.log(`Deleting ${actions.length} action(s)...`);
         for (const action of actions) {
            try {
               await this.delay(1000);
               await this.httpClient.delete(`/api/v2/actions/actions/${action.id}`);
               console.green(`✓ Deleted "${action.name}"`);
            } catch (error: any) {
               console.red(`✗ Failed to delete "${action.name}": ${error.response?.data?.message || error.message}`);
            }
         }

         console.blue(`✓ Cleanup completed`);
      } catch (error: any) {
         console.red(`✗ Failed during cleanup: ${error.response?.data?.message || error.message}`);
      }
   }
}
