const yargs = require('yargs');
const { hideBin } = require('yargs/helpers');
const db = require('db-migrate');

const execute = async (args) => {
    process.argv = [];
    const migrate = db.getInstance(true, {
        env: 'local',
        cmdOptions: {
            'sql-file': !args.js
        }
    });

    try {
        const name = `v${args.tag.replace(/\./g, '_')}-${args.name}`;
        await migrate.create(name);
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
                    description: 'The name to be used for the migration file',
                    demandOption: true
                })
                .positional('tag', {
                    type: 'string',
                    description: 'The version tag of the software or release for this migration',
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
                    const tagRegex = /^\d+\.\d+$/;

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
    .argv;

