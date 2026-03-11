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

  // Sync the role password to match the current Secrets Manager secret.
  // Needed after the secret was rotated or recreated out-of-band.
  // Uses PostgreSQL format() so identifiers and literals are safely quoted.
  return db.runSql(`
    DO $migration$
    DECLARE
      v_username text := '${username.replace(/'/g, "''")}';
      v_password text := '${password.replace(/'/g, "''")}';
    BEGIN
      IF EXISTS (SELECT FROM pg_roles WHERE rolname = v_username) THEN
        EXECUTE format('ALTER ROLE %I WITH PASSWORD %L', v_username, v_password);
      END IF;
    END
    $migration$;
  `);
};

exports.down = async function(db) {
  // Password cannot be restored — no-op
};

exports._meta = {
  'version': 1
};
