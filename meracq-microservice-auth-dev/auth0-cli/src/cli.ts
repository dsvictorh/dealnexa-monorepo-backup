#!/usr/bin/env node

import 'dotenv/config';
import '@extensions';
import yargs from 'yargs';
import * as builder from '@builders';

import deployActions from './commands/deploy-actions.command';
import deployTemplates from './commands/deploy-templates.command';

yargs
   .scriptName('auth0-cli')
   .command(
      builder.deployActionsCommandStructure,
      builder.deployActionsCommandDescription,
      builder.buildDeployActionsCommand,
      deployActions
   )
   .command(
      builder.deployTemplatesCommandStructure,
      builder.deployTemplatesCommandDescription,
      builder.buildDeployTemplatesCommand,
      deployTemplates
   )
   .alias('h', 'help')
   .alias('v', 'version')
   .demandCommand(1)
   .wrap(100)
   .parse();
