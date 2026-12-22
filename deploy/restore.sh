#!/bin/sh
# Puts a backup back. It REPLACES the database of the game.
#   sh deploy/restore.sh                                  # shows the backups
#   sh deploy/restore.sh 2026-12-31T030000Z.dump.enc      # brings one back
set -eu
compose() { docker compose -f "$(dirname "$0")/compose.yaml" --env-file "$(dirname "$0")/.env" "$@"; }

if [ $# -eq 0 ]; then
  compose exec -T backup ls -lh /backups
  exit
fi

printf 'This replaces all data of the game with %s. Type "restore" to go on: ' "$1"
read -r answer
[ "$answer" = restore ] || { echo "Nothing changed"; exit 1; }

# First a check of the whole file, so a wrong password or a broken copy changes nothing.
compose exec -T -e FILE="$1" backup bash -ec '
  set -o pipefail; umask 077; trap "rm -f /tmp/restore.dump" EXIT
  openssl enc -d -aes-256-cbc -pbkdf2 -iter 600000 -pass env:BACKUP_PASSWORD -in "/backups/$FILE" -out /tmp/restore.dump
  pg_restore --file=/dev/null /tmp/restore.dump'
compose stop api
compose exec -T -e FILE="$1" backup bash -ec '
  set -o pipefail; umask 077; trap "rm -f /tmp/restore.dump" EXIT
  openssl enc -d -aes-256-cbc -pbkdf2 -iter 600000 -pass env:BACKUP_PASSWORD -in "/backups/$FILE" -out /tmp/restore.dump
  dropdb --force --maintenance-db=postgres "$PGDATABASE"
  createdb --maintenance-db=postgres "$PGDATABASE"
  pg_restore --exit-on-error --no-owner --dbname="$PGDATABASE" /tmp/restore.dump'
# The copy can be older than this version of the game. The cache is newer than the copy.
compose run --rm migrate
compose exec -T redis redis-cli FLUSHALL
compose start api
echo "Restored $1"
