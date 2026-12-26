# Jellyfin App Guide

A public page at `https://your-jellyfin/guide` that shows your users how to watch on their own devices: pick a device, follow three short steps. No sign-in is needed to read it.

- **A guide for every device:** iPhone and iPad, Android, Apple TV, Android TV and Google TV, Fire TV, Roku, Samsung, LG, Xbox, and Windows, Mac and Linux. The page opens on the visitor's own device. Link straight to one with `/guide?device=roku` (`iphone`, `android`, `appletv`, `androidtv`, `firetv`, `roku`, `samsung`, `lg`, `computer`, `xbox`).
- **Your recommended apps:** each way to watch is an option people click to see its steps, with the first marked as recommended. Every device starts with an app. Change it, add alternatives or hide a device from **Dashboard → Jellyfin App Guide**; the steps are written around whatever you pick.
- **Your server's name:** the steps use the name from **Dashboard → General**, or "Jellyfin" if none is set.
- **Website as an app:** on iPhone, iPad and Android, adding your Jellyfin website to the home screen is the recommended option, with an **Add to home screen** button. On Android it installs the web app when the browser allows it; on iPhone and iPad, which don't let websites do that, it shows the taps to finish. You can turn it off.
- **Quick Connect:** if it's on for your server, the TV guides explain how to sign in without typing a password on the remote.
- **Sign-in link (optional):** adds a "How to watch on your devices" link to the sign-in page's login disclaimer. Anything else in the disclaimer is kept.
- **Links in other plugins (optional):** tick a place in the settings and the guide adds its own link there; untick it and the link is taken out again. Nothing else in those plugins' settings changes.
  - Sidebar menu, through [Custom Menu Links](https://github.com/kylerobi/jellyfin-plugin-custom-menu-links)
  - Approval email and welcome guide, through [Account Requests](https://github.com/kylerobi/jellyfin-plugin-account-requests)
- **After an invite (optional):** [Wizarr Invites](https://github.com/kylerobi/jellyfin-plugin-wizarr) can open the guide from Wizarr's setup steps or instead of them. Choose which in that plugin's settings, on the Sign-in and setup tab.

- **Custom CSS:** the page uses Jellyfin's default dark look. Custom CSS is added after it; the quickest way is to change the variables on `html:root` (`--bg --box --card --field --line --fg --dim --acc --acc2 --on-acc --radius --btn-radius`). [examples/sign-in-screen.css](examples/sign-in-screen.css) puts the server's splash image behind a dark box with green buttons. Anyone who opens the guide can read the CSS.

The page works without scripts; one small script adds the Copy button and scrolls to the steps on a phone. Everything you type in the settings is HTML-escaped.

## Install

1. In Jellyfin, open **Dashboard → Plugins → Repositories**, click **+** and add:
   - Name: `KyleRobi`
   - URL: `https://raw.githubusercontent.com/kylerobi/jellyfin-plugin-repo/main/manifest.json`
2. Open the plugin **Catalog**, install **Jellyfin App Guide** (under *General*) and restart Jellyfin.

Requires Jellyfin 12 or newer. If you added links to the guide, untick them and save before uninstalling, so they're removed.

## Build

`./build.sh` builds with the .NET 10 SDK image into `dist/`.
