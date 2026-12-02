#!/bin/bash
# Deploy Grimoire to Firebase Hosting → https://cozy-craft-coven-grimoire.web.app
# Usage: bash deploy-grimoire.sh
set -e

PROJ="C:/Users/mmp78/aphelion/projects/grimoire"

echo "1/2 Publishing Release build (root path — no base-path property)..."
dotnet publish "$PROJ/Grimoire/Grimoire.csproj" -c Release -f net10.0-browserwasm > /dev/null

echo "2/2 Deploying to Firebase Hosting..."
cd "$PROJ" && npx -y firebase-tools@latest deploy --only hosting --project cozy-craft-coven-grimoire

echo "Live: https://cozy-craft-coven-grimoire.web.app"
