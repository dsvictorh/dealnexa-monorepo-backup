const yargs = require('yargs');
const { hideBin } = require('yargs/helpers');
const db = require('db-migrate');

const execute = async (args) => {
   process.argv = [];
   const migrate = db.getInstance(true, {
      env: args.env
   });
   migrate.internals.migrationTable = '__migrations__';

   try {
      await migrate.up(args.name);
   } catch (err) {
      console.error('Failed to migrate up:', err.message, err.position ? `- Error at character position: ${err.position}` : '');
      process.exit(1);
   }
}

yargs(hideBin(process.argv))
   .help('help', 'Show help menu.')
   .command(
      '$0 [name]',
      'Migrate the database up',
      (yargs) => {
         return yargs
            .positional('name', {
               type: 'string',
               alias: 'n',
               description: 'The specific migration to up to. If not defined the database will migrate up to the latest file',
               demandOption: false
            })
            .option('env', {
               type: 'string',
               choices: ['local', 'development', 'staging', 'production'],
               description: 'The enviroment to execute on based on the database.json configuration file',
               default: 'local',
               defaultDescription: 'local',
               demandOption: false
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

