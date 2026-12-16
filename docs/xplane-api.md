# Ember Medical aircraft data API

Ember Group Services can publish the current mission as JSON so that an X-Plane aircraft, plug-in or script can read it: the mission and its legs, patients and medical crew, the route with coordinates, and a short status summary.

## Turning it on

1. In Ember Group Services, open **Settings › Simulator** and switch on **Aircraft data API (for X-Plane)**.
2. The app shows your **key** (it starts with `emk_`) and the **address**. Use **Copy key** or **Copy address** to paste them into your aircraft or plug-in.
3. **New key** makes a fresh key; anything using the old key then gets `404 Not Found` until you give it the new one.

The API only answers on this computer (`127.0.0.1`), and only while Ember Group Services is running (in the window or in the tray).

## Address

```
http://127.0.0.1:38517/api/v1/<your key>/<endpoint>
```

The key is part of the address. A wrong or old key returns `404`. All responses are `application/json` and are refreshed every few seconds while something changes, and at least once a minute.

| Endpoint | What it holds |
|---|---|
| `status.json` | Pilot, a summary of the current mission (reference, title, aircraft, current callsign and leg, from/to, number of patients) and the simulator link (connected, latitude, longitude, on the ground, tail number) |
| `mission.json` | The full current mission, or `"mission": null` when there is none |
| `patients.json` | Patients, medical crew, medical equipment needed, oxygen plan and ground ambulance transfers |
| `route.json` | Every airport on the route in order (`points`) and each leg with coordinates, distance, cruise level, times and status |
| `index.json` | The list of endpoints |

The *current mission* is the one you are flying; if none is active, it is the call-out waiting for an answer.

## mission.json

```json
{
  "updated_utc": "2026-12-16T20:51:40.652Z",
  "mission": {
    "ref": "EMM-LN-261216-0001",
    "status": "active",                       // "active" or "offered"
    "type": "pt",
    "title": "Patient transfer",
    "division": "medical",                    // medical, aviation, defence or heli
    "priority": 2,
    "night": true,
    "aircraft": {"reg": "G-EMLN", "name": "London", "base": "EGGW", "icao_designator": "EMV"},
    "client": "",
    "callsigns": ["EMV252", "EMV253"],
    "current_leg": 1,                         // null until the mission is accepted
    "legs": [
      {
        "leg": 1,
        "callsign": "EMV252",
        "from": {"icao": "EGGW", "name": "London Luton", "city": "Luton", "country": "United Kingdom", "lat": 51.875, "lon": -0.368, "runway_m": 2162},
        "to":   {"icao": "EGHH", "name": "Bournemouth", "city": "Bournemouth", "country": "United Kingdom", "lat": 50.7805, "lon": -1.8396, "runway_m": 2272},
        "depart_utc": "2026-12-16T21:35:00.000Z",
        "arrive_utc": "2026-12-16T22:15:00.000Z",
        "block_min": 40,
        "cruise_fl": 200,
        "distance_nm": 86,
        "status": "current",                  // flown, current or planned
        "purpose": "Flight doctor and nurse flown to Bournemouth to collect a patient with a broken hip",
        "on_board": [{"title": "Mrs", "name": "Priya Venkatesh", "age": 51, "role": "Flight doctor"}]
      }
    ],
    "patients": [{"title": "Mr", "name": "Neil Cooper", "age": 54, "role": "Patient", "first_leg": 2, "details": "Transfer of a patient with a broken hip …"}],
    "medical_crew": [{"title": "Mrs", "name": "Priya Venkatesh", "role": "Flight doctor"}],
    "equipment": ["ecmo"],
    "oxygen": {"flow": 4, "litres": 520, "extra": 0, "kg": 0, "refill": false, "vent": false},
    "ground_transfers": [{"airport": "EGGW", "direction": "to", "hospital": "Lister Hospital, Stevenage", "transport": "Critical-care ambulance", "minutes": 25}],
    "fuel_stops": [],
    "notes": []
  }
}
```

## Example: FlyWithLua

FlyWithLua NG ships with LuaSocket and a JSON library, so a script can poll the API:

```lua
local http = require("socket.http")
local json = require("json")          -- FlyWithLua NG's bundled json.lua (or dkjson)

local KEY  = "emk_paste_your_key_here"
local BASE = "http://127.0.0.1:38517/api/v1/" .. KEY .. "/"

local ember = nil
function ember_poll()
  local body, code = http.request(BASE .. "status.json")
  if code == 200 and body then ember = json.decode(body) end
end
do_sometimes("ember_poll()")         -- every 10 seconds

function ember_draw()
  if ember and ember.mission then
    local m = ember.mission
    draw_string(50, 50, m.callsign .. "  " .. m.from .. " - " .. m.to .. "  " .. m.title, "white")
  end
end
do_every_draw("ember_draw()")
```

Keep the polling to every few seconds at most; the files only change every few seconds anyway.
