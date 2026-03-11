const yargs = require('yargs');
const { hideBin } = require('yargs/helpers');
const db = require('db-migrate');
const path = require('path');
const fs = require('fs');

const execute = async (args) => {
   process.argv = [];
   const migrate = db.getInstance(true, {
      env: 'local',
      cmdOptions: {
         'sql-file': !args.js
      }
   });
   migrate.internals.migrationTable = '__migrations__';

   try {
      const name = `v${args.tag.replace(/\./g, '-')}-${args.name}`;
      await migrate.create(name);

      const dir = path.join(__dirname, '..', 'migrations');
      const files = fs.readdirSync(dir, { withFileTypes: true })
         .filter(f => f.isFile() && f.name.endsWith('js'))
         .map(f => f.name)
         .sort();
      const latest = path.join(__dirname, '..', 'migrations', files.at(-1));
      
      let js = fs.readFileSync(latest, 'utf8');
      js = js.replace(/console\.log\('received data: ' \+ data\);/g, 'console.log(\'executing: \' + filePath);');
      fs.writeFileSync(latest, js);
   } catch (err) {
      console.error('Failed to create migration:', err);
   }
}

yargs(hideBin(process.argv))
   .help('help', 'Show help menu.')
   .command(
      '$0 <name> <tag>',
      'Create a new migration file',
      (yargs) => {
         return yargs
            .positional('name', {
               type: 'string',
               description: 'The name to be used for the migration file. (Lowercase and numbers separated by hyphen)',
               demandOption: true
            })
            .positional('tag', {
               type: 'string',
               description: 'The version tag of the software or release for this migration (Major.minor format only)',
               demandOption: true,

            })
            .option('js', {
               type: 'boolean',
               description: 'Use a JS migration file instead of an SQL file',
               default: false,
               defaultDescription: 'SQL File',
               demandOption: false
            })
            .check((args) => {
               const nameRegex = /^([a-z0-9]+-)*[a-z0-9]+$/g;
               const tagRegex = /^\d+\.\d+$/;

               if (!nameRegex.test(args.name)) {
                  throw new Error('Name must contain only lowercase letters and numbers separated by hyphens');
               }

               if (!tagRegex.test(args.tag)) {
                  throw new Error('Version tag must be in format: major.minor (e.g., 1.0, 2.3, 10.5)');
               }

               return true;
            })
            .boolean('js');
      },
      execute
   )
   .alias('help', 'h')
   .wrap(150)
   .showHelpOnFail(false)
   .fail((msg, err, yargs) => {
      if (!err) {
         yargs.showHelp();
         console.log('\n', msg);
      } else {
         console.error('ERROR:', msg, '\nUse --help for more information on the command.');
      }
      process.exit(1);
   })
   .argv;

