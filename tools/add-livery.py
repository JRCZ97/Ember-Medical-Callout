#!/usr/bin/env python3
"""Add or update a Falcon 8X livery in the repo's livery feed.

    python3 tools/add-livery.py "<livery folder>" --reg EI-EMD --name "Spirit of the Emerald Isle" \
        [--kind base|relief|special] [--notes "What changed"]

Packs the folder into liveries/packs/<REG>.zip (the zip holds the folder itself, so it
extracts straight into X-Plane's liveries folder), makes a preview from the livery icon,
and updates liveries/index.json. The version goes up only when the files have changed.
Every copy of Ember Medical Call-out with the livery manager set up picks it up from there.
"""
import argparse, datetime, hashlib, json, os, sys, zipfile
from PIL import Image

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
LIV = os.path.join(ROOT, "liveries")
SKIP = {"ember-livery.json", ".DS_Store", "Thumbs.db", "desktop.ini"}


def pack(src, out):
    top = os.path.basename(os.path.normpath(src))
    files = []
    for d, dirs, names in os.walk(src):
        dirs.sort()
        for n in sorted(names):
            if n not in SKIP:
                files.append(os.path.join(d, n))
    tmp = out + ".tmp"
    with zipfile.ZipFile(tmp, "w", zipfile.ZIP_DEFLATED, compresslevel=6) as z:
        for f in files:
            arc = top + "/" + os.path.relpath(f, src).replace(os.sep, "/")
            zi = zipfile.ZipInfo(arc, (2024, 1, 1, 0, 0, 0))   # fixed dates: same files -> same zip -> same checksum
            zi.compress_type = zipfile.ZIP_DEFLATED
            zi.external_attr = 0o644 << 16
            with open(f, "rb") as fh:
                z.writestr(zi, fh.read())
    os.replace(tmp, out)
    return len(files)


def sha256(p):
    h = hashlib.sha256()
    with open(p, "rb") as f:
        for b in iter(lambda: f.read(1 << 20), b""):
            h.update(b)
    return h.hexdigest()


def main():
    a = argparse.ArgumentParser()
    a.add_argument("folder"); a.add_argument("--reg", required=True); a.add_argument("--name", required=True)
    a.add_argument("--kind", default="base", choices=["base", "relief", "special", "milestone", "group"]); a.add_argument("--key", default="", help="unique id when one registration has several liveries, e.g. G-EMED-BRAILLE"); a.add_argument("--notes", default="")
    o = a.parse_args()
    src = os.path.abspath(o.folder)
    if not os.path.isdir(os.path.join(src, "objects")):
        sys.exit("That doesn't look like an X-Plane livery folder (no objects/ folder).")
    os.makedirs(os.path.join(LIV, "packs"), exist_ok=True); os.makedirs(os.path.join(LIV, "previews"), exist_ok=True)
    reg = o.reg.upper(); key = (o.key or reg).upper()
    zp = os.path.join(LIV, "packs", key + ".zip")
    n = pack(src, zp)
    icon = next((os.path.join(src, f) for f in sorted(os.listdir(src)) if f.lower().endswith("_icon11.png")), None)
    prev = None
    if icon:
        im = Image.open(icon).convert("RGB"); im.thumbnail((640, 360)); prev = f"liveries/previews/{key}.jpg"
        im.save(os.path.join(ROOT, prev), quality=84)
    ip = os.path.join(LIV, "index.json")
    idx = json.load(open(ip)) if os.path.exists(ip) else {"aircraft": "Dassault Falcon 8X", "sim": "X-Plane 12", "liveries": []}
    sha = sha256(zp); now = datetime.date.today().isoformat()
    cur = next((x for x in idx["liveries"] if x.get("key", x["reg"]) == key), None)
    entry = {"id": os.path.basename(src), "key": key, "reg": reg, "name": o.name, "kind": o.kind,
             "file": f"liveries/packs/{key}.zip", "size": os.path.getsize(zp), "sha256": sha, "files": n,
             "preview": prev, "added": now, "updated": now, "version": 1, "notes": o.notes or "First release"}
    if cur:
        entry["added"] = cur.get("added", now)
        if cur.get("sha256") == sha and cur.get("id") == entry["id"]:
            entry.update(version=cur["version"], updated=cur["updated"], notes=cur.get("notes", ""))
        else:
            entry["version"] = cur["version"] + 1; entry["notes"] = o.notes or "Updated"
            if cur.get("id") != entry["id"]: entry["replaces"] = cur["id"]   # renamed folder: the app removes the old one
        idx["liveries"][idx["liveries"].index(cur)] = entry
    else:
        idx["liveries"].append(entry)
    idx["liveries"].sort(key=lambda x: ({"base": 0, "special": 1, "milestone": 1.5, "relief": 2, "group": 3}.get(x["kind"], 9), x["reg"], x.get("key", "")))
    idx["updated"] = datetime.datetime.now(datetime.timezone.utc).strftime("%Y-%m-%dT%H:%M:%SZ")
    json.dump(idx, open(ip, "w"), indent=2); open(ip, "a").write("\n")
    print(f"{key}: v{entry['version']}, {n} files, {entry['size'] / 1e6:.1f} MB")


if __name__ == "__main__":
    main()
