# Ember Group liveries (X-Plane 12, Dassault Falcon 8X)

This folder is the livery feed for the **Liveries** tab in Ember Medical Call-out.
Every copy of the app with an install folder set checks `index.json` at start-up and
every 3 hours, then installs new liveries and updates changed ones automatically.

- `index.json` lists each livery: folder name, registration, version, size and SHA-256 checksum
- `packs/<REG>.zip` holds the livery folder itself, ready to unpack into the aircraft's `liveries` folder
- `previews/<REG>.jpg` is the picture shown in the app

## Adding or updating a livery

```
python3 tools/add-livery.py "<livery folder>" --reg G-EXXX --name "Spirit of ..." [--kind base|relief|special] [--notes "What changed"]
git add liveries && git commit -m "Livery: G-EXXX" && git push
```

The version goes up only when the files change, so re-running it is harmless.
If the folder name changes, the app removes the old folder after installing the new one.
