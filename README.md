# NewsGen

A .NET 10 Blazor WebAssembly Progressive Web App (PWA) that aggregates free public RSS news feeds and displays them as a clean, refreshable list of headlines.

## Features

- Pulls from free public RSS feeds (BBC News, BBC World, Al Jazeera, The Guardian World)
- Sorts items by publication date (newest first)
- Clickable headlines that open the original article
- Refresh button
- PWA support (installable, offline-capable service worker)
- Runs entirely in the browser (Blazor WebAssembly)

## Feeds used

- BBC News: `https://feeds.bbci.co.uk/news/rss.xml`
- BBC World: `https://feeds.bbci.co.uk/news/world/rss.xml`
- Al Jazeera: `https://www.aljazeera.com/xml/rss/all.xml`
- The Guardian World: `https://www.theguardian.com/world/rss`

## Prerequisites

- .NET 10 SDK

## Run locally

```bash
dotnet run
```

Then open the URL shown in the console (typically `https://localhost:7xxx`).

## Publish as PWA

```bash
dotnet publish -c Release
```

The published output in `bin/Release/net10.0/publish/wwwroot` can be hosted on any static web host. The service worker and manifest enable install-to-home-screen behavior.

## Notes

- CORS is not an issue because the browser fetches the RSS feeds directly.
- Some feeds may occasionally fail; the app continues with the others.
- Icons (`icon-192.png`, `icon-512.png`) should be added to `wwwroot` for a complete PWA experience.
- This project uses only free, public RSS endpoints. Always respect the source publishers' terms and link back to original articles.
