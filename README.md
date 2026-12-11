# Ember Medical Call-out

A Windows desktop app for flight-simulation aeromedical flying. It puts you on 24/7 standby for the Ember Medical Falcon 8X fleet and pages you with random call-outs: callsigns, legs, local times, block times, cruise levels, crew and patients.

**[Download the latest Windows version](download/EmberMedicalCallout-Windows.zip)**: unzip it and run `Ember Medical Call-out.exe`.

## Live tracking page

`docs/track/` is published with GitHub Pages at https://jrcz97.github.io/Ember-Medical-Callout/track/. When "Share live tracking" is on, the app posts the aircraft position every 15 seconds to a private-by-obscurity ntfy.sh topic, and the page reads it (`?t=<topic>`). Turn it off in the app at any time.

## Live flight map (X-Plane 12 and SimBrief)

- X-Plane 12.1.1 or later has a web API on port 8086, turned on by default. The app connects to it automatically while X-Plane is running (Settings › Network in X-Plane must not have incoming traffic disabled).
- Enter your SimBrief username or Pilot ID in the sidebar, generate your flight in SimBrief, then press **Load SimBrief plan** to draw the route.
- Backup: if the web API can't be reached, the app can use the **XPUIPC** plug-in instead (Windows only). It starts a small bridge, `app/resources/helpers/xpuipc-helper.ps1`, in 32-bit Windows PowerShell, which reads FSUIPC offsets (position, altitude, heading, speeds, on-ground, ATC id) and passes them to the app. Choose Automatic, Web API or XPUIPC in the sidebar.
- The map uses free [OpenFreeMap](https://openfreemap.org) vector tiles (© OpenMapTiles, data from OpenStreetMap), drawn with MapLibre GL JS (BSD-3) inside Leaflet (BSD-2); licences are in `app/resources/vendor/`. It needs an internet connection and graphics acceleration (WebGL).

## Features

- Six aircraft: G-EMLN (London, Luton), G-EMNI (Northern Ireland, Belfast International), G-EMNW (North West, Manchester), G-EMSC (Scotland, Edinburgh), G-EMWL (Wales, Cardiff) and G-EMED (National, Cambridge)
- Patient transfers, repatriations (including long-distance with crew rest), organ transport and neonatal transfers
- Standby mode: random call-outs at Quiet, Normal, Busy or Urgent frequency, with a Windows notification and pager tone
- 15 minutes to accept or decline; an accepted job blocks new call-outs until every leg is flown and the mission is completed
- Runs in the system tray when the window is closed
- Shift log with CSV export, tasking brief copy and SimBrief links
- Automatic updates from this repository

## How updates work

The app reads `update/update_manifest.json` from this repository at start-up and every 3 hours. When its `version` is newer than the installed one, it downloads `update/resources.neu`, replaces its own copy and asks you to restart. The repository must stay **public** so the app can read these files without signing in.

## Making a release

1. Change the app in `app/resources/`.
2. In `app/neutralino.config.json`, raise the internal `version` (1.x.0, it must always go up so installed copies update) and set `globalVariables.DISPLAYVER` to the release shown to users (0.0x).
3. Run `scripts/build.sh "What changed"` (needs Node.js and `npm i -g @neutralinojs/neu`).
4. Commit and push. Installed apps pick the update up automatically.

Only the app's resources update automatically. A new Neutralino runtime (the .exe) needs the full download again.

## Layout

| Path | What it is |
| --- | --- |
| `app/` | Neutralino project: config and the app's HTML, fonts and icons |
| `tools/` | Icon and script that put the Ember Medical icon and version details on the .exe |
| `scripts/build.sh` | Builds a release and writes the update files |
| `update/` | Files the auto-updater reads |
| `download/` | Full Windows download |

For flight simulation only. Aircraft, callsigns, people and medical details are invented; hospital names are real places used as destinations. Fonts: Barlow and Inter (SIL Open Font License). Built with [Neutralinojs](https://neutralino.js.org).
