const yargs = require('yargs');
const { hideBin } = require('yargs/helpers');
const db = require('db-migrate');

const execute = async (args) => {
    process.argv = [];
    const migrate = db.getInstance(true, {
        env: args.env,
    });

    try {
        await migrate.up(args.name);
    } catch (err) {
        console.error('Failed to migrate up:', err);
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
                    choices: ['local', 'production'],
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
    .argv;

