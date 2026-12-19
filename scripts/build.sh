#!/usr/bin/env bash
# Builds a release of Ember Group Services and publishes the auto-update files.
#   scripts/build.sh "Short note about what changed"
# Bump "version" (internal, must always go up) and globalVariables.DISPLAYVER (shown to users, 0.0x)
# in app/neutralino.config.json first. Requires Node.js and:  npm i -g @neutralinojs/neu
set -euo pipefail
ROOT="$(cd "$(dirname "$0")/.." && pwd)"
NOTES="${1:-}"
cd "$ROOT/app"
VERSION=$(node -p "require('./neutralino.config.json').version")
APPID=$(node -p "require('./neutralino.config.json').applicationId")
DISPLAY=$(node -p "(require('./neutralino.config.json').globalVariables || {}).DISPLAYVER || require('./neutralino.config.json').version")
echo "Building Ember Group Services $DISPLAY (internal $VERSION)"
[ -d bin ] || neu update
[ -d "$ROOT/tools/node_modules" ] || ( cd "$ROOT/tools" && npm install --silent )
node "$ROOT/tools/patch-exe.mjs" bin/neutralino-win_x64.exe bin/neutralino-win_x64.exe "$ROOT/tools/ember.ico" "$DISPLAY"
cp "$ROOT/CHANGELOG.md" resources/changelog.md   # shown in the app's "What's new" pop-up after an update
rm -rf dist && neu build --release
# auto-update files, read by the app from GitHub
cp dist/EmberMedicalCallout/resources.neu "$ROOT/update/resources.neu"
node -e "
const fs = require('fs'), buf = fs.readFileSync('$ROOT/update/resources.neu');
fs.writeFileSync('$ROOT/update/update_manifest.json', JSON.stringify({
  applicationId: '$APPID', version: '$VERSION', displayVersion: '$DISPLAY',
  resourcesURL: 'https://raw.githubusercontent.com/JRCZ97/Ember-Medical-Callout/main/update/resources.neu',
  size: buf.length, sha256: require('crypto').createHash('sha256').update(buf).digest('hex'),
  notes: process.argv[1], released: new Date().toISOString().slice(0, 10)
}, null, 2) + '\n');" "$NOTES"
# full Windows download
PKG="$(mktemp -d)/Ember Group Services"; mkdir -p "$PKG"
cp dist/EmberMedicalCallout/EmberMedicalCallout-win_x64.exe "$PKG/Ember Group Services.exe"
cp dist/EmberMedicalCallout/resources.neu "$PKG/resources.neu"
cp "$ROOT/download/README.txt" resources/fonts/OFL-*.txt "$PKG/"
rm -f "$ROOT/download/EmberMedicalCallout-Windows.zip"
( cd "$(dirname "$PKG")" && zip -r -9 -q "$ROOT/download/EmberMedicalCallout-Windows.zip" "Ember Group Services" )
echo "Done: update/ and download/ are ready to commit and push."
