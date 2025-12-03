const yargs = require('yargs');
const { hideBin } = require('yargs/helpers');
const db = require('db-migrate');

const execute = async (args) => {
    process.argv = [];
    const migrate = db.getInstance(true, {
        env: args.env,
    });

    try {
        await migrate.down(args.count);
    } catch (err) {
        console.error('Failed to migrate down:', err);
    }
}

yargs(hideBin(process.argv))
    .help('help', 'Show help menu.')
    .command(
        '$0',
        'Migrate the database down',
        (yargs) => {
            return yargs
                .option('count', {
                    type: 'number',
                    alias: 'c',
                    description: 'The number of migrations to migrate down through. If not defined the database will migrate down the last migration in the database',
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
                .number('count')
                .boolean('js');
        },
        execute
    )
    .alias('help', 'h')
    .wrap(150)
    .argv;

