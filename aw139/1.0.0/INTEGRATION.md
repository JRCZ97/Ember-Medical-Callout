# Ember Air Ambulance · AW139 1.0.0

This Windows x64 build adds the Ember cabin to an existing X-Rotors AW139 v5.05 for X-Plane 12. It includes the captain iPad, crew tablet, medical displays, patient transfers, ground responses, accident scenes and the **Ember Medical LN-EMH** air ambulance livery. The simulator and the original aircraft are separate prerequisites.

## Wire the Install button

1. Ship **Ember-AW139-Setup.exe** as a file in the app's trusted installation directory. Verify it against the release digest. Node and Electron hosts can use the optional **ember-aw139.cjs** adapter. Any native host can call the executable directly.
2. On Install, run the executable once in the current user's desktop session with the two arguments `--silent` and `--install`. Pass arguments as an array, hide the console, disable the button and wait asynchronously for exit. No shell, administrator prompt, installer downloads, API key or patient data are needed. Avoid killing the process during installation.
3. Read one UTF-8 JSON object from stdout. Show its `message` and check both the exit code and `ok`. On success the installer has already verified the installed files. Let the user launch X-Plane and choose **Ember Medical LN-EMH** from this AW139's livery list.
4. If the host already knows the simulator root, append `--xp-root` and its absolute path. If more than one supported aircraft is found, offer the returned `candidates` and retry with `--aircraft` and the selected folder. No manual file copying is needed.

Example for a Node desktop host

```js
const { runAW139 } = require('./ember-aw139.cjs');
const result = await runAW139('install');
showMessage(result.message);
```

The adapter also provides `bindAW139Install({onClick, setBusy, showStatus, chooseAircraft, xpRoot})`. The first argument registers a click handler. The next two callbacks update the UI. The optional chooser receives an array of detected paths and returns one path or cancels. Expose only these actions and validated folder choices to the UI. The executable works independently of Node.

## Native interface

| Arguments | Behavior |
| --- | --- |
| `--silent --check` | Read-only discovery and compatibility check. A positive change count indicates work to do. |
| `--silent --install` | Back up, stage, patch, install and verify. Repeating the command skips matching files. |
| `--silent --verify` | Compare all 70 installed files with this release. |
| `--silent --restore` | Undo the last active transaction for this aircraft using the same release. |
| `--xp-root "D:\X-Plane 12"` | Restrict discovery to one simulator root. |
| `--aircraft "D:\X-Plane 12\Aircraft\Helicopters\AW139"` | Select an exact aircraft directory with any folder name under Aircraft. |

Double-clicking the EXE runs Install with a result dialog. The installer looks at the user's X-Plane 12 installation list and common local and Steam directories. It matches the aircraft by the supported AW139.acf checksum. It skips linked directories. The host must supply a normal writable local path for nonstandard installations. Quit X-Plane before making changes.

| Exit | Host response |
| --- | --- |
| 0 | Success. Check `changes` to distinguish a new installation from an already verified copy. |
| 2 | Correct the supplied action or paths. |
| 10 | Ask for the X-Plane 12 folder. |
| 11 / 12 | AW139 missing or unsupported. Install or select the supported aircraft. |
| 13 | Offer the compatible aircraft in `candidates`. |
| 14 | A linked path or user modification needs review. Preserve the user's files. |
| 15 | Ask the user to save the flight and close X-Plane, then retry. |
| 16 / 17 | Invalid package or installed file mismatch. Show the message and check the release. |
| 18 | Review the backup. For an interrupted installation, run Restore with this version and retry. |
| 19 | Review permissions, free space or file locks. The result reports rollback after a commit failure. |
| 20 | Wait for the other installer to finish. |

Additional fields include `code`, `version`, `action`, `aircraft`, `backup`, `checkedFiles` and `livery`. Paths are local to the user. Keep them out of remote analytics. JSON results for errors can also be read from stdout when the exit code is nonzero.

## What changes

The installer checks the original AW139.acf, then applies the tested panel, cockpit and interior patches to the existing aircraft. It replaces the passenger-seat object with the medical cabin and sets this aircraft's AviTab.json to an empty object for the Ember panel. It leaves the global AviTab plugin, ACF, preferences, other liveries and unrelated plugins in place. The package includes 50 plugin files, 11 aircraft object and texture files, eight LN-EMH files and one aircraft-specific configuration. The installation inventory lists the exact paths and target hashes.

Backups are kept under **Ember AW139 Backups** in the selected simulator root, outside Aircraft. Keep that folder and the matching installer. A rollback restores only files touched by that transaction. A clean installation restores the original cabin. An upgrade from the matching previous build restores the previous plugin. Changed files are protected. The installer requires sufficient space for staged files, originals and a 64 MiB reserve.

## Mission connection and acceptance test

Installation leaves account settings alone. For live simulator missions run Ember Group Services locally with **Aircraft data API** enabled. A new user can copy their own key or local address and tap **Use copied key** on the crew tablet. Existing credentials remain in the user's profile. Never distribute keys in command arguments, downloads or logs.

The current ground reader expects the existing Windows **Ember Group Services.exe** local service on loopback port 38517. It reads the local mission API and can use the matching selection from the app's local save for a landing zone. If the service name, save layout or mission contract changes, retest the integration. The installer does not change the Ember app or submit mission updates.

1. Select the AW139 and **Ember Medical LN-EMH**. Confirm the panel tablet and medical cabin are visible.
2. At a parked aircraft use a captain scene demo or a live Ember pickup. Load the patient and bring the tray completely inside. Open **Vitals** on the Panasonic.
3. Check for moving traces on the transport monitor, overhead display, ventilator and crew tablet. Try a night pickup. A disconnected sensor, lost link, standby or hold should affect its own channel.
4. Transfer the patient out or stop the demo. Check for cleared readings. Repeat on the opposite side. Verify the cabin simulation does not create a training chart for the mission.

Readings are generated locally for simulation. The mission API does not provide measured patient vitals. The offline tests cover both rails, five scene demos, transfer events, animation, channel controls and file installation. In-simulator acceptance is pending.

## Before public release

This is an unsigned developer build. Review rights for the aircraft modifications, artwork and bundled models before distribution. Sign the executable with the publisher's normal Windows signing process and refresh the checksum file and the adapter's pinned digest after signing. Test on a clean supported simulator and aircraft installation. The aircraft, personal configuration, backups, mission data and credentials are excluded from the handoff.

