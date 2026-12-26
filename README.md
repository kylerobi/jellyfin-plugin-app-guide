# Jellyfin App Guide

A public page at `https://your-jellyfin/guide` that tells your users which Jellyfin apps you recommend and how to add your website to a phone or tablet's home screen. No sign-in is needed to read it.

- **Recommended apps:** you choose them from **Dashboard → Jellyfin App Guide**, one per line as `Name | Devices | Link | Note` (Link and Note are optional). Left empty, a built-in list is shown (Jellyfin for Android, Swiftfin, Infuse, Jellyfin for Android TV, Jellyfin Desktop). Only `http` and `https` links become buttons.
- **Add to home screen:** step-by-step instructions for iPhone and iPad (Safari) and Android (Chrome), with your server address.
- **Sign-in link (optional):** adds a "Which app should I use?" link to the sign-in page's login disclaimer. Anything else in the disclaimer is kept.

The page is plain HTML with no scripts, follows the visitor's light or dark setting, and shows only what you typed in the settings. Everything is HTML-escaped.

## Install

1. In Jellyfin, open **Dashboard → Plugins → Repositories**, click **+** and add:
   - Name: `KyleRobi`
   - URL: `https://raw.githubusercontent.com/kylerobi/jellyfin-plugin-repo/main/manifest.json`
2. Open the plugin **Catalog**, install **Jellyfin App Guide** (under *General*) and restart Jellyfin.

Requires Jellyfin 12 or newer. If you used the sign-in link, untick it and save before uninstalling, so the link is removed.

## Build

`./build.sh` builds with the .NET 10 SDK image into `dist/`.
