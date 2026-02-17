#!/bin/bash
# Create Podman secrets for TheDls Docker Compose
# Run this script once to create the secrets in Podman's secret store

set -e

# Default values
DB_USER="${DB_USER:-thedlsUser}"
DB_NAME="${DB_NAME:-thedlsDb}"
DB_PASSWORD="${DB_PASSWORD:-}"
GOOGLE_CLIENT_ID="${GOOGLE_CLIENT_ID:-}"
GOOGLE_CLIENT_SECRET="${GOOGLE_CLIENT_SECRET:-}"

echo "Creating Podman secrets for TheDls..."

# Prompt for values if not provided
if [ -z "$DB_PASSWORD" ]; then
    read -sp "Enter database password: " DB_PASSWORD
    echo
fi
if [ -z "$GOOGLE_CLIENT_ID" ]; then
    read -p "Enter Google OAuth Client ID: " GOOGLE_CLIENT_ID
fi
if [ -z "$GOOGLE_CLIENT_SECRET" ]; then
    read -sp "Enter Google OAuth Client Secret: " GOOGLE_CLIENT_SECRET
    echo
fi

# Function to create or replace a secret
set_podman_secret() {
    local name="$1"
    local value="$2"

    # Check if secret already exists
    if podman secret inspect "$name" &>/dev/null; then
        echo "  Removing existing secret: $name"
        podman secret rm "$name" >/dev/null
    fi

    # Create the secret
    echo "  Creating secret: $name"
    printf '%s' "$value" | podman secret create "$name" -
}

echo "Creating secrets..."

set_podman_secret "db_user" "$DB_USER"
set_podman_secret "db_password" "$DB_PASSWORD"
set_podman_secret "db_name" "$DB_NAME"
set_podman_secret "google_client_id" "$GOOGLE_CLIENT_ID"
set_podman_secret "google_client_secret" "$GOOGLE_CLIENT_SECRET"

echo ""
echo "Podman secrets created successfully!"
echo "Secrets registered:"
podman secret ls

echo ""
echo "Secrets are stored in Podman's internal secret store."
echo "Use 'podman secret ls' to list secrets."
echo "Use 'podman secret rm <name>' to remove a secret."
