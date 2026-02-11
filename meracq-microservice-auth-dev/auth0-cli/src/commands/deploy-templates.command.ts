import { Auth0Config, ParsedTemplate, CliType, Auth0Template } from '@interfaces';
import { Auth0Client } from '@services';
import { ConfigParser } from '@utils';


export default async function deployTemplates(): Promise<void> {
   const parsedTemplates = await ConfigParser.parse<ParsedTemplate>(
      './auth0/templates',
      CliType.Template
   );
   console.blue(`✓ Parsed ${parsedTemplates.length} template(s)`);

   const validTemplates = validateTemplates(parsedTemplates);

   const auth0Config: Auth0Config = {
      domain: process.env.AUTH0_DOMAIN || '',
      clientId: process.env.AUTH0_CLIENT_ID || '',
      clientSecret: process.env.AUTH0_CLIENT_SECRET || '',
      audience: process.env.AUTH0_AUDIENCE
   };

   const auth0Client = new Auth0Client(auth0Config);
   await auth0Client.authenticate();

   console.log('Deploying templates...');
   for (const template of validTemplates) {
      await deployTemplate(template, auth0Client);
   }
}

/**
 * Validate parsed templates and filter out invalid ones
 */
function validateTemplates(parsedTemplates: ParsedTemplate[]): ParsedTemplate[] {
   const valid: ParsedTemplate[] = [];
   for (const template of parsedTemplates) {
      if (!template.config.template) {
         console.yellow(`⚠ Template skipped: missing template type in config`);
         continue;
      }
      if (!template.config.subject) {
         console.yellow(`⚠ Template "${template.config.template}" skipped: missing subject in config`);
         continue;
      }
      if (!template.body || template.body.trim() === '') {
         console.yellow(`⚠ Template "${template.config.template}" skipped: empty body`);
         continue;
      }
      valid.push(template);
   }
   return valid;
}

/**
 * Deploy template to Auth0
 */
async function deployTemplate(parsedTemplate: ParsedTemplate, auth0Client: Auth0Client): Promise<void> {
   try {
      const templateData: Auth0Template = {
         template: parsedTemplate.config.template,
         from: parsedTemplate.config.from,
         subject: parsedTemplate.config.subject,
         syntax: parsedTemplate.config.syntax || 'liquid',
         enabled: parsedTemplate.config.enabled !== false,
         body: parsedTemplate.body
      };
      await auth0Client.deployTemplate(templateData.template, templateData);
      console.green(`✓ Template "${templateData.template}" deployed successfully`);
   } catch (error: any) {
      console.red(`✗ Failed to deploy "${parsedTemplate.config.template}": ${error.response?.data?.message || error.message}`);
   }
}
