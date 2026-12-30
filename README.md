# Jellyfin App Guide

A public page at `https://your-jellyfin/guide` that shows your users how to watch on their own devices: pick a device, then follow a few short steps. No sign-in is needed to read it.

- **A guide for every device:** iPhone and iPad, Android, Apple TV, Android TV and Google TV, Fire TV, Roku, Samsung, LG, Xbox, and Windows, Mac and Linux. The page opens on the visitor's own device. Link straight to one with `/guide?device=roku` (all the links are [below](#link-to-one-device)).
- **Your recommended apps:** each way to watch is an option people click to see its steps, with the first marked as recommended. Every device starts with an app. Change it, add alternatives or hide a device from **Dashboard → Jellyfin App Guide**; the steps are written around whatever you pick.
- **Your server's name:** the steps use the name from **Dashboard → General**, or "Jellyfin" if none is set.
- **Website as an app:** on iPhone, iPad and Android, adding your Jellyfin website to the home screen is the recommended option, with an **Add to home screen** button. On Android it installs the web app when the browser allows it; on iPhone and iPad, which don't let websites do that, it shows the taps to finish. You can turn it off.
- **Quick Connect:** if it's on for your server, TVs and consoles get two ways to sign in, with a button to enter the code from the TV. Phones and computers get a **Sign in with a code instead** option. If it's off, the guide only mentions passwords.
- **Sign-in link (optional):** adds a "How to watch on your devices" link to the sign-in page's login disclaimer. Anything else in the disclaimer is kept.
- **Links in other plugins (optional):** tick a place in the settings and the guide adds its own link there; untick it and the link is taken out again. Nothing else in those plugins' settings changes.
  - Sidebar menu, through [Tabs and Menus](https://github.com/kylerobi/jellyfin-plugin-tabs-and-menus)
  - Approval email and welcome guide, through [Account Requests](https://github.com/kylerobi/jellyfin-plugin-account-requests)
- **After an invite (optional):** [Wizarr Invites](https://github.com/kylerobi/jellyfin-plugin-wizarr) can open the guide from Wizarr's setup steps or instead of them. Choose which in that plugin's settings, on the Sign-in and setup tab.
- **Custom CSS:** the page uses Jellyfin's default dark look. Custom CSS is added after it; the quickest way is to change the variables on `html:root` (`--bg --box --card --field --line --fg --dim --acc --acc2 --on-acc --radius --btn-radius`). [examples/sign-in-screen.css](examples/sign-in-screen.css) puts the server's splash image behind a dark box with green buttons. Anyone who opens the guide can read the CSS.

The page works without scripts; one small script adds the Copy button and scrolls to the steps on a phone. Everything you type in the settings is HTML-escaped.

## Screenshots

Screenshots are from a stock Jellyfin 12.4 server called "My Media Server", with no custom CSS.

<p align="center">
  <img src="docs/screenshots/guide-computer.png" width="560" alt="The guide on a computer: a grid of ten devices with Roku chosen, and three steps for the recommended app">
  <img src="docs/screenshots/guide-phone.png" width="260" alt="The guide on a phone, opened on iPhone and iPad">
</p>

Adding the website to a phone's home screen, with **Show me where** opened (iPhone, then Android):

<p align="center">
  <img src="docs/screenshots/iphone-steps.png" width="260" alt="iPhone steps: open the server in Safari, then tap the menu button, with a drawn phone screen showing where it is">
  <img src="docs/screenshots/android-steps.png" width="260" alt="Android steps: open the server in Chrome, then tap the menu, with a drawn phone screen showing where it is">
</p>

The settings page, and the links it can add to the sign-in page and the sidebar menu:

<p align="center">
  <img src="docs/screenshots/settings.png" width="640" alt="Dashboard → Jellyfin App Guide: heading, the recommended apps for each device, and the places to add a link to the guide">
</p>

<p align="center">
  <img src="docs/screenshots/sign-in-link.png" width="420" alt="The Jellyfin sign-in page with a How to watch on your devices link">
  <img src="docs/screenshots/sidebar-link.png" width="400" alt="The Jellyfin sidebar menu with a Get the apps link">
</p>

## Install

1. In Jellyfin, open **Dashboard → Plugins → Repositories**, click **+** and add:
   - Name: `KyleRobi`
   - URL: `https://raw.githubusercontent.com/kylerobi/jellyfin-plugin-repo/main/manifest.json`
2. Open the plugin **Catalog**, install **Jellyfin App Guide** (under *General*) and restart Jellyfin.

Requires Jellyfin 12 or newer.

**Tabs and Menus:** Jellyfin App Guide is meant to run together with [Tabs and Menus](https://github.com/kylerobi/jellyfin-plugin-tabs-and-menus). If that plugin is missing, the settings page offers to install it; if you still have Custom Tabs, it offers to replace it and keeps your tabs and settings. Jellyfin App Guide works without it too.

## Set it up

Every device has an app and steps already, so the guide works as soon as it's installed.

1. Open **Dashboard → Jellyfin App Guide** and press **Save and open guide** to see it.
2. If people reach your server at a different address from the one you use, enter it under **Custom CSS and server address**. It's the address the guide tells people to type into their apps.
3. Click a device to change its apps. The first app is the recommended one.
4. Under **Where people find the guide**, tick the places that should link to it, then save.

## Link to one device

Send someone straight to their steps, for example `https://your-jellyfin/guide?device=roku`:

| Device | Link |
| --- | --- |
| iPhone and iPad | `/guide?device=iphone` |
| Android phone and tablet | `/guide?device=android` |
| Apple TV | `/guide?device=appletv` |
| Android TV and Google TV | `/guide?device=androidtv` |
| Fire TV | `/guide?device=firetv` |
| Roku | `/guide?device=roku` |
| Samsung TV | `/guide?device=samsung` |
| LG TV | `/guide?device=lg` |
| Windows, Mac and Linux | `/guide?device=computer` |
| Xbox | `/guide?device=xbox` |

`/guide?joined=1` adds a line at the top saying the person's account is ready, which suits a sign-up page that sends people to the guide:

<p align="center">
  <img src="docs/screenshots/after-joining.png" width="260" alt="The guide with a line at the top: Your My Media Server account is ready. Set up your devices below.">
</p>

## Good to know

- **It's public.** Anyone who can open your Jellyfin address can read the guide, including your server's name and address, your app choices and your custom CSS. It shows no users, libraries or media.
- **HTTPS matters on phones.** Android browsers only install a web app from an `https://` address. Over plain `http://`, people get a normal shortcut.
- **Base URL:** if your Jellyfin uses one, such as `/jellyfin`, the guide is at `/jellyfin/guide`.
- **App stores change.** The built-in links and steps are updated with the plugin. A device you've edited keeps your version until you press **Restore default apps**.

## Compatibility

- **Required:** Jellyfin 12 or newer. No other plugin is needed.
- **Optional plugins:** [Tabs and Menus](https://github.com/kylerobi/jellyfin-plugin-tabs-and-menus) 2.1 or newer, or the older Custom Menu Links (a link to the guide in the sidebar), [Account Requests](https://github.com/kylerobi/jellyfin-plugin-account-requests) (a link in the approval email and welcome guide) and [Wizarr Invites](https://github.com/kylerobi/jellyfin-plugin-wizarr) (open the guide after someone joins). Each is switched on from the settings page, in "Where people find the guide". Nothing breaks if one isn't installed.
- **Tested with:** Jellyfin 12.4 in Docker, alone and together with every other plugin in the KyleRobi catalog at the time (12 plugins), a real Wizarr and a test mail server; the settings page, the guide, the sign-in link, the sidebar link, the approval email and the invite flow all worked. The "Add to home screen" button was tried on a real iPhone. Not tested: KefinTweaks, a custom Jellyfin theme beyond the example CSS in this repository, Seerr, real TVs and set-top boxes.

## Security

- `/guide` is public on purpose, so people can read it before they have an account. It shows only what you type into the settings page and the built-in app list; it shows nothing about your libraries or users.
- Everything an administrator types into the settings is HTML-encoded, and links are only used if they start with `http://` or `https://`.
- The page works without scripts; one small script adds the Copy button and scrolls to the steps on a phone.
- The settings page and the "Where people find the guide" changes need an administrator. When you tick a place, the plugin adds its own link to the other plugin's settings (or the sign-in text) and removes only that link when you untick it. The sign-in link only touches the text between its own markers.
- It makes no requests to other servers.

## Troubleshooting

- **The guide shows the wrong address:** enter your public address under **Custom CSS and server address**. Left blank, the guide uses the address it was opened on.
- **The steps say "Jellyfin" instead of your server's name:** set the name in **Dashboard → General**.
- **A place under "Where people find the guide" can't be ticked:** the plugin it needs isn't installed, or needs an update. The note under it says which.
- **There's no Add to home screen button:** it only appears on a phone or tablet, at your server's public address. The steps under it work without the button.
- **Quick Connect isn't mentioned:** turn it on in **Dashboard → General**. The guide follows that setting straight away.

## Updating and uninstalling

- Updates show up in the plugin catalog, and Jellyfin's **Update Plugins** scheduled task can install them for you. Restart Jellyfin after an update.
- To try new versions early, also add `https://raw.githubusercontent.com/kylerobi/jellyfin-plugin-repo/main/manifest-beta.json` as a second repository named `KyleRobi Beta`. Beta versions can have bugs; the next full release replaces them.
- **Before uninstalling**, untick the places under **Where people find the guide** and save, so those links are taken out. If Wizarr Invites uses the guide, set its **After someone joins** choice back too.

## Build

`./build.sh` builds with the .NET 10 SDK image into `dist/`.
