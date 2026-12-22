#!/usr/bin/env bash
# Runs in the "backup" container: a copy at the start, then one each day. restore.sh brings one back.
set -uo pipefail
umask 077
# From a copy that was cut off.
rm -f /backups/*.part

while true; do
  file="/backups/$(date -u +%Y-%m-%dT%H%M%SZ).dump.enc"
  # The name is final only when the copy is complete, and old copies go away only after a good new one.
  if pg_dump --format=custom | openssl enc -aes-256-cbc -pbkdf2 -iter 600000 -salt -pass env:BACKUP_PASSWORD -out "$file.part" && mv "$file.part" "$file"; then
    echo "Saved $file, $(stat -c %s "$file") bytes"
    find /backups -name '*.dump.enc' -mtime +14 -delete
    pause=86400
  else
    echo "The backup failed. The next try is in 10 minutes" >&2
    rm -f "$file.part"
    pause=600
  fi
  sleep "$pause"
done
