# NEXUS Market Intelligence

Windows desktop application for monitoring public FunPay offers, comparing supplier catalog data from PlayGate B2B, and tracking the store's own sales.

## Releases and updates

The application checks the latest GitHub Release and offers an in-app Update action. Source-launched installations receive NEXUS-Source.zip; packaged Windows installations receive NEXUS-Windows-x64.zip.

The first 1.0.0 source-launcher build has an updater guard. Use the one-time NEXUS-Enable-Auto-Updates.zip asset from the first release to enable in-app updates. This patch replaces only the updater module and update-button handler; it does not reinstall the app or touch the data stored under %APPDATA%\NEXUS.

## Build source

The versioned application source snapshot is stored at source/NEXUS-Desktop-Source.zip. GitHub Actions expands it, runs tests, builds the Windows executable and publishes versioned release assets whenever the source snapshot is updated with a new VERSION.

## Local data

API keys, settings, SQLite data and logs are kept outside release packages. Do not commit .env, data/, or credentials.
