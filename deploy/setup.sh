#!/bin/sh
# Makes deploy/.env with new secrets:  sh deploy/setup.sh yourgame.com
set -eu
umask 077
cd "$(dirname "$0")"
[ $# -eq 1 ] || { echo "Usage: sh deploy/setup.sh yourgame.com" >&2; exit 1; }
[ ! -e .env ] || { echo "deploy/.env is there already. New secrets would lock you out of the data, so nothing changed" >&2; exit 1; }

work=$(mktemp -d)
trap 'rm -rf "$work"' EXIT
openssl req -x509 -newkey rsa:3072 -nodes -days 36500 -subj "/CN=PokemonInHome" -keyout "$work/key" -out "$work/crt" 2>/dev/null
openssl pkcs12 -export -inkey "$work/key" -in "$work/crt" -passout pass: -out "$work/pfx"

sed -e "s|^DOMAIN=.*|DOMAIN=$1|" \
  -e "s|^ADMIN_EMAIL=.*|ADMIN_EMAIL=admin@$1|" \
  -e "s|^ADMIN_PASSWORD=.*|ADMIN_PASSWORD=$(openssl rand -hex 12)|" \
  -e "s|^POSTGRES_PASSWORD=.*|POSTGRES_PASSWORD=$(openssl rand -hex 24)|" \
  -e "s|^STORAGE_ADMIN_SECRET=.*|STORAGE_ADMIN_SECRET=$(openssl rand -hex 24)|" \
  -e "s|^STORAGE_SECRET=.*|STORAGE_SECRET=$(openssl rand -hex 24)|" \
  -e "s|^BACKUP_PASSWORD=.*|BACKUP_PASSWORD=$(openssl rand -hex 24)|" \
  -e "s|^SIGN_IN_KEY=.*|SIGN_IN_KEY=$(openssl base64 -A -in "$work/pfx")|" \
  .env.example > "$work/env"
mv "$work/env" .env
echo "Made deploy/.env. Keep a copy in your password manager, then fill in MAIL_* and OFFSITE_*"
