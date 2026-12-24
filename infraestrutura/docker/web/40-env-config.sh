#!/bin/sh
set -eu

# Generates /usr/share/nginx/html/env-config.js from container runtime env vars
# so Vite-built static bundles can switch API URLs without rebuilding the image.
OUTPUT_FILE="${ENV_CONFIG_OUTPUT:-/usr/share/nginx/html/env-config.js}"

escape_js() {
  printf '%s' "$1" | tr -d '\r\n' | sed 's/\\/\\\\/g; s/"/\\"/g'
}

output_dir="$(dirname "$OUTPUT_FILE")"
mkdir -p "$output_dir"

cat > "$OUTPUT_FILE" <<EOF
window.__ENV__ = {
  VITE_GOOGLE_CLIENT_ID: "$(escape_js "${VITE_GOOGLE_CLIENT_ID:-}")",
  VITE_BASE_AUTH_URL: "$(escape_js "${VITE_BASE_AUTH_URL:-}")",
  VITE_BASE_CORE_URL: "$(escape_js "${VITE_BASE_CORE_URL:-}")",
  VITE_BASE_ANALYTICS_URL: "$(escape_js "${VITE_BASE_ANALYTICS_URL:-}")",
  VITE_TIMEOUT_API: "$(escape_js "${VITE_TIMEOUT_API:-}")",
  VITE_USE_MOCK: "$(escape_js "${VITE_USE_MOCK:-}")"
};
EOF
