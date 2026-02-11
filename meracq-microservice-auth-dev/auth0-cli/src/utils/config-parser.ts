

import { ParsedAction, ParsedTemplate, CliType } from '@interfaces';
import { readFile, readdir } from 'fs/promises';
import { cliTypeDict } from '@interfaces';


export class ConfigParser {
   static async parse<T>(
      basePath: string,
      type: CliType
   ): Promise<T[]> {
      const { extension, configExtension, contentKey } = cliTypeDict[type];
      const files = await readdir(basePath, { encoding: 'utf8' });
      const matchingFiles = files.filter((file) => file.endsWith(extension));
      const parsed: T[] = [];

      for (const file of matchingFiles) {
         const fileName = file.substring(0, file.length - extension.length);
         const configFile = files.find((config) => config === `${fileName}${configExtension}`);
         if (!configFile) continue;
         try {
            const result = await this.parseFile(basePath, file, configFile, contentKey);
            parsed.push(result as T);
         } catch (error: any) {
            continue;
         }
      }
      return parsed;
   }

   private static async parseFile(
      basePath: string,
      contentFile: string,
      configFile: string,
      contentKey: 'code' | 'body'
   ): Promise<ParsedAction | ParsedTemplate> {
      const content = await readFile(`${basePath}/${contentFile}`, { encoding: 'utf8' });
      const rawConfig = JSON.parse(await readFile(`${basePath}/${configFile}`, { encoding: 'utf8' }));
      const config = this.replaceEnvVariables(rawConfig);
      return {
         [contentKey]: content,
         config,
      } as ParsedAction | ParsedTemplate;
   }

   private static replaceEnvVariables(obj: any): any {
      if (Array.isArray(obj)) {
         return obj.map(item => this.replaceEnvVariables(item));
      }
      if (obj && typeof obj === 'object') {
         const result: any = {};
         for (const key in obj) {
            result[key] = this.replaceEnvVariables(obj[key]);
         }
         return result;
      }
      if (typeof obj === 'string' && obj.includes(':')) {
         // ENV:VARNAME → replace entire string with env value
         if (obj.startsWith('ENV:')) {
            return process.env[obj.substring(4)] || obj;
         }
         // key:varname → replace only varname part (for secrets)
         const [key, varName] = obj.split(':', 2);
         const value = process.env[varName];
         return value ? `${key}:${value}` : obj;
      }
      return obj;
   }
}
