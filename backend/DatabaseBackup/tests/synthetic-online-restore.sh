#!/usr/bin/env bash
set -euo pipefail
umask 077

AGE_BIN="${AGE_BIN:-age}"
PG_BIN="${PG_BIN:-$(pg_config --bindir)}"
WORK_DIR="$(mktemp -d "${TMPDIR:-/tmp}/lamp-backup-online-test.XXXXXX")"
PORT="${PORT:-$((55000 + ($$ % 1000)))}"
SOURCE_DB="lamp_backup_synthetic_source"
TARGET_DB="lamp_backup_verify_synthetic"
PG_STARTED=0
mkdir -p "$WORK_DIR/socket"

cleanup() {
  if [[ "$PG_STARTED" == "1" ]]; then
    "$PG_BIN/pg_ctl" -D "$WORK_DIR/data" -m fast -w -t 15 stop >/dev/null || true
  fi
  rm -rf -- "$WORK_DIR"
}
trap cleanup EXIT INT TERM

command -v "$AGE_BIN" >/dev/null
command -v age-keygen >/dev/null
for tool in initdb pg_ctl pg_dump pg_restore psql createdb; do
  test -x "$PG_BIN/$tool"
done

"$PG_BIN/initdb" -D "$WORK_DIR/data" --auth=trust --no-locale --encoding=UTF8 --no-sync >/dev/null
"$PG_BIN/pg_ctl" -D "$WORK_DIR/data" \
  -l "$WORK_DIR/postgres.log" \
  -o "-h 127.0.0.1 -p $PORT -F -c unix_socket_directories=$WORK_DIR/socket" \
  -w -t 30 start >/dev/null || {
    cat "$WORK_DIR/postgres.log" >&2
    exit 1
  }
PG_STARTED=1

export PGHOST=127.0.0.1
export PGHOSTADDR=127.0.0.1
export PGPORT="$PORT"
export PGUSER="$(id -un)"
"$PG_BIN/createdb" "$SOURCE_DB"
"$PG_BIN/createdb" "$TARGET_DB"
age-keygen -o "$WORK_DIR/age.identity" >/dev/null 2>&1

"$PG_BIN/psql" -X -v ON_ERROR_STOP=1 -d "$SOURCE_DB" <<'SQL' >/dev/null
CREATE TABLE synthetic_backup_records (
    id integer PRIMARY KEY,
    payload text NOT NULL,
    created_at timestamptz NOT NULL DEFAULT now()
);
CREATE INDEX ix_synthetic_backup_records_payload
    ON synthetic_backup_records (payload);
INSERT INTO synthetic_backup_records (id, payload)
VALUES (1, 'synthetic-alpha'), (2, 'synthetic-beta'), (3, 'synthetic-gamma');
SQL

"$PG_BIN/pg_dump" --format=custom --compress=6 --no-owner --no-acl \
  --dbname="$SOURCE_DB" \
  | "$AGE_BIN" --recipient "$("$AGE_BIN" -y "$WORK_DIR/age.identity" 2>/dev/null)" \
      --output "$WORK_DIR/synthetic.dump.age" 2>/dev/null

encrypted_bytes="$(wc -c < "$WORK_DIR/synthetic.dump.age" | tr -d ' ')"
encrypted_sha256="$(sha256sum "$WORK_DIR/synthetic.dump.age" | cut -d ' ' -f 1)"
test "$encrypted_bytes" -gt 0
test "${#encrypted_sha256}" -eq 64

"$AGE_BIN" --decrypt --identity "$WORK_DIR/age.identity" "$WORK_DIR/synthetic.dump.age" \
  | "$PG_BIN/pg_restore" --exit-on-error --single-transaction --no-owner --no-acl \
      --dbname="$TARGET_DB" -

source_inventory="$("$PG_BIN/psql" -X -At -v ON_ERROR_STOP=1 -d "$SOURCE_DB" \
  -c "SELECT count(*) || ':' || coalesce(string_agg(id::text || '=' || payload, ',' ORDER BY id), '') FROM synthetic_backup_records")"
target_inventory="$("$PG_BIN/psql" -X -At -v ON_ERROR_STOP=1 -d "$TARGET_DB" \
  -c "SELECT count(*) || ':' || coalesce(string_agg(id::text || '=' || payload, ',' ORDER BY id), '') FROM synthetic_backup_records")"
test "$source_inventory" = "$target_inventory"
test "$("$PG_BIN/psql" -X -At -v ON_ERROR_STOP=1 -d "$TARGET_DB" \
  -c "SELECT count(*) FROM pg_indexes WHERE tablename = 'synthetic_backup_records'")" = "2"

source_major="$("$PG_BIN/psql" -X -At -d "$SOURCE_DB" -c 'SHOW server_version' | cut -d. -f1)"
target_major="$("$PG_BIN/psql" -X -At -d "$TARGET_DB" -c 'SHOW server_version' | cut -d. -f1)"
test "$source_major" = "$target_major"
printf '{"status":"synthetic-online-restore-verified","source_major":"%s","target_major":"%s","rows":3,"encrypted_bytes":%s,"sha256":"%s"}\n' \
  "$source_major" "$target_major" "$encrypted_bytes" "$encrypted_sha256"
