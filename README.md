# NEXUS Market Intelligence

NEXUS is a Windows desktop application for monitoring public FunPay offers, comparing PlayGate B2B supplier catalog data, calculating indicative margins, and tracking the store's own confirmed sales.

## In-app updates

The application checks the latest GitHub Release and offers an **Обновить** action. Source-launched installations (the current run_desktop.bat setup) download NEXUS-Source.zip. Packaged Windows installations can use NEXUS-Windows-x64.zip when that asset is published.

The original 1.0.0 source launcher contains a guard that disables source-mode self-updating. It needs a one-time bootstrap patch to enable the updater. The bootstrap changes only desktop_main.py and nexus/updater.py; it does not reinstall the application or alter the database, PlayGate API key, settings, or virtual environment. Once enabled, future source updates are installed from the in-app button.

## Release pipeline

GitHub Actions verifies the source update package and publishes a versioned release. The source update archive is kept under release assets in split Base64 parts so it can be assembled and SHA-256 verified by the workflow.

## Local data and secrets

Never commit .env, API keys, data/, SQLite databases, sales history, or logs. User data is stored outside the release assets and must be preserved during updates.
