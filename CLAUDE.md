# Working on this repository

Jellyfin plugin (C#, `Jellyfin.Plugin.AppGuide/`) that serves a public app guide at `/guide` (pick a device, follow the steps; add-to-home-screen steps for phones) and can add a link to the sign-in page. Targets **Jellyfin 12 / .NET 10 only**. See README.md.

## Test builds before pull requests

The maintainer tests every change on their own server **before** a PR is opened, through the beta catalog (no zip files):
1. Commit on the working branch and push. **Don't open a PR yet.**
2. Ask the maintainer, then push the same commit to `beta`. The workflow publishes `beta-<version>` and adds it to `manifest-beta.json` (KyleRobi Beta catalog). Tell them the version and what to test.
3. Open the PR only after they confirm it works.

Test builds are numbered `<latest release>.<100 + commit count>` (`0.1.0.<n>` before the first release). Install the SDK with `apt-get update && apt-get install -y dotnet-sdk-10.0` if needed.

## Notes

- `GuidePage.Render` builds the whole page; every admin-supplied value must be HTML-encoded, and links only if http/https.
- The settings page must work in a real Jellyfin before any beta: load it, save, reload, and press **Save and open guide** (Docker `jellyfin/jellyfin:latest`, Playwright). Compiling does not catch script errors in `Web/configPage.html`.
- `Api/Devices.cs` holds the devices, their built-in apps and the browser detection. Settings only store what differs from the built-in values, so defaults can improve in an update.
- `OtherPlugins` puts guide links into other plugins' settings by reflection (their assembly name, `Plugin.Instance` or `CustomTabsPlugin.Instance`, and the settings `MenuLinks` of Tabs and Menus, `Links` of the older Custom Menu Links, `ApproveBody`, `WelcomeSteps`), so renaming those breaks it. It adds on save and at startup, and removes only when a box goes from ticked to unticked; removing must give back the exact earlier settings.
- Wizarr Invites has its own `GuideMode` setting; it finds this plugin by its assembly name and sends people who just joined to `/guide?joined=1`, which adds the "account is ready" line. Keep both.
- `LoginLink` only touches the text between its own markers in the login disclaimer.
- **Add to home screen**: the guide links `/guide/app.webmanifest` (Jellyfin's own manifest with the server's name and its own id), so adding the guide page adds Jellyfin. The button only shows on the visitor's own phone and only at the address the guide gives out (`data-site`). iOS has no install API and `navigator.share` doesn't offer Add to Home Screen, so it opens a sheet with the taps left; where Safari keeps Share differs by iOS version and tab layout, so the steps cover each. `Api/PhonePictures.cs` draws the "Show me where" iPhone and Android screens as SVG.
- The page is served by `AppGuideController` (`[AllowAnonymous]`, route `guide`).

## Releases

- v0.x are betas (KyleRobi Beta catalog); v1.0.0 is the first production release.
- Releases happen after the PR is merged, from the latest `main`, with the **Publish release** button, only after asking the maintainer and getting a yes each time:
  `gh api -X POST repos/kylerobi/jellyfin-plugin-app-guide/actions/workflows/build.yml/dispatches -f ref=main -f 'inputs[release_version]=X.Y.Z' -f 'inputs[changelog]=What changed, for people updating'`
- Never delete or recreate a release after the workflow ran; never edit `manifest.json` by hand except to remove a broken entry or reword a changelog. A release's version can't be reused.
- After any beta or release, refresh the catalog: `gh api -X POST repos/kylerobi/jellyfin-plugin-repo/actions/workflows/update-catalog.yml/dispatches -f ref=main`.
- Changelogs are for users, in plain words (`Changelog:` lines in commit messages; `Changelog: none` to skip).

## Tabs and Menus notice

The settings page starts with a notice that asks for the Tabs and Menus plugin (`needsTabsAndMenus`). Every plugin of the catalog has the same block; its source is `docs/needs-tabs-and-menus.html` in jellyfin-plugin-tabs-and-menus. Change it there first, then copy it.
