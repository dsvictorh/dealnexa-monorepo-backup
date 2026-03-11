'use strict';

var dbm;
var type;
var seed;
var Promise;

exports.setup = function(options, seedLink) {
  dbm = options.dbmigrate;
  type = dbm.dataType;
  seed = seedLink;
  Promise = options.Promise;
};

exports.up = async function(db) {
  var username = process.env.DB_APP_USERNAME || 'meracq_api_rw';
  var password = process.env.DB_APP_PASSWORD || 'meracq_api_rw';

  // Create the role if it does not already exist.
  // Uses PostgreSQL format() for safe identifier (%I) and literal (%L) quoting.
  await db.runSql(`
    DO $migration$
    DECLARE
      v_username text := '${username.replace(/'/g, "''")}';
      v_password text := '${password.replace(/'/g, "''")}';
    BEGIN
      IF NOT EXISTS (SELECT FROM pg_roles WHERE rolname = v_username) THEN
        EXECUTE format('CREATE ROLE %I WITH LOGIN PASSWORD %L', v_username, v_password);
      END IF;
    END
    $migration$;
  `);

  // Grant application-level (read-write, no DDL) access.
  // GRANT statements are idempotent in PostgreSQL — safe to re-run.
  return db.runSql(`
    GRANT CONNECT ON DATABASE meracq TO meracq_api_rw;

    GRANT USAGE ON SCHEMA public TO meracq_api_rw;

    GRANT SELECT, INSERT, UPDATE, DELETE ON ALL TABLES IN SCHEMA public TO meracq_api_rw;
    GRANT USAGE, SELECT ON ALL SEQUENCES IN SCHEMA public TO meracq_api_rw;

    ALTER DEFAULT PRIVILEGES IN SCHEMA public
      GRANT SELECT, INSERT, UPDATE, DELETE ON TABLES TO meracq_api_rw;
    ALTER DEFAULT PRIVILEGES IN SCHEMA public
      GRANT USAGE, SELECT ON SEQUENCES TO meracq_api_rw;
  `);
};

exports.down = async function(db) {
  return db.runSql(`
    ALTER DEFAULT PRIVILEGES IN SCHEMA public
      REVOKE SELECT, INSERT, UPDATE, DELETE ON TABLES FROM meracq_api_rw;
    ALTER DEFAULT PRIVILEGES IN SCHEMA public
      REVOKE USAGE, SELECT ON SEQUENCES FROM meracq_api_rw;

    REVOKE ALL PRIVILEGES ON ALL TABLES IN SCHEMA public FROM meracq_api_rw;
    REVOKE ALL PRIVILEGES ON ALL SEQUENCES IN SCHEMA public FROM meracq_api_rw;
    REVOKE USAGE ON SCHEMA public FROM meracq_api_rw;
    REVOKE CONNECT ON DATABASE meracq FROM meracq_api_rw;

    DROP ROLE IF EXISTS meracq_api_rw;
  `);
};

exports._meta = {
  'version': 1
};
