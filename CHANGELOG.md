# Changelog

Versions are numbered 0.0x, where x is the release number. (The app keeps an internal
version, 1.x.0, so that copies installed before the change still update automatically.)

## 1.37

- **Norway's Air Ambulance now covers the whole country.** 90 real places across Norway and Svalbard have been added for LN-EMH: 46 major incidents, 24 scene responses, 15 searches and 5 hoist rescues. Each has an incident that fits it, such as a pile-up on Strynefjellet, an avalanche above Trollfjord or a search on a Svalbard glacier. Patients and call-outs are made up.
- **21 rescue bases.** Each call starts at the closest one, from HEMS Arendal to SAR Longyearbyen, and the helicopter waits at the nearest base afterwards.
- **17 more hospitals,** from Kirkenes and Tromsø to Longyearbyen. Patients go to a trauma centre when one is close enough, otherwise to the nearest hospital.
- **Hospital transfers, blood and organ runs** across the country, including blood from Harstad and organs to Rikshospitalet.
- **New Area choice on the HEMS desk** for LN-EMH: All of Norway, or Near the helicopter to stay within about 120 nm.
- Landing sites now show their coordinates.
- Corrected the positions of 11 Norwegian hospital helipads.
- Places: Norwegian Police (Politiloggen, NLOD 2.0), Kartverket, the Norwegian CAA and OurAirports.

## 1.36

- **Air Ambulance helipads close far less often.** Closures were stacking up until roughly four in ten hospital helipads were shut. Now it's about one in a hundred, for hours or a couple of days instead of up to ten days, never two in the same region, and never the only hospital of its kind. Existing closures have been cleared.
- **Fixed: call-outs no longer route you to a closed helipad.** Closed pads aren't picked for any part of a job, including the flight to wait for the next call and extra legs. If a pad closes after a call-out arrives, the route changes to the next suitable open hospital and the notes say why. The alternate landing site is only used when no other suitable hospital is close enough.
- **Fewer diversions in flight** for the Air Ambulance, and they never send you to another closed helipad.
- **New setting:** Air Ambulance helipad closures can be Never, Rare or More often.

## 1.35

- **Ember Aviation jobs for Engineering.** When an aircraft in the Ember Aviation app (0.23 or later) breaks down and the go-team is called, the job appears on the Ember Engineering homepage. Fly the engineers there yourself and the aircraft can be ready sooner, or leave it to the go-team and Engineering earns its share.
- **Ember Aviation's flights and results** now show on the Aviation homepage here.
- **Fixed:** some Engineering job cards lost their extra panels, such as fault-finding, because two weather features got in each other's way.

## 1.34

- **Fixed: a blank window saying "cannot connect with the framework core".** It happened when the app opened while another copy was still running in the system tray, or hadn't finished closing after an update. The new window now asks the other copy to save and close, then opens normally.

## 1.33

- **One flight per call-out, from A to B.** The positioning has already been done when a mission arrives: the aircraft and team are waiting where the job starts. A Falcon major incident is now the casualty's flight, and an Air Ambulance one is the flight to the scene. Long routes can still need a fuel stop. Engineering and quick-reaction jobs keep the flight home, because the work happens in between.
- **Legs now works.** Choose 1 to 12 in the Destination row and every call-out has that many flights, in every section, until you change it. Airport and Route now work in the sections that used to ignore them.
- **Major incidents appear in X-Plane.** With the AW139 Medevac add-on, the landing site gets the scene that fits best: a road collision, an overturned vehicle, a burning vehicle, or emergency vehicles and crews. It stays for up to 20 minutes after you land and complete the mission. The mission card says which one to expect.
- **Air Ambulance doesn't always go home.** After the hospital you often go to a closer airport or helipad and wait there, and the next call starts from there.
- **Voice switch.** Settings has a Sound section with one switch for all spoken calls. It's now off to begin with.

## 1.32

- **Medical stores show the exact product.** Instead of "pain relief", you now see morphine 10 mg/ml, fentanyl, ketamine and so on, each with its pack size, what's left and what's been used this month. 53 products in ten groups.
- **Missions use the right things.** A trauma call takes tranexamic acid, trauma dressings and pain relief; a heart call takes adrenaline, amiodarone and defibrillator pads; a newborn transfer takes surfactant and line sets. The last missions and what they used are listed under each base.
- **Forward stores at 229 airports.** Small stocks around the world, from Stornoway to Suva. Crews use them where they pick a patient up, and they order from Ember Pharma when they run low. Open one at any airport, or close those you don't want.
- Orders to Ember Pharma list every product and quantity. Needs Ember Pharma 0.02, which updates itself.

## 1.31

- **Medical stores at every base.** Each Ember Medical and Air Ambulance base now keeps its own stock: oxygen, blood, plasma, medicines, fluids, newborn packs and dressings. See it on the homepage of either section, under Medical stores.
- **Missions use it up.** Flying patients takes stock off the shelves, and restocking an aircraft takes oxygen and blood from its base.
- **Linked to the new Ember Pharma app.** When something runs low the base sends an order. Fly it in Ember Pharma and the stock arrives here, with the flight shown while it's on the way. Nothing to set up: just have both apps on the same PC.
- If nobody flies an order, a wholesaler delivers it, so a base is never stuck. Without Ember Pharma installed, the bases restock themselves.

## 1.30

- **New aircraft: G-EMRX, Ember Medical Pharmaceuticals, at Manchester (EGCC).** A Falcon 8X that flies for pharmaceutical companies instead of taking medevac call-outs. Pick it in the Ember Medical section and the mission types change to match:
  - **Executive run:** company teams between their sites, including AstraZeneca in Macclesfield, Cambridge and Liverpool, and trips to sites in Europe and the US.
  - **Medical supply run** and **Cold chain:** medicines and vaccines to hospital pharmacies around the UK, the islands, Ireland, Iceland, the Faroes, Gibraltar and Malta, often with two or three drops. Delays spoil the temperature log.
  - **Clinical trial run:** trial kits to several European cities in a row, collecting samples on the way.
  - **Race the clock:** cell therapies, scan tracers and antivenom with a use-by time shown on the mission card. Beat it for extra score.
  - **Production rescue**, **Scientists on tour** and **Site tour** for something different.
  - 15 companies, including AstraZeneca, GSK, Pfizer, Almac, Moderna, CSL Seqirus and Accord Healthcare. The places are real; the flights and people are invented. Fly for the same company to go from Partner to Silver, Gold and Platinum.
- **G-EMRX doesn't always go home.** It stays where the last job ended and the next one starts there. The longer it's away, the more likely a job ends in Manchester.
- You can still choose your own airport or route for it.
- Four new achievements. G-EMRX is never sent on patient call-outs, and its flights are never passed to a medevac aircraft.
- **Fixed:** finished missions could show "Waited undefined hours for the weather" in their notes.

## 1.29

- **Air Ambulance: new "AW139 Medevac" tab.** It only appears in the Air Ambulance section (in the sidebar under EFB). It installs the Ember AW139 Medevac configuration 1.0.0 into the X-Rotors AW139 v5.05 in X-Plane 12: the Ember medical cabin, captain iPad, crew tablet, medical displays with simulated live vitals, patient transfers, ground responses, accident scenes and the Ember Medical LN-EMH livery.
  - **Install** downloads the installer once (about 130 MB), checks it against its SHA-256 checksum, and runs it silently. It finds X-Plane 12 and the AW139 by itself, or you can choose your X-Plane folder. If you have more than one AW139, the tab asks which one to use.
  - **Check compatibility**, **Verify installed files** and **Restore original** (which puts back the files from the automatic backup) are there too, with a plain-English explanation if anything stops.
  - Turn on the Aircraft data API and copy the key for the crew tablet from the same tab, and tick off the first-flight checklist.
  - Windows only. Quit X-Plane before installing.

## 1.28

- **Air Ambulance: "Major incident (1 leg)".** A new call-out type for the helicopters: fly the HEMS team and an incident medical commander from base to the major incident scene. The job ends when you land; the incident board shows the other aircraft and road ambulances moving the casualties, and the helicopter is released back to base afterwards. The full two-rotation "Major incident" is still there.

## 1.27

- **Ember Cargo has no home bases any more.** Pick a 777F and its next job starts wherever it was left at the end of the last one. Jobs can end at any airport, so the aircraft stays there until you fly it again.
  - About 40% of jobs are random freight routes of one, two or three legs from the aircraft's current airport, including plenty of one-way, one-leg flights.
  - The other jobs (parts runs, medical supplies, relief, perishables, secure and oversize cargo and the rest) now start where the aircraft is, and drop the empty leg back to where they started.
  - A freighter is never "away from base", and nothing sends it home.

## 1.26

- **Ember Cargo: Silk Way West and Kalitta 777Fs.** Silk Way West Airlines (callsign Silk West, AZQ): VP-BAA at Amsterdam, VP-BAU at Malta, VP-BMG at Dubai and VP-BMU at Keflavík. Kalitta Air (callsign Connie, CKS): N790CK at Wichita, N778CK at Miami, N792CK at Prestwick and N795CK at Christchurch. They replace the Lufthansa, Turkish, Emirates, Qatar (Keflavík), FedEx, AeroLogic and China Airlines 777Fs added in 1.21; Cathay Cargo B-LJA stays at Singapore. Any saved state or job on the old registrations moves to the new ones automatically.

## 1.25

- **Engineering desk folds away:** a "Show desk / Hide desk" button on the desk's title bar. Folded (the default) it's one line with the key figures: contracts, engineers available and grounded aircraft. Your choice is remembered.
- **Mexico, the Caribbean, Central and South America for the US and Canadian aircraft:**
  - Ember Medical (Rochester, Toronto, San Juan): repatriations and cruise-ship medevacs from Cancún, Los Cabos, Mexico City, the Bahamas, Jamaica, the Dominican Republic, Costa Rica, Panama, Colombia, Peru, Brazil, Argentina and more, with the handover language noted.
  - Ember Engineering (Montreal, Wichita, Miami): AOG and inspection jobs across Latin America and the Caribbean for Aeroméxico, Volaris, Viva Aerobus, Copa, Avianca, LATAM, GOL, Aerolíneas Argentinas, JetSMART, Caribbean Airlines and Bahamasair.
  - Ember Cargo (Montreal, Wichita, Miami): Latin America freight such as Colombian and Ecuadorian flowers, Chilean salmon and cherries, Peruvian asparagus, Mexican car parts and electronics, and Argentine beef.
  - 31 airports added in Mexico, Central America, Cuba and South America.

## 1.24

- **Home page and group dashboard count the whole group:** each division's missions and revenue this month, the 7-day activity bars, "Missions today", "On task" and "Revenue this month" now include other Ember pilots' flights (shared from 1.22 onwards). Aircraft other pilots are flying live count as on task.
- **US and Canadian aircraft fly numbers-only callsigns** (EMA245, EMA2457, EMV381), including one-leg jobs, jobs waiting from before the update and jobs shared by pilots on older versions. A job already under way keeps its callsigns.

## 1.23

- Fixed: in 1.22 the home page could show "The homepage couldn't load" when the app started. The group's shared money now loads with the rest of the app.

## 1.22

- **Other pilots' money:** when another Ember pilot completes a flight, its revenue, costs and margin now reach your app. The Finances tab has a new "The whole group this month" section with group totals, a table per pilot and a list of other pilots' completed flights, and the home page's "Revenue this month" shows the whole group. You get a pop-up when another pilot finishes a flight. Flights are shared while online, and a pilot who comes online later still gets the month so far. Uses the "Show me on the Ember leaderboard" setting: switch it off to keep your own flights private.

## 1.21

- **Nine more Ember Engineering bases**, each with its own aircraft, engineers and a livery in the base's colours (all in the liveries feed): PH-EMA Amsterdam (Dutch orange), G-EMPK Prestwick (Saltire blue), 9H-EMT Malta (Maltese red), TF-EMK Keflavík (Icelandic blue and red), A6-EME Dubai (UAE green and red), 9V-EMS Singapore Seletar (Singapore red), N820EM Wichita (blue and red), N305EM Miami (Caribbean teal) and ZK-EME Christchurch (black and silver).
- **A Boeing 777F alongside each new base:** Lufthansa Cargo D-ALFA at Amsterdam, AeroLogic D-AALA at Prestwick, Turkish Cargo TC-LJM at Malta, Qatar Airways Cargo A7-BFA at Keflavík, Emirates SkyCargo A6-EFD at Dubai, Cathay Cargo B-LJA at Singapore Changi, FedEx N850FD at Wichita and N851FD at Miami, and China Airlines Cargo B-18771 at Christchurch.
- Outside Europe, all Engineering jobs now use local airlines (Emirates, flydubai, Etihad, Air Arabia; Singapore Airlines, Scoot; Southwest, American, Delta, United, Alaska; Air New Zealand, Jetstar), and 777Fs based outside Europe also fly regional freight charters instead of positioning halfway round the world.

## 1.20

- **Consecutive callsigns:** every job's legs now run on in order (EMA477 out, EMA478 back, EMA479 for a third leg), in every division. Legs added during a job, such as after a diversion or a fuel stop, carry on the numbering. Helicopters keep their single HEMS callsign, and special callsigns (VIP flights, IRL296, 3AMGA) are unchanged.
- **Ember Engineering:** three more aircraft and bases: LN-EMV at Stavanger (ENZV) in Norwegian blue, C-GEMQ at Montreal (CYUL) in Canadian red, and VH-EEB at Brisbane (YBBN) in Australian green and gold, each with its own engineers. Their liveries are in the liveries feed. Montreal and Brisbane get AOG jobs in their own region, with local airlines (Air Canada, WestJet, Porter, Air Transat; Qantas, Virgin Australia, Jetstar, QantasLink).
- **Ember Cargo:** four National Airlines Boeing 777Fs (callsign National Cargo, NCR): N791CA at Hamburg, N792CA at Madrid, N795CA at Montreal and N798CA at Brisbane, next to the Ember Engineering and Ember Medical aircraft they support. Their jobs start and end at their own base and stay within a 777F's range.
- **Ember Defence:** Garuda Indonesia's government Airbus A330-900neo, PK-GHG, at Jakarta Soekarno-Hatta (WIII), callsign Indonesia (GIA). Its jobs use runways of 2,500 m or more, and its fuel plan and load sheet use A330-900neo figures.
- **Liveries tab:** now split into a section for each division (Medical, Air Ambulance, Aviation, Defence, Engineering, Cargo), plus special and group liveries. Each card says whether it's a base, relief, special or milestone livery.

## 1.19

Ember Engineering:
- **Three new bases and aircraft:** EI-EMS at Shannon (EINN), HB-JEM at Zurich (LSZH) and EC-EMG at Madrid (LEMD), each with its own engineers. Their liveries follow the F-HEMC design in the local colour (Irish green, Swiss red, Spanish gold) and are in the liveries feed.

Ember Air Ambulance:
- **Golden hour:** scene jobs are timed from the 999 call: call to on scene (target 25 min), time on scene (target 20 min) and call to hospital (target 60 min). The mission card shows a live clock and the results, and the Career page shows your averages and how often the patient reaches hospital within the hour.
- **Joint rescues:** some scene jobs are shared with mountain rescue, the coastguard and lifeboat, or the fire service. You land at a rendezvous point and wait while they bring the patient to you, with a countdown on the mission card and radio calls at the rendezvous and handover.
- **AW139 load sheet:** the load sheet now uses AW139 weights (4,600 kg operating weight, 6,400 kg maximum take-off, about 1,250 kg of fuel) instead of the Falcon 8X's, and the printed briefing says AW139.
- **API:** `mission.json` has `golden_hour` and `joint_rescue`.

## 1.18

Ember Medical and Air Ambulance:
- **Hospital capacity:** the receiving hospital is pre-alerted, and now and then it can't take the patient (emergency department full, no intensive care bed, scanner down, or for the helicopters a closed or occupied helipad). It happens while you're flying the patient leg. Air Ambulance diverts to the nearest suitable hospital helipad, or holds off a busy pad; on Medical jet jobs, ambulance control redirects the road transfer to another hospital. You get a radio call, a notification and the change on the mission card.
- **Oxygen and blood on board:** each aircraft carries its own oxygen (4,500 L on the jets, 1,360 L on the helicopters) and a blood box (2 units of O-negative red cells and 2 of plasma, good for 72 hours). The mission card shows what's on board against what the job needs, and you can take spare oxygen cylinders. Oxygen and blood used on a job are taken off, and the aircraft restocks at base (30 minutes for a jet, 20 for a helicopter); a new job before then leaves with what's left. The EFB shows the current aircraft's stock with a "Restock at base" button.
- **Patient follow-ups:** a few hours to two days after a job, the hospital reports how each patient is doing (home, on a ward, in intensive care, in rehabilitation, or sadly died). It appears in the news and in the patient's medical record, with any diversion and blood given in flight.
- **API:** `status.json` has `medical_supplies`; `mission.json` has `receiving_hospital`, `oxygen` and `blood_given`; medical records include `follow_up`.
- Unnamed babies now get a proper medical record (for example "Baby Wood", born a few weeks ago).

All divisions:
- SimBrief no longer opens by itself for each leg, and its setting has gone. The SimBrief link and "Import from SimBrief" on the mission card still work.

## 1.17

- **The pager is now for Ember Medical and Air Ambulance only.** New jobs in Aviation, Defence, Engineering and Cargo no longer sound the pager tone, read out a spoken pager call or send a page to your phone.
- **Aviation, Defence, Engineering and Cargo say "request" instead of "call-out"** on screen, in desktop notifications, in pop-up messages and in Discord/WhatsApp alerts (for example "Incoming request", "Accept request", "New request"). Their notifications now carry the division's own name, and Air Ambulance notifications say "Ember Air Ambulance".

## 1.16

- **G-EAVA joins Ember Aviation** at London Luton (EGGW), in a new silver and black livery with a gold pinstripe. The livery is in the liveries feed.
- **Patient medical records** for Ember Medical and Air Ambulance. In the EFB, enter a patient's date of birth (DD/MM/YYYY), first name and last name to open their record: allergies, medical history and medication, operations, home address, phone, occupation, GP, next of kin, parents (alive or not) and partner, and previous Ember cases. Patients on the current call-out have quick buttons, and the mission card has a "Medical record" button for each patient. Now and then a patient who has flown with Ember before turns up again.
- **API:** `patients.json` now includes each patient's date of birth (DD/MM/YYYY), `record_key` and full `medical_record`. New endpoints `records/index.json` (every record) and `records/{record_key}.json`, where the key is the date of birth as DDMMYYYY, then the first and last names, e.g. `15031984-jane-smith`.

## 1.15
- **Diplomatic clearances removed from Ember Defence.** Foreign Defence flights no longer wait for a clearance or get overflight refusals, and embassy evacuations can depart straight away.
  - Holds already on Defence call-outs that are waiting or in progress are cleared too.

## 1.14
- **New aircraft: F-HEMC, Ember Engineering Bordeaux.** A Falcon 8X based at Bordeaux-Mérignac (LFBD), flying aircraft-on-ground (AOG) jobs like G-EMEN and D-AEMH.
  - Bordeaux has its own team of eight engineers.
  - Its livery isn't on the liveries page yet.

## 1.13
**Ember Cargo**
- **Perishables:** flowers from Nairobi, salmon from Oslo, and fruit from Brazil, Peru and Morocco. Each load has a shelf-life countdown on the mission card. On time earns a £5,000 freshness bonus; late arrivals bring a claim; if the load spoils, it's written off.
- **High-value secure cargo:** gold, banknotes, Old Master paintings, diamonds and platinum, with an armed escort and restricted stands. The loaded flight must be non-stop: any diversion or extra stop becomes a security incident.
- **Oversize cargo:** Rolls-Royce engines from Derby, Formula 1 cars, satellites, transformers, yacht tenders and gearboxes. Where the destination has no main-deck loader, truck one in or hire a crane before you arrive.

**Ember Engineering**
- **Fleet type ratings:** engineers now hold Falcon 8X, AW139 and 777F ratings, with courses to add them. Falcon jobs, engine changes, C-checks and the night shift need rated engineers, or contractors are used.
- **Hangar slots:** Ember's own C-checks, root-cause fixes and repaints take a bay at East Midlands. When every bay is full they go to a rented slot (Hamburg, Shannon, Prague or Bournemouth), which costs more and takes a day longer.
- **Repeat defects:** a fault that comes back three times in 90 days is flagged. Choose a root-cause fix (2 days out of service) or keep patching (£2,500 each time it returns).
- **Parts traceability:** parts without proper paperwork go into quarantine. On AOG jobs, wait, re-source through Ember Cargo, or fit the part anyway and risk the airline rejecting it.
- **Night-shift line maintenance:** set the size of the night shift. It clears small faults and deferred (MEL) items by 06:00; if it runs short, aircraft with no-go faults start the day late.
- **Engine shop visits:** Falcon and AW139 engines reach their overhaul limit. Fit an own, new or rented spare; Ember Cargo flies the old engine to Montréal and the overhauled one back.

## 1.12
- **F-RAFA repositioned to Villacoublay (LFPV).** A one-off move back to its home base. If you're mid-mission in F-RAFA, it moves once that mission ends.

## 1.11
- **Approach briefings use real data.** Briefings used to make up the runway from the wind direction and pick ILS or RNAV at random.
  - Runways: the real runways for every airport in the app (from OurAirports), with true headings and lengths. The briefing picks the runway most into wind, skipping any too short for your aircraft, and gives the headwind and crosswind.
  - Approach type: ILS and localiser approaches are read from your own X-Plane navigation data, using Navigraph data in Custom Data if you have it. The app finds X-Plane from the folder set in Liveries; runways without an ILS are briefed as RNAV (GNSS).
  - Made-up taxiways and stand numbers removed.
  - The EFB chart list shows the airport's real runways.

## 1.10
- **Safer updates.** Fixes the app showing garbled text and losing its layout after an update.
  - Each download is checked against its exact size and fingerprint before it's installed, so an incomplete or damaged download is never used.
  - Once an update is installed, the app restarts by itself as soon as you're not on a mission or flying (with a 10-second warning).
  - Reloading the window (F5 or Ctrl+R) after an update now restarts the app properly instead.

## 1.09
- **Helicopter on the live map for Air Ambulance.** When you're flying an Air Ambulance helicopter or mission, the map shows a helicopter with a spinning rotor instead of a jet. It swaps back automatically for jets.

## 1.08
- **Settings panel scrolls again.** It now fits the window height, so you can scroll down to the fleet, pilot and update sections.

## 1.07
- **Map tiles no longer need an API key.** The map provider started showing "API KEY REQUIRED"; the map now uses Esri's free grey basemaps (light and dark), and switches to OpenStreetMap by itself if those can't load.

## 1.06
- **Map fixed on PCs where it showed black.** The map background now uses standard image tiles, which work on every computer, instead of drawing with the graphics card. Night mode uses a dark navy version.
- New setting under **Settings › Appearance**: *Map background*, either **Standard** (the default) or **Detailed (graphics card)** for the previous vector map.

## 1.05
- **Fixed: black maps in dark mode.** The dark map style drew the land almost pure black. Maps now always load the light style, and dark and night modes repaint it in Ember navy: land in navy, darker sea, lighter roads and runways, and readable labels. Switching theme recolours the maps straight away, with no reload.

## 1.04
- **Fixed: maps drawn at the wrong size.** The live flight map and the Fleet, Group, HQ and passport maps now redraw whenever their box changes size: switching between compact and full window, changing pages, resizing the window or opening and closing panels. Before, they could be left grey, cut off or only half drawn.

## 1.03
- **Fixed: compact window.** It was built before the new layout, so it showed a squashed sidebar, the home page and every panel. It now shows just the live flight panel (map, flight data and the Full window button) in a small always-on-top window, whichever page you were on. Full window brings the normal layout back.

## 1.02
Ember Cargo:
- **ULD fleet tracking:** Ember Cargo owns 140 pallets and containers (ULDs), about 37 to a full 777F load.
  - **Where they go:** they travel with the freight, and some are kept by handlers abroad. Empties only partly come home on return legs, and a few each trip go away for repair.
  - **Running short:** if a departure doesn't have enough ULDs, choose on the mission card to hire them locally, truck empties in from a nearby airport, or fly short and offload freight. Outbound legs carry empties for the load coming back.
  - **Bringing them home:** the home page shows where they are and lets you bring them back by road (Europe, 2 days) or partner airline (4 days).
- **Seasonal peaks:** Chinese New Year, Valentine's flowers, Mothering Sunday, the mango season, international Mother's Day, Chilean cherries, Black Friday and Christmas e-commerce.
  - **Rates and routes:** during a peak, freight charter rates rise by 25% to 60% and charters come from the peak routes, such as Hong Kong, Shanghai, Nairobi and Santiago.
  - **Peak contracts:** about three weeks before a peak, a forwarder offers a block of charters with a bonus on every flight and a penalty for each one not flown. Sign or decline it on the home page.

## 1.01
Ember Cargo:
- **Dangerous goods acceptance:** lithium batteries, dry ice and radioactive isotopes for hospitals come with paperwork on the mission card. Check each line against the rules and accept or reject it before the leg departs. Accepting a bad shipment can bring a fine of £12,000 to £40,000 and sometimes a 24-hour grounding. Rejecting a good one upsets the shipper.
- **Live animals:** racehorses, giraffes, day-old chicks, cattle, rhinos and working dogs. Set the main-deck temperature for the load and fly gently. The animal welfare score comes from your ride quality, with a bonus at 85 or more.
- **Night hub at East Midlands:** freight arriving at night connects to onward flights in the sort. Arrive late and it misses them; make every connection for a bonus.
- **Falcon recovery support:** when an Ember Falcon is out of service, Cargo flies a spare engine, tooling and four engineers to it. The Falcon comes back about a day sooner.

Across the group:
- **Disaster response:** now and then a major event starts a four-day operation. Cargo flies a field hospital, Medical evacuates patients, Defence evacuates citizens and, when it's in range, Air Ambulance flies local rescues. Fly every part for a £50,000 grant.
- **Supply chain:** Engineering stores and Medical kit run down every day and with every job. Cargo parts collections and medical supplies jobs restock them. Below 30%, AOG jobs cost more and start later, and medical missions buy consumables locally. Stock levels are on the home page.
- **Achievements:** 26 achievements across all six divisions and the group, with progress bars, in Career.

## 1.00
- **Removed: in-flight fuel monitor and minimum-fuel warning.** The fuel monitor panel in the EFB and the Ember Ops "below final reserve" and minimum-fuel calls were not calculating correctly, so they're gone. Missions are no longer marked down for it. Planned fuel on the mission card and load sheet is unchanged.

## 0.99
**New division: Ember Cargo**
- **Fleet:** six Boeing 777 freighters on wet lease, all at East Midlands (EGNX), until Ember has its own: A7-BTL from Qatar Airways Cargo, HZ-AK75, HZ-AK76, HZ-AK77 and HZ-AK78 from Saudia Cargo, and G-ONEG from One Air.
- **Operator callsigns:** each aircraft flies under its operator's callsign: QTR ("Qatari") with QR 8000-series flight numbers, SVA ("Saudia") with 900-series numbers, and HGO ("Hampton") for One Air. The return leg takes the next flight number.
- **Services for the other divisions:**
  - **Parts collection** from spares centres such as Hamburg, Frankfurt, Schiphol and Doha: when it lands, the Ember Engineering stores and tyre and brake shelves at East Midlands are restocked.
  - **Spare engine shipments** to and from engine shops for the Ember Engineering pool.
  - **Medical supplies** for Ember Medical bases, including cold-chain vaccines.
  - **Humanitarian relief** flights.
  - **Defence logistics**, including kit for booked NATO exercises.
  - **Helicopter parts** from Leonardo for Ember Air Ambulance.
  - **Aviation client freight**, such as Grand Prix cars, racehorses and art.
- **Freight charters** for outside customers: e-commerce, flowers, salmon and more.
- **777F planning:** the load sheet and fuel plan use 777F weights and burn (about 102 tonnes of payload), freighter runways of 2,800 m or more, and technical stops when a heavy load can't make the distance.
- **Money:** jobs for the group are recharged at cost plus 10%, freight charters earn a block-hour rate, and relief flights are mostly covered by the appeal.
- **Around the app:** Cargo appears in the division bar, on the home page, in Group and in Career ranks, with its own purple Ember Cargo logo.

## 0.98
- **Patient vitals in the aircraft data API:** a new `vitals.json` endpoint gives the patient's live heart rate and oxygen saturation, a stable, warning or critical status, the baseline, the highest heart rate and lowest saturation on the flight, and any cabin altitude limit. The vitals also appear in `status.json` and `patients.json`, and the files update every few seconds while they change.
- **New livery:** G-EMEN "Blueprint", an Ember Engineering special with a navy blueprint belly under an orange, gold and grey sweep that runs from the nose tip to the tail. It installs from the Liveries tab.

## 0.97
Ember Engineering:
- **Borescope inspections:** judge the borescope image against the limits, then release the engine, set a repeat inspection in 50 cycles, or remove it. Removing an engine that needs it books the engine change; releasing one that doesn't pass leads to an in-flight shutdown and an audit.
- **Bird and lightning strike inspections:** measure dents, burns and tip curl against the manual's limits and decide whether the aircraft flies today. A correct release earns a 20% bonus; damage beyond limits needs a repair.
- **Cannibalisation:** when a part would come from a spares centre, you can take it off a part-out aircraft, a customer aircraft in the hangar or another of the airline's aircraft, and fly direct. It's quicker, but brings paperwork, a delayed hangar job or a replacement for the donor.
- **Weather limits:** gusts, freezing rain, snow or thunderstorms can stop outdoor work. Hire hangar space where there is some, or wait it out.
- **Tyre and brake shop:** frequent wheel and brake change jobs, using a shelf of tyres and brake units for each aircraft family on the Engineering desk. With nothing on the shelf, parts cost 25% more and take 40 minutes longer.
- **Warranty recovery:** parts that fail early can be claimed back from the manufacturer. Chase any missing record before submitting, or the claim is likely to be rejected.
- **Lease returns:** inspect an aircraft going back to its lessor against the return conditions. Fix each shortfall on site for extra fee and hours, or leave it for compensation; fix them all for a first-time acceptance bonus.

Fixes:
- Extra costs on some missions (contract engineers, night-stops, disruption fuel and others) were counted twice in 0.96. They're now counted once.

## 0.96
- **What's new:** after each update, a pop-up lists the changes since the version you last used.
- **Coming up:** a new card on the home page shows the sports season, the NATO exercise calendar, managed aircraft and any airspace disruption.

Ember Medical:
- **Biocontainment transfers:** infectious-disease patients flown in a sealed isolation pod, with a specialist team and kit, only into airports with a high-level isolation unit. The aircraft is out of service for 24 hours afterwards for decontamination.
- **Jet to helicopter handovers:** repatriations that land at a regional airport, where Ember Air Ambulance meets the jet and flies the patient to the hospital helipad. One mission: you fly both the jet and the helicopter legs.
- **Paediatric retrieval:** collect a specialist children's team (such as CATS, NWTS or ScotSTAR) from its hospital first, then fly on to the child.

Ember Aviation:
- **Sports team charters:** a club's away fixtures become a season schedule, with late finishes after the match, kit weight and quick turnarounds.
- **Managed aircraft:** owners offer their own Falcons for Ember to manage. Fly owner trips (costs recharged plus a management rate) and charters (revenue shared with the owner), plus a monthly management fee.

Ember Defence:
- **NATO exercise calendar:** exercises such as Frisian Flag, Arctic Challenge and Joint Warrior are listed weeks ahead. Book a slot, then fly the deployment and an exercise sortie with booked airspace and a formation join-up time. A booked slot left unflown costs a cancellation fee.

Ember Air Ambulance:
- **Scene landing sites:** on scene calls, choose where to land from three sites, each with its own hazards (wires, slopes, crowds, debris) and walking distance.
- **Hoist rescues in Norway:** more mountain hoist rescues for LN-EMH, with Norwegian incidents and mountain rescue teams.

Across the group:
- **Airspace disruption:** French ATC strikes, military airspace closures and airport fuel shortages now come and go. Missions reroute, take longer and need extra or tankered fuel while they last.

## 0.95
Ember Engineering:
- **Airworthiness directives:** now and then an AD orders an inspection across a whole aircraft type. AD inspections make up a quarter of jobs for 21 days, with a £20,000 bonus for finishing the target in time.
- **Volcanic ash:** eruptions at Katla, Hekla, Grímsvötn or Etna bring a week of engine and windscreen inspections near the volcano.
- **Delivery flights:** fly an acceptance team to the Toulouse or Hamburg factory for an airline's new Airbus or ATR, then on to the airline's home airport.
- **Insurance surveys:** damage surveys after hail, ground collisions or jet blast, sometimes several aircraft at once.
- **Aircraft weighing:** weight and balance checks with Ember's platform scales.
- **Upgrade projects:** Wi-Fi and satcom, avionics and cabin upgrades are offered for the hangar bays.
- **Part-outs:** buy end-of-life airliners, strip them over about three weeks, stock the store and sell the rest.
- **Suspect parts:** parts from spares centres occasionally arrive with doubtful paperwork. Quarantine and replace them, or fit them and risk an audit.
- **Dangerous goods:** fire-extinguisher bottles, oxygen bottles and lithium batteries travel under a shipper's declaration, with only crew and engineers on board.
- **Mobile workshop containers:** tooling goes by road to multi-day jobs, so the jet flies light.
- **Avionics bench:** B2 engineers repair air-data computers and weather-radar units in-house.
- **Night AOG desk:** staff it for £280 a night, or night calls wait about 30 minutes for a callback.

## 0.94
- **New Defence aircraft:** 3A-MGA, Ember Defence Monaco, flying for the Government of Monaco from Nice Côte d'Azur (LFMN).
- **Callsign:** 3AMGA ("Three Alpha Mike Golf Alpha") on every flight, VIP flights included.
- **Monaco government passengers:** the Sovereign Prince, the Minister of State, the Government Councillor for External Relations and the President of the National Council.

## 0.93
- **Home:** "Missions today" now counts only missions completed since midnight, not every call-out received.

## 0.92
- **App icon:** the app, taskbar and tray icons are now the Ember Group feather mark (gold, blue, green and teal on navy). The tray menu reads "Open Ember Group Services".

Ember Engineering:
- **Lease-return inspections:** leasing companies pay for full inspections when aircraft come off lease: records, both engines borescoped, gear and paint. Bigger teams, 2–3 days away, well paid.
- **Engine washes:** booked engine washes and on-wing checks.
- **Repaints:** full repaints and post-lease repaints are now offered for the hangar.
- **Repair shop:** a part fitted from the store comes back as an unserviceable unit with a serial number. Overhaul it (35% of new, 4–7 days, three times at most) or trade it for an exchange unit (60%, at once).
- **Warranty claims:** units that fail early can be claimed back from the manufacturer. 80% is refunded if accepted; answers take 2–4 weeks.
- **Hangar bays:** build a second and third bay at East Midlands, with their own offers (including repaints, C-checks and D-checks) and a 30-day bay calendar.
- **Customs:** parts and tools crossing the UK–EU border, or leaving Europe, wait at customs unless you pay for priority clearance.
- **Drones:** inspection drones per base take about 40 minutes off damage inspections and lease returns.

## 0.91
Ember Engineering:
- **Type ratings:** each engineer is rated on certain aircraft families (A320, 737, Embraer, turboprops and more). A job on a type nobody rested holds is covered by a rated contractor (£1,200). Train engineers on new types from the desk.
- **Approvals:** Ember is approved for the A320, 737, Embraer jets and turboprops. You can apply for A220 (£45,000) and Airbus or Boeing widebody (£150,000) approvals. Jobs and hangar checks are only offered on approved types.
- **Deferred defects:** airlines send MEL items with deadlines (category A 2 days, B 3, C 10). Plan a visit from the desk before the aircraft is grounded. Missing one counts against a contract.
- **Fault-finding:** jobs show the fault message. Check causes one at a time (about 20 minutes each), or read the maintenance computer (10 minutes) to rule one out. Finding it quickly shortens the repair.
- **Spare engines:** buy CFM56, LEAP, PW127, PW150, CF34 or PW1500G spares (up to four) and lease them to airlines. Send them by road, or by a hired Cargolux 747-8F for a higher rate. An engine-change job asks for a matching idle spare.
- **Tools and calibration:** six tool sets have calibration dates. A tool that's away or out of date means hiring one (£1,200, 30 minutes' delay) and can bring an audit finding.
- **Release paperwork:** each job ends with a five-item release-to-service checklist. Incomplete or unsigned paperwork raises the chance of an audit finding.
- **Seasonal faults:** winter brings more de-icing, slush and lightning faults; summer brings more bird strikes, hot brakes and hail.
- **Contract tenders:** airline AOG contracts are now won by bidding against rival firms. Your price and on-time record decide the winner.
- **Apprentices:** take on up to three per base. They go along on jobs and qualify as B1 engineers after 15.
- Ember's own Falcons don't need an airline type rating.

## 0.90
- Home: division cards fit narrow windows. Names like Air Ambulance are no longer cut off, and the aircraft, on-task and mission counts stack as rows when a card is narrow.

## 0.89
- Ember Engineering's empty call-out card and postcards now show the Engineering mark (orange feather) instead of the Medical one. Air Ambulance gets its own blue mark too.

## 0.88
- New layout. The app now opens on a Home page that shows:
  - the mission in progress, with its route map and leg progress
  - quick actions and your career progress
  - every division's numbers for the month and a 7-day trend
  - the fleet's current status, recent flights and alerts
- Navigation moves to a rail on the left, grouped as Operations and Company. It collapses to icons on narrow windows.
- The top bar has:
  - coloured division buttons
  - search (Ctrl K) for aircraft, missions, airports and pilots
  - alerts
  - the 24-hour shift and Call out buttons
- Each page has a header naming its division. An aircraft picker in the header opens the fleet list.
- The old sidebar (pilot, fleet, relief, standby and simulator settings) is now a Settings panel. Open it from Settings or your profile at the bottom of the rail.
- Dark mode: a moon/sun button in the top bar switches it. Settings › Appearance offers System, Light, Dark or Night-time (dark from 19:00 to 07:00). Maps follow the theme when they open.

## 0.87
- Ember Engineering's real-aircraft list grows to 3,043 registrations: 34 operators, 43 aircraft types and 150 airline and type pairs.
- New airlines: Vueling, Iberia, KLM, Transavia, Finnair, airBaltic, SWISS, Austrian, TAP Air Portugal, Condor, Aegean, LOT, Volotea, ITA Airways, Qatar Airways, Widerøe, BA CityFlyer and Aurigny.
- New types include the Dash 8-100/200/300/400, Dornier 228, Embraer 170/175/190/195 and E190-E2/E195-E2, A220-100, A330-900, A340-300, 737-700 and 737-900, 767-300ER and 747-400.
- Freighters: Cargolux 747-8F and 747-400F, and Martinair 747-400F. Freighter AOGs have no stranded passengers.
- Airfield matching covers the new types: 747s need 3,000 m, the Dornier and small Dash 8s can use short strips, and turboprops stay off long-range AOG jobs. Hangar pay is scaled for the small turboprops.

## 0.86
- Ember Engineering now works only on real aircraft: 1,706 registrations from 14 airlines' published fleets (Jet2, easyJet, British Airways, Ryanair, TUI, Loganair, Wizz Air, Aer Lingus, Lufthansa, Air France, SAS, Norwegian, KLM Cityhopper and Emirates), across 53 airline and type pairs.
- Every AOG rescue, engine change, incident recovery, inspection, long-range AOG and embarked-engineer job uses a real registration of the right airline and type.
- Hangar checks at East Midlands draw from all the narrowbody and regional fleets (39 airline and type pairs); ATR, A318 and A220 checks pay like other regionals.
- Stranded aircraft are matched to airports that suit them: widebodies need a long runway (A380s 3,000 m), and regional aircraft are no longer sent on long-range AOG jobs.

## 0.85 (16 Dec 2026)
- Hangar work at East Midlands now comes from real aircraft in real fleets: British Airways A320neos (G-TTNA to G-TTNO) and A321neos (G-NEOP to G-NEOZ), easyJet A320neos, Jet2 737-800s, KLM Cityhopper E175s, Lufthansa A319s and Aer Lingus A320s
- Fix: the AOG contracts sign-up spilled out of its card on the Engineering desk

## 0.84 (16 Dec 2026)
- New Engineering jobs: long-range AOG to North Africa, the Middle East and Iceland (35% higher fee, crew rest before the flight home), inspections after bird or lightning strikes (strict window: more than 30 minutes late and the airline cancels its flight), tooling runs (engine stands, borescopes, nitrogen carts and more, at most two people on board) and embarked engineers (an Ember engineer rides an airline's first flight after a repair; collect them at the destination)
- Fault-finding: on AOG jobs, pick the likely cause when the engineers arrive. A correct call shortens the repair by about 40 minutes, a wrong one adds 45
- The Engineering desk now has collapsible sections: an AOG response board (grounded aircraft, on-blocks time, repair progress and return to service), the hangar at East Midlands (take airline checks for steady income, tying up engineers), engineers and training (B2, engine-specialist and B1 courses add licences; engineers on a course are unavailable), spares centres (relationships improve with use, giving discounts and faster handling, and slip when ignored), and statistics (response time, deadlines met per airline, parts used, contractor spend and revenue per aircraft)
- Random aviation-authority audits: a finding (too much contractor work, or a paperwork problem) suspends the AOG contracts and their retainers until corrective action is paid for

## 0.83 (16 Dec 2026)
- Ember Engineering grows: a second aircraft, D-AEMH at Hamburg (EDDH), with its own livery, roster and parts store
- New Engineering jobs: Ember fleet support (engineers and parts to an Ember aircraft in the hangar or with a defect; it returns to service sooner and the hours saved are counted), maintenance ferries (an Ember Falcon 8X home from a heavy check, under permit restrictions such as unpressurised at FL100 or gear down), two-stage engine changes (survey team, then next day the engine-change crew and 650 kg of tooling) and incident recoveries (recovery team and lifting gear out, picked up days later)
- Engineering desk on the AOG desk page: AOG contracts with airlines (monthly retainer, most calls come from contract airlines, three missed deadlines in 90 days and they leave), a parts store per base (in stock flies straight out, otherwise a spares centre is collected first; restock from the desk) and a roster of named engineers by licence (B1, B2, engine specialist) who rest 12 hours after a job; missing licences are covered by contractors
- Heavy parts and tooling now add their weight to the fuel and load plan with loading notes, and jobs that would run past the crew's duty limit night-stop before flying home

## 0.82 (16 Dec 2026)
- Ember Engineering logo: the Ember feather with an orange top feather and ENGINEERING in orange, shown at the top of the sidebar on the Engineering page (light and dark)
- New livery for G-EMEN in the Liveries tab: white with a bold orange cheatline and navy pinstripe sweeping up from the nose, a large Ember Engineering feather on the fin, two-tone EMBER ENGINEERING titles, orange winglets with navy tips, and Ember Engineering thumbnails

## 0.81 (16 Dec 2026)
- New division: Ember Engineering, with Falcon 8X G-EMEN at East Midlands (EGNX). Its AOG desk takes aircraft-on-ground calls from airlines across Europe: AOG rescues (engineers and the part, sometimes collected from a spares centre on the way), urgent parts runs and repair teams. Each job has an on-blocks deadline: early earns a 10% bonus, late costs 15% of the fee for each 30 minutes, down to 40%. Choose an airport in the Destination row to send the next job there
- Remote medevacs for Ember Medical: patients from Antarctic stations, Arctic settlements, Svalbard, Greenland, the Faroes and Tristan da Cunha, handed over by helicopter, ship, boat or aircraft at the nearest airport. Be ready before the handover window closes
- Repatriation of remains: a funeral director, family and the coffin flown home, with the paperwork to check, extra time when a certificate runs late, and a better outcome for a smooth flight
- Charters and government flights with several stops: passengers now join and leave at each stop, and each leg shows its catering and any customs and immigration
- Relief aircraft only cover Ember Medical bases

## 0.80 (16 Dec 2026)
- The Destination row now matches the rest of the app: choose Random, Airport, Route or Legs in the same style as Mission and Time; type airports in a rounded field (with a clear button), set the number of legs with − and +, and see the route as airport badges before you press Call out

## 0.79 (16 Dec 2026)
- Fix: the Documents list in the flight log failed ("Invalid time value") because pilot ID cards were saved without a date. ID cards now get one, and older ones are repaired
- Fix: on the Medical page the Relief aircraft section could open empty after visiting another division; the list of relief aircraft now shows again
- Number of legs: type a number in the Destination box (for example 4, or 7 legs) and the next Call out flies that many legs through airports picked at random, the last one back to base. 1 is a one-way flight

## 0.78 (16 Dec 2026)
- Fix: after 0.77 the sidebar, pilot profile, collapse buttons and many buttons could stop working. Each panel is now drawn on its own, so a problem in one can no longer stop the app starting; if a panel does fail, a banner shows the error with a Copy error button
- Call-outs counted as completed by 0.77 now get their mission outcome, like every other completed mission

## 0.77 (16 Dec 2026)
- Career: legs flown on call-outs that ended early (abandoned or cancelled) now add their hours, distance and aircraft to your career. A call-out with every leg flown counts as a completed mission, including the restored CTM667 LFPV–EDTL
- The Relief aircraft section in the sidebar shows on the Medical page only, as relief aircraft cover Ember Medical bases

## 0.76 (16 Dec 2026)
- Multi-stop routes: type several ICAO codes in the Destination box (for example EGLL EBBR) and the next Call out flies base – EGLL – EBBR – base. Start the list with the aircraft's own airport (EGCC EGLL EBBR EGCC) to fly the route exactly as typed, which can also end away from base
- Cancelled, abandoned and missed call-outs from the last 7 days now have an "I flew …" button for each leg, to credit a leg flown anyway to your logbook and profile
- CTM667 LFPV–EDTL (16 Dec) is restored to your flights as flown

## 0.75 (16 Dec 2026)
- Fix: a landing could go unmarked although the flight showed on the live map. Each live-flight step now runs on its own, so a problem in one (for example a SimBrief plan with no waypoints) can no longer stop the landing check, and a landed leg is saved straight away even if a later step has a problem

## 0.74 (16 Dec 2026)
- New aircraft data API for X-Plane: switch it on in Settings › Simulator to get a personal key. Your aircraft, plug-in or script can then read the current mission, legs and callsigns, patients and medical crew, equipment, oxygen, ground ambulance transfers and the route with coordinates from http://127.0.0.1:38517/api/v1/<key>/ (status.json, mission.json, patients.json, route.json). A wrong key gets nothing. Guide: docs/xplane-api.md
- The app now always runs on local port 38517, so the API address stays the same between launches

## 0.73 (16 Dec 2026)
- New Ember Defence aircraft: F-RAFA for the French Air and Space Force, based at Vélizy-Villacoublay (LFPV), with a French crew roster. It flies as CTM (telephony "Cotam") with three-digit callsigns such as CTM346; CTM001 is kept for the President of the Republic. Government flights also carry the Prime Minister, the foreign affairs and armed forces ministers and the President of the Senate

## 0.72 (13 Dec 2026)
- New Ember Defence aircraft: 18+08, Ember Defence Germany, based at Cologne/Bonn (EDDK), with a German crew roster. It flies as GAF (telephony "German Air Force") with three-digit callsigns such as GAF680; the Federal Chancellor flies as GAF01 and other government principals as GAF02
- New livery for 18+08: white with the black-red-gold cheatline, the serial set into a break in the stripe behind the door, the German flag on the fin and flag-coloured winglets

## 0.71 (13 Dec 2026)
- T-798 everyday flights use three-digit callsigns only (for example SUI545); SUI01/SUI02 stay for government principals
- 296 always flies as IRL296, whoever is on board, as the real aircraft flies under its serial

## 0.70 (13 Dec 2026)
- T-798 now flies with the Swiss Air Force designator SUI (telephony "Swiss Air Force"), and 296 with the Irish Air Corps designator IRL (telephony "Irish"). Head-of-government flights use SUI01/IRL01, other government principals SUI02/IRL02
- T-798 livery: serial on the centre engine, smaller Swiss cross set lower and centred on the fin, fin white matched to the fuselage

## 0.69 (13 Dec 2026)
- New Ember Defence aircraft: T-798, Ember Defence Switzerland, based at Bern (LSZB), with a Swiss crew roster and accounts in Swiss francs. Head-of-government and state-visit flights carry the President of the Swiss Confederation (callsign EMA01), the Vice President of the Federal Council, the heads of the foreign affairs and defence departments, or the Federal Chancellor
- New livery for T-798 in the Liveries tab: all white with grey cheatlines sweeping from the nose, the red disc and white Swiss cross on the fin, a black T-serial on the tail and a small Swiss flag by the titles

## 0.68 (13 Dec 2026)
- Helipad closures: hospital pads sometimes close for building works, resurfacing, a lighting failure or snow on the rooftop (winter, Scotland and Norway). Jobs to a closed pad land at the hospital's alternate landing site about 1 km away, with a land ambulance waiting. Closures appear in the news and in the shift handover
- HEMS crew shifts: each helicopter has one pilot, one HEMS doctor and one paramedic per 12-hour shift (07:00–19:00 and 19:00–07:00 local), and they're the people named on the job. A handover briefing appears at each shift change, covering the crew, aircraft state, MEL items, fuel, night-vision goggles, closed helipads and jobs in progress
- Landing sites are now either lit for night use or daylight only, shown on every helicopter job. Arriving at an unlit site in the dark gives a warning to use night-vision goggles and the searchlight and to check the site first
- ACMI: the subcharter list now includes real Falcon 8X registrations from public registers and spotting records (M-WAFA, M-KOLO, M-LEAD, M-ATEX, F-HSRI, F-OJMJ, 9M-ARZ, N8X, N744C, N318CL, N258X, N656FG, N672BC, N716CG) alongside LX-LXL. Subchartered aircraft can be chosen for planned 24-hour shift jobs too, and the shift subcharters some charters when Ember's own fleet is busy
- Lessor reliability: shortly before departure, a subchartered aircraft can turn up late, go technical or run out of crew hours. Choose a short-notice swap (with a premium), switch to Ember's own jet, or wait. The client's satisfaction is affected
- ACMI out: lease Ember Aviation and Ember Defence jets to other operators for 3, 7 or 14 days at about £13,500–£16,000 a day, paid up front. A leased jet can't take Ember call-outs. Early recall refunds the unused days plus a £15,000 break fee
- One-way charters: many VIP charters now end at the destination. Afterwards the call-out card offers to sell the empty leg home at a discount (about 45% of the normal rate; buyers aren't guaranteed) or fly it back empty in one leg
- Spares and logistics: a part that's out of stock can now be flown by helicopter (a parts run from the nearest Ember base with stock) or sent by road courier, priced by distance and longer when a sea crossing is involved, alongside the existing Falcon parts run
- Live map on the Group tab: every Ember aircraft in all four sections, coloured by section, moving along its current leg (live from the simulator for your own flight), refreshed every 10 seconds
- The Irish Defence aircraft 296 has moved to Casement Aerodrome, Baldonnel (EIME)

## 0.67 (13 Dec 2026)
- Third AW139: G-EMHS, Ember Air Ambulance Scotland, at Glasgow City Heliport (EGEG), flying as EMH73. It has 13 Scottish hospital helipads (Queen Elizabeth, Royal Infirmary of Edinburgh, Aberdeen, Ninewells, Raigmore, Golden Jubilee and others) and 21 landing sites, from Glen Coe and Skye to the M74
- Winch rescues: mountain jobs where you can't land, such as Scafell Pike, Helvellyn, Ben Nevis, the Cuillin, the Cairngorms, Preikestolen and Kjerag. Hover at 100 to 150 ft while the paramedic is winched down. A steady hover within half a mile for 45 seconds counts automatically when the simulator is connected, or press "Winch complete"
- Helicopter fuel planning: AW139 HEMS fuel load 1,100 kg, about 520 kg an hour, 260 kg (30-minute) final reserve. When a leg would land below the reserve, a hot refuel at an airfield on the way is added, so long Norwegian transfers such as Kalnes to Bergen now stop for fuel. Every helicopter job shows a fuel plan
- Major incidents: a large crash, derailment, ferry fire or avalanche tasks every nearby Ember asset. You fly two rotations from the scene to two different hospitals. An incident board shows the other UK helicopter and a Falcon moving a burns patient, with live times
- Blood and organ runs: urgent blood products or a donor heart, lungs or liver between hospital helipads, against a live countdown. On-time delivery scores well; late costs points
- Ember Aviation ACMI and subcharter aircraft: on any charter, choose Ember's own jet or a subchartered aircraft (M-WAFA and LX-LXL to start; add your own on the Group tab). The lessor's hourly rate replaces Ember's aircraft and crew costs. You can set type, operator, rate and callsign prefix, and the simulator tail check accepts the subchartered registration
- Save safety: the app keeps a "last good save" inside its own storage, refreshed every 20 minutes. If a save ever loads much smaller than the last good one, a banner offers to restore it. After an update, a banner offers a one-click undo back to your save as it was just before the update. "Restore last good save" is also in Settings

## 0.66 (13 Dec 2026)
- New section: Ember Air Ambulance, the helicopter emergency medical service, with its own "Air Ambulance" button in the section switcher and a HEMS desk
- Two AW139s: G-EMHA (North West Air Ambulance) based at Manchester Barton, EGCB, and LN-EMH (Luftambulanse Sør-Norge) based at Sandefjord Torp, ENTO. Both fly as Helimed (EMH71 and EMH72)
- Call-out types:
  - Scene responses: airborne 4 to 8 minutes after the call, land at a named landing site, then fly the patient to the nearest suitable hospital helipad (trauma, cardiac, children's or burns). Sometimes the patient goes by road and you return empty
  - Hospital transfers: helipad to helipad
  - Search support for missing people
- 18 hospital helipads and 28 landing sites around the North West and the Lake District, and 13 helipads and 30 landing sites across southern Norway. Coordinates are approximate, within a few hundred metres
- Helicopter flight times (about 140 kt), AW139 fuel figures in the EFB, and helicopter costs and contract revenue. Call-outs must be answered within 3 minutes for Priority 1 or 8 minutes otherwise
- Helicopters are left out of Falcon-only features: runway checks, airport weather holds, turnaround planning, and cover from the Falcon relief jets
- The Group tab, ranks and postcards include the new section

## 0.65 (13 Dec 2026)
- Fixed: since 0.62, starting the app could overwrite your save with a blank one, which reset pilot names, flights and everything else. One-off fixes ran and saved before the stored save had loaded. Nothing is saved now until your save has loaded, and one-off fixes run on your real save
- If a save can't be read, the app no longer overwrites it: it tells you and saves nothing that session
- Automatic backups are now dated (Documents › Ember Medical › Backups, the last 30 kept) and never overwrite a fuller backup from the same day. A backup is also taken just before every update installs
- Adding flights from a previous save also brings back pilot names that were reset to "Pilot 1", "Pilot 2" and so on

## 0.64 (13 Dec 2026)
- Choose where a call-out goes: type an ICAO code in the new Destination box under Mission and Time, then press Call out. The app checks the airport as you type. Medical aircraft get a repatriation from that airport, and Aviation and Defence aircraft get a flight there. The box clears after use

## 0.63 (13 Dec 2026)
- Upload a previous save: from Settings (Upload a save) or the Flight log tab. Accepts an Ember backup (.json), an automatic backup from Documents › Ember Medical › Backups (listed for you), or the app's own emberMed.neustorage file from an old install. You see how many flights are missing, then either add them to your current save or replace everything (your current save is backed up first). Added flights count towards pilot hours, ranks and awards unless you untick it
- The flight log now keeps up to 3,000 call-outs instead of 500, so older flights are no longer dropped. Flight tracks on older call-outs are thinned to keep the save small
- ZK-EMZ is based at Auckland (NZAA) again, with its New Zealand work, but the aircraft is parked at Tarawa (NGTA)
- Any aircraft away from base now has a "Fly back to base: 1 leg" button, on the empty call-out card and in Fleet usage. It starts a single positioning leg home, the same one used after an abandoned call-out

## 0.62 (13 Dec 2026)
- ZK-EMZ has moved to Bonriki International Airport, Tarawa (NGTA). It now picks up from Nauru, Tuvalu, the Marshall Islands, Fiji, the Solomon Islands, Vanuatu, Samoa, Tonga, Wallis, New Caledonia and Papua New Guinea, and delivers to Tungaru Central Hospital or Betio Hospital. Specialist cases go to Auckland, Brisbane, Sydney, Suva or Honolulu
- When a call-out is abandoned away from base, the aircraft now flies one positioning leg straight back to base, starting automatically, and earns no revenue. Before, the next call-out started from where it was left. This now applies to Ember Aviation and Ember Defence too
- Bases far from other airports no longer fail to build a call-out when one of the destination pools is empty

## 0.61 (13 Dec 2026)
- Ember Defence state visits: a head of government tours two or three foreign cities, with one night stop. While you're on the ground between legs the private office changes the programme: overruns, early departures, an extra stop, a cancelled stop or extra passengers. Your answers set their satisfaction score, which counts towards the mission grade
- Ember Defence quick-reaction standby (QRA): book a 2, 4 or 8-hour shift from the Standby section. A launch call can come at any time: you get 5 minutes to accept and 30 minutes to get airborne. Take-off is detected from the simulator, or there's an "Airborne now" button. Other call-outs are held during the shift
- Ember Medical: the patient's condition can change in flight, for better or worse. For worse, line up a diversion, speed up or carry on, then a follow-up a few minutes later either settles or escalates. For better, go straight to a specialist hospital or back to economy cruise. Each decision counts towards the outcome
- Organ transports can now include a retrieval-team pickup at a second airport on the way to the donor. The team is sometimes late in traffic. A live countdown shows the time to donor theatre, and the organ clock now counts down to the second, including in the collapsed card
- Ember Aviation jet cards: clients buy prepaid hours and book at short notice, with 8 minutes to accept. Declined or missed bookings cost goodwill, and holders renew when happy or cancel when not. A Jet cards panel on the Group tab shows every card, with a daily sales lead you can pitch at three hourly rates
- Seasonal liveries: Christmas (G-EMED, 1 December to 6 January), the Ember Group anniversary (G-EMLN, 10 to 17 December) and a charity appeal (G-EMNW, September). Each one appears in the Liveries tab and installs automatically while in season, then locks again until the next year
- All new cabin and private-office questions use the same notification, chime and tab badge as the other cabin asks, and show in the collapsed card
- Fixed "1 passengers" on VIP charters

## 0.60 (13 Dec 2026)
- Ember Defence Ireland now carries the military-style serial 296 in place of EI-EDF, in the app and on its livery. The livery manager replaces the old EI-EDF folder automatically

## 0.59 (13 Dec 2026)
- New Ember Defence aircraft: EI-EDF, Ember Defence Ireland, based at Dublin (EIDW), with an Irish crew roster. Head of government flights carry the Taoiseach, Tánaiste, Minister for Foreign Affairs, Minister for Defence or the President
- New livery for EI-EDF in the livery manager: white with a bold green and thin orange cheatline running to a point at the nose, a swept tricolour and black registration on the fin, green, white and orange roundels on the engines, and matching winglet stripes

## 0.58 (13 Dec 2026)
- The Mission and Time bar, the call-out / On task card and the Live flight panel each have a "Show less" button. Collapsed, the bar shows a one-line summary; the card keeps the callsigns, the current leg (route, times, people on board) and everything that needs an answer (cabin and medical calls, closures, clearances, quotes, client requests, checklist items, warnings); Live flight keeps the status, flight data tiles and a short chat strip. The choice is remembered
- Cabin intercom, patient deterioration, equipment failures and medical director calls now also send a system notification with a chime, put an orange dot on the Call-out tab, flash the window title, appear inside the On task card with answer buttons, and remind you every 45 seconds until answered

## 0.57 (13 Dec 2026)
Flying and realism
- SimBrief per leg: import your latest SimBrief plan for the current leg (or it happens automatically when the plan matches). Ramp fuel, trip burn, reserves, alternate, cruise level and en-route time replace the app's estimates in the flight plan, load sheet and fuel monitor
- Abnormal checklists: six new failures (engine failure, hydraulic failure, bird strike, fuel imbalance, wing anti-ice failure, unsafe gear). When one happens the EFB opens on the checklist; tick the items off in order. A checklist library is in the EFB too
- Airspace and airport closures: volcanic ash, air traffic control strikes, military exercises and drone sightings. Affected missions show the closure with buttons to wait, divert or reroute
- Flight replays: every flight records your track from the simulator; "Replay in Google Earth" saves a KML file with the 3D path, timings for playback and touchdown points
Business and story
- Tenders for Ember Aviation and Ember Defence each quarter: choose price and service level against named rivals. Win a year of steadier work at your bid rate; lose and work slows for a while (Group tab)
- Storylines: winter flu surge, summer heatwave, air show season, summit season and a pilot strike threat, each running for weeks with news chapters and changes to the work
- Insurance and incidents: hard landings, bird strikes and ground damage lead to claims, inspections and investigations. Your safety record sets the insurance premium (Group tab)
Fun and sharing
- Mission postcards: a shareable picture of any finished mission (route, callsign, aircraft, distance, block time, landing rate), saved to Documents and posted to Discord if a webhook is set
- Airport passport in the Career tab: a stamp for every airport, a map, and badges for airports, countries and continents
- Weekly challenge in the Career tab: the same scenario for everyone each week, with a leaderboard shared between linked copies of the app
- On this day: on anniversaries of famous airlifts and relief efforts, a news story and a commemorative mission

## 0.56 (13 Dec 2026)
Ember Aviation
- Quotes: price a charter at five levels over cost and see the chance the client signs. Too high and they go elsewhere; the agreed price becomes the revenue
- Empty legs: positioning flights can sell seats at short notice; the passengers join the leg and the seats show up in Finances
- Regular clients: eight named regulars with their own requests (seats, catering, pets, ground cars). Arrange everything before departure or their satisfaction drops; a table in Finances tracks them
- More event seasons: Davos, Cannes, Royal Ascot, Art Basel, the British Grand Prix, The Open, the Ryder Cup, the Abu Dhabi Grand Prix and the Super Bowl
Ember Defence
- Security clearance: Baseline, Security Check and Developed Vetting. Apply from the Career tab (3 or 7 days); flying a tasking without the right level triggers a review
- Diplomatic clearances on every foreign leg, with slow-approving countries and the odd refused overflight that needs a reroute
- Exercises: multi-day headquarters moves around Europe, sometimes flown in formation with the other UK aircraft as Ember One and Ember Two
- Head of government flights use special callsigns: EMA01 for a Prime Minister, EMA02 for other principals
The group
- New Group tab: all three sections side by side (aircraft, flying, in the hangar, crew on duty, this month's money), pilot loans between sections, and aircraft transfers with a repaint
- Section ranks in the Career tab, and section awards at the awards night
- Livery fit check in the Liveries tab: load a screenshot, click a stripe joint and get the offset in pixels
- The Fleet and Ember HQ maps and fleet cards show only the current section's aircraft; News shows the current section by default, with a button for all sections

## 0.55 (13 Dec 2026)
- Ember Defence: new "Head of government" tasking. Fly a Prime Minister, Deputy Prime Minister, Foreign Secretary, Defence Secretary, Chancellor, or a visiting President or Vice President (Norway: Prime Minister, Foreign Minister, Minister of Defence) to summits, state visits, funerals, trade missions, peace talks, conferences, troop visits and disaster visits in cities and towns around the world, anywhere a Falcon 8X can land within range. A protection team and aides travel with them, and the on-blocks time matters. These also turn up in "Government flight" and "Any tasking"
- The empty call-out card in Ember Aviation and Ember Defence now shows their own feather mark (gold and green) instead of Ember Medical's
- LN-EDN livery update: nose stripes matched to the fuselage line on each side separately, and level winglet stripes

## 0.54 (13 Dec 2026)
- Ember Defence now flies under the EMA designator with the radio callsign "Ember", the same as Ember Aviation (for example EMA5123, "Ember five one two three"). Ember Aviation's callsign is now "Ember" too
- LN-EDN livery update in the livery manager: nose stripe lined up with the fuselage line, winglet stripe higher, matching engine roundels and clean engines

## 0.53 (12 Dec 2026)
- New Ember Defence aircraft: LN-EDN, Ember Defence Norway, based at Rygge (ENRY), with a Norwegian crew roster. It flies Ember Defence tasking anywhere the Falcon 8X can land
- New livery for LN-EDN in the livery manager: the Norwegian flag swept across the fin and on both winglets, a blue rear fuselage with a red sweep, and a red, white and blue roundel

## 0.52 (12 Dec 2026)
- Ember Defence flights now go anywhere the Falcon 8X can land: regional and small-town airports, islands, capitals and airbases across Europe, Africa, the Middle East and North America, from short hops to 3,600 nm. Airbases and the old list of main airports now make up only a small share
- New Ember Defence tasks: disaster-relief coordination, defence attaché visits, exercise support, search-and-rescue liaison, survey teams and security assessments
- Seasonal leisure events (such as Christmas markets) no longer steer Ember Defence destinations
- Evacuations are a little rarer in Ember Defence's "Any tasking"

## 0.51 (12 Dec 2026)
- Ember Aviation and Ember Defence now use their own logos in the sidebar, in light and dark mode
- Every pilot's stats reset to zero: hours, missions, landings, rank, awards, fatigue and proficiency checks start again. Past missions stay in the flight log but no longer count, and the imported flight-log history is switched off (you can switch it back on in the Career tab)
- Assigned approaches removed
- New Ember Defence liveries in the livery manager: Union colours with an Ember roundel (blue, white and red rings with the Ember feather) for G-EDEF and G-EDEG, and a woodland camouflage version of each

## 0.50 (12 Dec 2026)
- The app is now **Ember Group Services**, with three sections you switch between at the top of the sidebar: **Ember Medical** (the call-out desk), **Ember Aviation** (the charter desk, in gold) and **Ember Defence** (tasking, in green). Each section has its own branding, fleet list, mission types and flight log. Finances, career, news and liveries stay shared across the group
- New aircraft: G-EAVE (Ember Aviation, Edinburgh) and G-EDEG (Ember Defence, Prestwick)
- Christmas: special Christmas Eve, Christmas Day and Boxing Day transfers (a child, an elderly patient or new-born twins going home for Christmas), plus festive News through December and a year-in-numbers story on New Year's Eve
- Seasonal peaks: labelled ski-season repatriations from the Alps, the Rockies and Queenstown, and summer holiday repatriations from Spain, Portugal, Greece, Cyprus and the Canaries
- Assigned approaches: Ops sometimes assigns an ILS, RNP, circling or visual approach. After landing the app scores it against that approach's standard (circling checks that you actually circled, with sensible bank)
- Fuel prices airport by airport (home bases have contract fuel; small, mountain and remote airports cost more). When the next airport is dearer the card offers to tanker fuel, showing the extra burn and the saving. Finances shows tankering savings for the year
- Medical equipment failures in flight: ventilator, monitor, incubator battery, syringe driver or suction unit. Choose how to handle it against the clock; diverting really diverts
- Heavy maintenance (Fleet tab): every aircraft has a build year and a C-check every 3 years, 2–3 weeks in the hangar while other aircraft cover. Book one early if you like. Older aircraft cost up to a third more to maintain
- Evacuations: Ember Defence gets an Evacuation tasking (embassy evacuations with a security briefing, diplomatic clearance to wait for, and a 40-minute ground timer), and Ember Medical occasionally flies medical evacuations of injured nationals
- Ember Vet: occasional animal flights, such as a snow leopard, red pandas, a rhino calf, a police dog, a sea turtle or racehorse vets
- In-flight problems now show as "In-flight medical call" on the card

## 0.49 (12 Dec 2026)
- Offshore rescues: fly a medical team to a coastal airport to meet a coastguard helicopter bringing a patient ashore from an oil platform, ship, trawler, yacht or wind farm. The helicopter's landing time is on the card; arrive more than 15 minutes late and it has to leave for fuel
- Major incident board (Ember HQ tab): when a major incident is declared, a red banner appears and the board lists the casualties, every Ember aircraft within range and its time on scene. Task them one by one and watch them go to the scene and on to hospital until the incident is stood down
- Search team positioning: mountain rescue, urban search and rescue, flood and disaster teams with 900–1,600 kg of kit. The card checks zero-fuel and take-off weight; if you are over, leave kit behind or plan a fuel stop
- VIP medical standby: position for a royal or head-of-state visit and sit on standby for 2–5 hours with a skippable timer. Now and then the call comes
- Patient deterioration: in flight the medical team may call for a descent, direct routing or the nearest airport. You have two minutes; faster and better answers score higher. Diverting really diverts
- Weight and balance on every card: choose where the stretcher, kit and family sit and watch the centre of gravity (limits 16–36% MAC). Leaving out of limits costs points
- Cold-chain runs: blood, plasma, platelets, antivenom, stem cells and rare drugs to small towns, with a cool-box timer and temperature on the card
- Ember Wrapped (Career tab): your year in missions, miles, hours, patients, busiest airport, countries, best landing and hardest mission
- Pilot ID card (Career tab): a printable credit-card-size PDF with your photo, rank, base, hours and pilot ID
- Ember Academy (Career tab): enrol cadets for a base; they go through ground school, the simulator and five line missions, then graduate as First Officers with a News story
- Second aircraft at London (G-EMLB), Rochester (N819EM) and Sydney (VH-EMB): when a call-out comes in you can send the other aircraft instead
- Customer accounts (Finances tab): travel insurers and health services with satisfaction scores. Good work brings more call-outs; poor outcomes, delays and missing paperwork bring fewer
- Discord and WhatsApp alerts (Career tab): post new call-outs, acceptances, landings and completed missions to a Discord webhook or to WhatsApp via CallMeBot

## 0.48 (12 Dec 2026)
- Callsigns: US and Canadian aircraft use numbers only, 3 or 4 digits (EMV123, EMV1234); everyone else uses EMV123, EMV1234 or EMV45G (no more EMV1, EMV11 or EMV24RT)
- Numbered callsigns run on through a mission: the return or next leg is the next number (EMV828 out, EMV829 back; EMV2060, EMV2061, EMV2062), never reused on the same day
- Notes on the card always quote the mission's final callsigns

## 0.47 (12 Dec 2026)
- Live winds: when a call-out comes in, the app fetches the forecast winds at each leg's cruise level (200–500 hPa) from Open-Meteo for three points along the route and works out the head or tailwind; block times and fuel change with it (a winter westbound Atlantic leg really is longer). Without internet it uses a modelled jet stream instead. Shown on the card
- Patient handover reports: after every patient mission the flight doctor files a report in the new Patient records section (Flight log tab): patient, condition, equipment, observations, in-flight events (turbulence, go-arounds, defects, cabin limits, the medical director's call, cabin requests) and who received the patient. All patients are fictional
- Documents for international repatriations: passport, insurer's guarantee of payment, the receiving hospital's acceptance letter, a fit-to-fly certificate and sometimes a landing permit. Anything missing holds the departure until it arrives; Chase it can bring it forward, or depart without it and expect a hold on arrival
- Medical director's second opinion: on complex patients Ember's medical director may call mid-flight with new findings, asking you to take the patient to a different hospital or to keep the cabin low (FL250 or below); accept or keep the plan, and it counts in the outcome

## 0.46 (12 Dec 2026)
- The milestone and award aircraft now live at airports near their parent base rather than at the base itself, for example G-EMFC First Call-Out at London Stansted, G-EMOW Night Owl at Liverpool, N816EM Specialist Care at Minneapolis, C-GEMM Mountain Qualified at Hamilton (Ontario), N814EM Hurricane Hunter at Ceiba (Puerto Rico); road times to the base hospitals allow for the drive
- Milestone liveries rebuilt with title-case names (Organ Courier, Night Owl, First Call-Out) and their own airport on the livery picture

## 0.45 (12 Dec 2026)
- Milestone names in title case everywhere: Organ Courier, Night Owl, First Call-Out, Against the Clock, Partner of Choice (badges, special aircraft, liveries)

## 0.44 (12 Dec 2026)
- Expand the fleet section removed from the Fleet tab
- Callsigns: all-number callsigns are back alongside the letter ones (EMV7, EMV42, EMV123, EMV1213 as well as EMV45G and EMV24RT)
- 11 new milestones: Oceanic navigator, Hurricane hunter, Isolation team, Full house, Good call, Specialist care, Partner of choice, Parts runner, Shift worker, Across the Americas and Five hundred (31 in all)
- 6 new awards on awards night: Rookie of the Year, Safety Award, Night Operations Award, Organ Courier of the Year, Smoothest Landings and Partner Hospital of the Year (10 in all)
- Every milestone and award now brings its own Falcon 8X: a new registration (for example G-EMOW Night owl at Manchester, N814EM Hurricane hunter at San Juan, G-EMBY Base of the Year at London), based at a relevant Ember base, with its own crews, joining the fleet the moment you earn it, with a newsroom story
- Each of those aircraft has its own special livery in the livery feed: milestone liveries in their own colours, award liveries in black with gold, silver or bronze. They stay locked in the Liveries tab, showing what's needed and your progress, until you earn them, then install automatically
- US and Canadian liveries carry the Star of Life in place of the medical cross, coloured to match each livery

## 0.43 (12 Dec 2026)
- Fix: alternates (fuel plan, EFB, flight plan, diversions) are now always airports with a runway the Falcon 8X can use

## 0.42 (12 Dec 2026)
In the cockpit
- New EFB tab (electronic flight bag): for the current leg, the departure, destination and alternates, each with a charts list and ChartFox (and SkyVector in the US) links, airport notes (runway and what the 8X needs, elevation, sunrise and sunset, weather, notices, curfews, slots, de-icing, busy hours, ground transfer), the fuel monitor, the flight plan with live ETAs and the load sheet
- Fuel monitoring: X-Plane's fuel is compared with the plan as you fly; Ember Ops warns when you're more than 300 kg down, and if you'd land below final reserve suggests alternates you can reach, with a Divert button
- Cabin intercom: on patient legs the medical team call the flight deck (intubating, delay the descent, lower the cabin, ETA for the ambulance, an anxious patient, time on the ground); answer with buttons within 90 seconds, and your answers count in the outcome
- ATC delays: departure slots and ground holds at busy airports (Heathrow, Gatwick, Manchester, JFK, Newark, Chicago, Atlanta, Los Angeles, Toronto, Paris, Amsterdam, Frankfurt, Sydney and more) at peak hours; Request priority on the card is always granted for a Priority 1 MEDEVAC and rarely otherwise
Operations
- Duty shifts (Career tab): book day (07–19) or night (19–07) shifts at any base for the next week; with "only on shift" ticked, automatic call-outs come only during your shifts, and Ember Ops gives a handover at the start (aircraft status, MEL, weather, crew, notices, partner, your fatigue)
- Multi-patient missions: one flight collects two or three patients from nearby airports in a planned order and takes each to their own hospital at base
- Patient not ready: sometimes the hospital needs 30 minutes to 3 hours more when you land to collect; wait at the airport (parking charged) or, for long waits near base, reposition home and come back
- Diversion planner: when a destination is closed or below minimums, the card lists the best three alternates with weather, runway, distance, fuel and road time to the hospital, and you pick one
Ember Group
- Spare parts: every base holds parts stock (Fleet tab); a defect takes the part from stores, or adds 14–26 hours while one ships from Le Bourget, Teterboro or Sydney, unless you fly a parts run yourself with another aircraft (2 hours once delivered); order spares from the Fleet tab
- Ember HQ tab: a world map of every base, live aircraft (yours and online pilots), today's routes, weather alerts, notices and hurricane tracks, with a summary beside it
- Annual awards night on New Year's Eve at 19:00 UK time: Base of the Year, Best Landing, Most Lives Flown and Medical Team of the Year, in the newsroom and on the News tab (with the race so far)

## 0.41 (12 Dec 2026)
- Ground timers: a clock-face countdown appears when you land at a stop, with every turnaround step (chocks, refuel, patient off-loading, cabin cleaning, ambulance, loading, de-icing, doors closed) and the time left on each
- Cabin cleaning after a patient is off-loaded (12 minutes), or full decontamination after an infectious-disease transfer (45 minutes), is part of the turnaround timer
- De-icing timer before departure from Rochester, Toronto and Minneapolis in winter
- Decontamination timer while an aircraft is out of service after an isolation transfer
- Every timer can be skipped: Skip step jumps to the next step, Skip all ends it (the next leg's departure moves up to 5 minutes from now; skipping decontamination puts the aircraft straight back in service). Minimise it to a small pill in the corner and tap to bring it back

## 0.40 (12 Dec 2026)
Flying
- Oceanic crossings: legs over the Atlantic, Pacific or Tasman get the oceanic centre (Gander and Shanwick, Santa Maria, New York, Oakland, Auckland), a NAT track or random route, compulsory reporting points every 10° (or 5° north–south), the time to request the oceanic clearance and an en-route alternate. When the simulator passes a reporting point, Report now appears in the flight plan; no report within 4 minutes brings a call from the oceanic centre and costs outcome points
- Mountain and high-altitude airports (Aspen, Telluride, Eagle, Sun Valley, Jackson Hole, Samedan, Innsbruck, Queenstown, Calgary and any field above 5,000 ft): special approach briefing, no night operations (call-outs reposition by road), and the runway needed grows about 7% per 1,000 ft of elevation. New badge: Mountain qualified (5 landings)
- Turbulence and jet-stream forecasts for each leg (stronger in winter, mountain wave near high ground) with the flight level band and where it starts; with a patient on board the seatbelt rule applies and Ember Ops warns you as you approach it; ride-quality scoring allows for forecast turbulence
- Go-around tracking from X-Plane: climbing away from below about 1,500 ft on approach is logged with the reason (runway occupied, weather below minimums, unstable approach or pilot's decision) and the lowest height; the tower sometimes calls a go-around for an occupied runway, and landing anyway is penalised
- Flight plan on the call-out card: waypoints (SimBrief route if loaded), distances, ETAs in UTC and local time updating live from the simulator, alternate and en-route alternate, and the fuel breakdown
Medical
- Patient stories: some patients come back days or weeks later in the News tab ("the baby you flew in December is going home"), on the mission card and as a follow-up in the logbook
- Infectious-disease transfers: isolation pod (75 kg) added to the medical kit, full PPE, an isolation unit at the receiving hospital, 45 minutes of cabin decontamination before the next leg and the aircraft out of service for 4–6 hours afterwards
- Medical oxygen planning: litres needed on the longest patient leg (12 L/min ventilated, 4 L/min otherwise, 2 L/min for an incubator, with an hour's reserve), extra 17 kg bottles added to the load sheet when the aircraft's 4,500 litres aren't enough, and a warning when a refill is needed on the way

## 0.39 (12 Dec 2026)
The Americas
- New base: C-GEMT "Spirit of the Great Lakes" at Toronto Pearson (CYYZ), with Sunnybrook, Toronto General, SickKids, Mount Sinai and St Michael's; call-outs across Ontario and Quebec and to the north
- New base: N813EM "Spirit of the Islands" at San Juan, Puerto Rico (TJSJ), with Centro Médico, the Cardiovascular Center and the University Pediatric Hospital; island transfers across the Caribbean
- Hurricane season (June to November): named storms threaten islands most weeks, and N813EM flies evacuations from them ahead of the storm
- Relief aircraft N812EM covers every base in the Americas; 28 more Caribbean airports added
US-style operations
- US aircraft (N811EM, N812EM, N813EM) fly under FAA Part 135 limits: 14-hour duty, no more than 10 hours' flying, 10 hours' rest
- County and state services on US soil: county EMS ambulances, critical-care transport, sheriff's and state patrol escorts, organ procurement couriers, the fire department ambulance at the FBO
- Hospital helipads at Mayo Clinic Saint Marys, Sunnybrook and Centro Médico
- Winter de-icing season (November to March) at Rochester, Toronto and Minneapolis: Type I and IV fluid, later departures and the cost on the mission
Airports and fuel
- Airport notices: some airports each day have a closed main runway, runway lighting out of service at night or no fuel; call-outs reposition to the nearest suitable airport with a road (or boat) transfer, or tanker fuel in
- Fuel stops: with a patient and the medical fit on board the Falcon 8X plans sectors of no more than 3,000 nm (less westbound in winter), so long repatriations stop for fuel (for example at Goose Bay); the stop's weather and turnaround are on the card
Ember Group
- Hospital partnerships (Finances tab): Mayo Clinic, Cleveland Clinic, Great Ormond Street, Oslo University Hospital, AP-HP Paris, Te Whatu Ora Auckland, Sydney Local Health District, UHN and SickKids Toronto, Puerto Rico Medical Center. Monthly retainer, a bonus for meeting response targets, a penalty for each miss; partner hospitals receive more of that base's patients
- Medical crew specialties: neonatal, ECMO and cardiac support, paediatric, burns and major trauma. Missions say which specialist they need; the best-qualified free clinician is rostered; a missing specialist costs outcome points. Clinicians earn a specialty after 5 such missions, or train for one (£6,000, 4 days); specialist doctors and nurses can be hired from the Fleet tab

## 0.38 (12 Dec 2026)
- All aircraft unlocked: every base (including the USA, New Zealand and Australia), Ember Aviation and Ember Defence can be flown at any rank. Ranks remain as career titles

## 0.37 (12 Dec 2026)
- 170 more US public-use airports that only have FAA local codes (such as 0J0 Abbeville, 1K1 Benton, 5K2 Tribune), all with a 1,500 m hard runway; private strips left out. About 1,760 US airports in all

## 0.36 (12 Dec 2026)
- 576 more US airports, mostly small-town municipal and county fields: US airports now need a 1,500 m hard runway (the Falcon 8X at light medevac weights) instead of 1,800 m, about 1,590 US airports in all
- The runway check uses 1,500 m for US airports (more when wet or hot); everywhere else stays at 1,800 m

## 0.35 (12 Dec 2026)
- USA flights use every US airport that can take a Falcon 8X: 483 more US airports added (1,800 m+ hard runway, civil airports only, from OurAirports data), about 1,000 in all
- N811EM regional call-outs go to any US airport within two hours of Rochester; long-distance repatriations now cross the country as well as the border; more specialist centres (Phoenix, Houston, Los Angeles, San Francisco, Seattle, Philadelphia, Nashville, Denver, Salt Lake City)

## 0.34 (12 Dec 2026)
- New USA base: N811EM "Spirit of the Heartland" at Rochester, Minnesota (KRST), beside Mayo Clinic; call-outs across the Upper Midwest, specialist transfers to Chicago, Boston, Cleveland, Baltimore, Jacksonville and New York, and long-range repatriations
- New relief aircraft N812EM "Spirit of Liberty" (Relief, USA), also at KRST, covering the US base
- Relief aircraft now only cover bases in their own part of the world (Europe, Americas, Pacific)
- US airports now count as US for fuel prices and navigation charges; US missions are costed in US dollars

## 0.33 (12 Dec 2026)
- Fixed the call-out card (On task) flickering: updates to the same mission no longer replay the fade-in or jump the page, and patient vitals update without redrawing

## 0.32 (12 Dec 2026)
- Fixed the screen flickering while the simulator is connected: flight tiles, status pill and map aircraft now update in place instead of being redrawn several times a second

## 0.31 (12 Dec 2026)
- Reset fatigue button on the fatigue bar (Career tab)

## 0.30 (12 Dec 2026)
- Norway (LN-EMN, Oslo) is unlocked for every rank, from First Officer up

## 0.29 (12 Dec 2026)
Flying and realism
- Approach briefings from Ember Ops about 70 nm out (or on demand): runway from the wind, ILS or RNAV, weather, minimums and the taxi route to the ambulance stand; spoken and on the card
- Turnaround timeline at every stop (refuel, patient off-load, cabin set-up, ambulance arrival, loading, doors closed); late ambulances or fuel bowsers slip the next departure and count against the outcome
- Medical equipment: each patient needs kit (ventilator, incubator, balloon pump, perfusion machine, vacuum mattress, ECMO and more); load it before departure; it adds weight and set-up time, and missing critical kit forces a diversion
- Fatigue per pilot from block hours, night flying, long duty days and short rests; high fatigue makes defects likelier, lowers landing and approach scores and is logged as a safety occurrence
- Real-world events: Six Nations, Cheltenham, ski season, Champions League final, Monaco, Glastonbury, Wimbledon, RIAT, Oktoberfest, Christmas markets and Hogmanay bring extra repatriations and charters to those places
Ember Group business
- Aircraft market (Fleet tab): new and used Falcon 8X airframes each week with hours, defect history and MEL items; buy one to replace an airframe and trade in the old one; older airframes break more often
- Reviews and reputation (Finances tab): hospitals, families and clients review each mission; reputation helps win tenders and brings more charter work
- Board meetings (Finances tab): quarterly targets for margin, response, outcomes, safety and reputation; choose Expand, Cut costs or Invest in training; meet four targets for a £40,000 bonus
- Safety management (Finances tab): occurrences raised automatically for hard landings, unstable approaches, defects, diversions, cabin exceedances, missing kit and fatigue; quarterly trends; seven in a quarter triggers an audit
Online and community
- Group events: Ember Night Ops (Fridays 20:00), Organ Relay Wednesday (19:00) and Sunday Long-Haul (14:00), all UK time; call-outs come faster and a wave is shared with everyone online; new Community flyer badge
- Pilot profiles on the live tracking page: click an aircraft or a leaderboard row to see rank, hours, missions, reputation, badges and recent flights

## 0.28 (12 Dec 2026)
- Live tracking page: aircraft now glide smoothly between the 5-second updates (moved on along their track at their ground speed, then eased onto each new fix), with smooth turning
- Live tracking page: click an aircraft to see its full route: every leg of the mission (flown legs greyed), airport labels and the SimBrief route with waypoints; the app now shares the route along with the position

## 0.27 (12 Dec 2026)
- Weather-driven work: fog, snow and storms come and go around each base (more in winter); snow brings more road-accident call-outs, storms more call-outs overall, fog brings patients from other operators' diverted flights and cancels planned transfers; the sidebar shows the current conditions
- Major incidents: an occasional pile-up, ferry fire, coach crash, derailment or explosion needing 3-4 Ember aircraft; the other aircraft go to pilots online or Ember crews, with a debrief when it's over (also as a call-out type)
- Hospital helipads: some receiving hospitals have their own landing site, so an air ambulance helicopter replaces the road leg, with lift and landing times (you can still pick a road transfer)
- Aircraft defects in flight (pressurisation, generator, bleed leak, smoke) with a checklist, a required descent where needed, and a continue-or-divert decision; the result feeds the outcome and sends the aircraft to maintenance
- Load sheet for every mission (payload, fuel, zero-fuel, take-off and landing weights against Falcon 8X and runway limits, with hot and wet runways), also in the briefing pack
- News tab: an Ember Group newsroom with your big missions, major incidents, promotions, milestones, hires, investments, contract wins, weather and rival operators' news
- Pilot logbook in the Career tab (date, places, UTC times, type and registration, total, night, IFR, PIC or co-pilot, landings day and night) with history brought forward, and a printable logbook PDF in paper-logbook style

## 0.26 (12 Dec 2026)
- Ember Aviation's ICAO designator is now EMA (telephony EMBER AVIATION); Ember Defence stays EMD (EMBER DEFENCE) and Ember Medical EMV (EMBER MED)
- Callsigns are now random alphanumerics on every leg, e.g. EMV45G, EMA7KR, EMD35G, never repeated on the same day; spoken calls use the phonetic alphabet ("Ember Med four five golf")

## 0.25 (12 Dec 2026)
Flying with other pilots
- Shared call-outs: your call-outs are also offered to other Ember pilots online; the first to take one gets it (Network call-outs list under the map)
- Two-aircraft missions: organ relays (a second aircraft brings the organ to a handover airport) and twin transfers (two patients, two aircraft); the second aircraft goes to the network or an Ember crew
- Ops chat: messages between pilots, shown on the map beside their aircraft, plus Ember Ops messages about your flight
- Ember network leaderboard in the Career tab and on the live tracking page (Leaderboard button)

More realistic medical flying
- Patient condition in flight: heart rate and oxygen saturation react to turbulence, steep turns, cabin altitude, delays and hard landings, and feed the outcome
- Cabin altitude limits for some patients (divers with the bends, collapsed lungs, eye surgery): lower cruise, more fuel, longer flights; going too high hurts the patient
- Crew duty limit of 13 hours: night stops with hotel costs when a mission would run over
- Night curfews (Priority 1 ambulance flights are exempt) and slot times at busy airports; missed slots are logged

Career and business
- Ranks: First Officer, Senior First Officer, Captain, Training Captain, by block hours and check rides; ranks unlock European and long-haul bases, long-distance repatriations, organ relays and the new divisions
- Ember Aviation (G-EMBR at Manchester, G-EAVI at Farnborough: VIP charters and executive shuttles) and Ember Defence (G-EDEF at RAF Brize Norton: government flights and defence logistics) as a second career path, with client ratings
- Contract tenders: bid against rival operators each quarter; your record and price decide who wins; lose them all and you fly at spot rates
- Bases and crew (Fleet tab): hire crew, command upgrade and critical-care courses, and base upgrades (hangar, second standby crew, medical store)

## 0.24 (12 Dec 2026)
- Ember live: pilots can see each other. With "Share my flight live" on, your position goes out every 5 seconds through a free public MQTT relay (HiveMQ, with EMQX and Mosquitto as fallbacks); with "Show other Ember pilots on my map" on, other pilots appear on the live map in gold, with an "Ember pilots online" list (click one to find it)
- Live tracking moved off ntfy.sh (which stopped after about an hour a day because of its 250-message limit); the GitHub Pages tracking page now shows every Ember aircraft online, and a shared link (?id=) follows one aircraft; aircraft disappear automatically when a pilot signs off
- Delete pilot (in "Add or rename a pilot"), with a confirm step; their past missions stay in the flight log
- Fix: the crew list on the Fleet tab no longer runs outside its card

## 0.23 (12 Dec 2026)
- Norway's aircraft is now LN-EMN (was LN-ENM), matching its livery; flight log, location, maintenance and usage records carry over automatically

## 0.22 (12 Dec 2026)
- The livery feed now has all 22 Ember Group Falcon 8X liveries: the medical base fleet (G-EMED flagship, G-EMLN, G-EMNI, G-EMNW, G-EMSC, G-EMWL, ZK-EMZ, LN-EMN, F-HEMF, EC-NEM, EI-EMD, VH-EMQ), the World Braille Day special, the relief aircraft, and Ember Aviation (G-EAVI and G-EAVI special), Ember Commercial (G-ECOM) and Ember Defence (G-EDEF)
- 8 earlier liveries updated to version 2 with the full set of cabin and detail textures
- The livery manager handles more than one livery per registration and groups the Ember Group division aircraft separately

## 0.21 (12 Dec 2026)
- New Liveries tab: a livery manager for the X-Plane 12 Falcon 8X that installs the Ember Group liveries straight from GitHub (liveries/ in the repo); choose the install folder with Browse or Find automatically; new and updated liveries install themselves at start-up and every 3 hours; downloads are checked against a SHA-256 checksum, and only folders the app installed are ever replaced or removed
- 9 liveries in the feed: EC-NEM, EI-EMD, VH-EMQ, G-EMED (World Braille Day), and relief G-EMRL, G-EMRM, G-EMRN, VH-EMR, ZK-EMR
- Sidebar sections can be collapsed (click a heading; Collapse all / Expand all); collapsed sections show a one-line summary and stay collapsed next time

## 0.20 (12 Dec 2026)
- Check rides: pilot profiles can be marked as senior staff members, who get a "Bypass check (senior staff)" button; a bypass makes them current for 6 months, lifts any grounding and is recorded in their check-ride history

## 0.19 (12 Dec 2026)
- Auto-detect aircraft: the registration loaded in the simulator (X-Plane livery or tail number, MSFS aircraft title) switches the app to that base, and a call-out warns if a different registration is loaded
- Pager on your phone: call-outs are sent as high-priority ntfy notifications (free ntfy app, your own topic, test button in Settings)
- Runway suitability: every airport has its real longest runway; under 1,800 m it is ruled out, or the nearest suitable airport is used with a road transfer; wet or hot runways are flagged in the weather check
- Rain radar layer on the live map (RainViewer), refreshed every 10 minutes
- Ride quality score per leg from G-load, bumps and bank angle; it feeds the patient outcome and the mission report
- Fuel check: actual fuel used against plan, and the actual figure is used in the finances
- Day and night now come from real sunrise and sunset at the base; the briefing pack lists runway lengths and sunrise/sunset
- Check rides every 6 months (engine failure after take-off, autopilot-inoperative raw-data approaches, low-fuel diversion); a failed or overdue check grounds the pilot until it is passed
- Monthly challenges with badges and a leaderboard between pilot profiles; new "Challenger" badge

## 0.18 (11 Dec 2026)
- Fix: the flight-log history now goes to the pilot you are flying as (it was tied to "Pilot 1", so a career under any other pilot profile showed 0); the Career tab can move it to the selected pilot
- The Career tab says if the history couldn't be loaded

## 0.17 (11 Dec 2026)
- EI-EMD (Dublin), EC-NEM (Madrid), VH-EMQ (Sydney) and relief aircraft G-EMRN and VH-EMR are now part of the fleet from the start (no set-up or lease), matching their new liveries
- Career includes the historical flight logs for G-EMLN, G-EMNI, G-EMNW, G-EMSC, G-EMWL and G-EMED (9 Jul 2023 - 8 Jul 2026): missions, hours, distance, night and Priority 1 jobs, organs, reconstructed landing rates and approach scores, badges and best landings, with a per-aircraft history table and an on/off switch
- Airframe hours for those six aircraft start from their flight-log totals

## 0.16 (11 Dec 2026)
- Back up and restore (Flight log data, landings, finances, crews, fleet) to a file, plus a daily automatic backup in Documents > Ember Medical > Backups
- Landing replay: height and vertical speed for the last 30 seconds before each touchdown, under the live map and on any row of the Landings table
- Approach scoring from 1,000 ft: sink rate, speed stability, bank below 500 ft, heading stability in the last 300 ft, touchdown; 0-100 with notes
- Compact window: a small always-on-top window with just the live map, data, next waypoint and landing rate, to sit beside the simulator
- Microsoft Flight Simulator 2020/2024 support through FSUIPC7, using the same bridge as XPUIPC; the helper now also reads radio altitude and bank
- Spoken pager and radio calls (Windows voices): call-outs, touchdown rates, medic messages
- In-flight medical events with the simulator connected: cabin-altitude limit, expedite, or a medical diversion to the nearest suitable airport; they shape the outcome
- Live tracking: share a link to a page showing your aircraft as you fly (opt-in; positions go through ntfy.sh to the tracking page on GitHub Pages)
- Contracts: choose a quarterly contract (Standard, Premium response, Volume) with targets, bonuses and penalties
- Fleet expansion: an Ember Group fund (start-up capital plus margins, contracts, leases, investment) to add bases in Ireland (EI-EMD, Dublin), Spain (EC-NEM, Madrid) and Australia (VH-EMQ, Sydney), extra relief aircraft (G-EMRN, VH-EMR), and replace high-hours airframes
- Weekly fuel price swings by region
- Ember Group annual report (PDF)
- Aerodrome closures from (simulated) NOTAMs force a delay, diversion or cancellation
- Seasonal demand: ski accidents in the Alps in winter, beach holidays in summer, Pacific cyclone evacuations in season
- Pilot profiles: several pilots share the fleet and finances, each with their own career

## 0.15 (10 Dec 2026)
- Relief aircraft G-EMRL "Spirit of Readiness", G-EMRM "Spirit of Resilience" and ZK-EMR "Spirit of the Southern Cross" (matching the new relief liveries) listed in the sidebar with their status
- Relief aircraft are only used when a base aircraft goes out of service, and then only at random (about two times in three); otherwise neighbouring bases cover

## 0.14 (10 Dec 2026)
- Pre-flight briefing pack (PDF) made when you accept a call-out: crew, route and UTC times, alternates, fuel plan, live METAR/TAF (aviationweather.gov) or simulated weather, simulated NOTAMs, aircraft technical status and MEL items, organ clock, and a medical handover sheet
- Weather that matters: fog below minima at a destination means you choose to delay, divert (adds a repositioning leg and road transfer) or cancel; icing adds de-icing time and cost
- Organ cold-ischaemia clock (heart 4 h, lungs 6 h, liver 12 h, kidneys 24 h) starting at the donor airport; late organs can't be used
- Automatic SimBrief: each leg opens SimBrief with callsign, registration, SELCAL, times, level, passengers, alternate and captain filled in; the plan is loaded back onto the map when generated
- Crew roster per base (3 captains, 3 first officers, 2 doctors, 2 nurses) with duty and rest; when a base is out of hours, the call-out goes to the nearest free base
- Maintenance: flight hours, A-checks every 600 h, random defects and MEL items; relief aircraft G-EMRL, G-EMRM (Europe) and ZK-EMR (Pacific) cover any base in maintenance, with neighbouring bases as backup
- Fleet tab: map and status of every aircraft and relief aircraft, crews and their duty
- Monthly Ember Group finance statement (PDF) from the Finances tab
- Career tab: totals, 16 badges with progress, best landings
- Mission outcomes after each job, shaped by response time, smoothness, weather and organ timing; shown on the card, notified and in the mission report
- Mission report now includes crew, aircraft, conditions and the outcome

## 0.13 (10 Dec 2026)
- New aircraft LN-ENM (Norway) at Oslo Gardermoen (ENGM): s/n 621, SELCAL CK-DR, Mode S 47A3C2, callsigns EMV801-849 / EMV8101-8199 / EMV850-899; Oslo hospitals; Norwegian destinations; costed in NOK
- New aircraft F-HEMF (France) at Paris-Le Bourget (LFPB): s/n 622, SELCAL AE-HP, Mode S 39C4E5, callsigns EMV901-949 / EMV9101-9199 / EMV950-999; Paris hospitals; French destinations including overseas territories; costed in EUR
- More New Zealand destinations (all main NZ airports, more of Australia and the Pacific) and far destinations such as Los Angeles, Singapore, Tokyo, Hong Kong, Santiago and Bali
- Automatic fuel stops: any sector longer than 3,600 nm is split at a suitable international airport
- Costs and revenue for every call-out (fuel, airport, navigation, crew, aircraft, ground transport, medical; health-service contract or travel insurer), shown on the card and in the mission report PDF
- New Finances tab: fleet revenue, costs, margin and cost per block hour, per aircraft and per mission, CSV copy
- Aircraft location: each aircraft's current airport is tracked as legs are flown and shown in Fleet usage and the sidebar; after an abandoned call-out the next one starts from where the aircraft was left and ends at home base
- PDF records: every PDF made is listed on the Flight log tab with Open and Make again
- Fleet usage registration column no longer squashed

## 0.12 (10 Dec 2026)
- New aircraft ZK-EMZ (New Zealand), based at Auckland (NZAA): s/n 620, SELCAL BP-EK, Mode S C8158A, callsigns EMV701-749 (Priority 1), EMV7101-7199 (Priority 2-3), EMV750-799 (positioning); Auckland hospitals; New Zealand, Australian and Pacific destinations; times in New Zealand local time
- Every call-out gets a reference when it is generated, e.g. EMM-NZ-261211-0042 (region, date, running number); shown on the card, in the shift log, the CSV and the tasking brief; older call-outs are given one too
- Ember Group mission report PDF made automatically when a mission is completed, saved to Documents > Ember Medical > Mission reports and opened; also available from the Mission report button on any completed call-out
- Fleet usage on the Flight log tab: call-outs, accepted, completed, declined or missed, abandoned, legs, block hours, distance, people carried, landings and average landing rate for every registration, with fleet totals and CSV copy
- Map lines stay continuous across the 180 degree meridian (Pacific flights)

## 0.11 (10 Dec 2026)
- Landing rate monitor: at each touchdown in X-Plane 12 the app records the rate (fpm), peak G, IAS, pitch and bounces, rates it (Butter, Smooth, Firm, Hard, Very hard) and shows it under the live map, with a pop-up note
- Works with both the web API and XPUIPC (XPUIPC bridge now also reads G force and pitch, and polls faster)
- New Flight log tab holding the shift log and a Landings table with averages, softest landing and hard-landing count, copy as CSV and clear

## 0.10 (10 Dec 2026)
- XPUIPC as a backup connection to X-Plane 12 (Windows): a small PowerShell bridge reads FSUIPC offsets through the XPUIPC plug-in
- Connection setting: Automatic (web API first, then XPUIPC), Web API only, or XPUIPC only
- Map now uses free OpenFreeMap vector tiles (Positron by day, Dark in dark mode) drawn with MapLibre

## 0.09 (10 Dec 2026)
- Live flight map (OpenStreetMap/CARTO tiles via Leaflet): connects to X-Plane 12's built-in web API and shows the aircraft, its heading and a trail as you fly
- Live altitude, ground speed, airspeed, heading, vertical speed, distance and time to destination
- Load SimBrief plan: draws your latest SimBrief route with waypoints, callsign, cruise level and distance, and warns if it doesn't match a leg of the call-out
- Legs can be marked flown automatically when you land and slow down at the leg's destination
- Simulator settings in the sidebar: X-Plane connection on/off, web API port, SimBrief username or Pilot ID

## 0.08 (10 Dec 2026)
- Receiving hospital picked at random for each call-out from real hospitals near the base, matched to the case (trauma, cardiac, children's, burns, neonatal, transplant)
- New "Hospital and ground transfer" section: each end of the trip shows the hospital, rough drive time and how the patient, baby or organ gets there (ambulance, critical-care ambulance, police escort, helicopter, neonatal ambulance), chosen to suit the call-out; tap another option to change it
- Ground transfers included in the copied tasking brief

## 0.07 (10 Dec 2026)
- Version numbers are now 0.0x (this is release 7); earlier releases renumbered 0.01-0.06
- Declining a call-out now leaves a completely clean screen; the "declined" note shows for a few seconds at the bottom and fades away

## 0.06 (10 Dec 2026)
- New ICAO designator EMV, telephony "EMBER MED" (replaces EMB, which belongs to Embraer)
- Callsign blocks per aircraft: 3-digit numbers for Priority 1, 4-digit for Priority 2-3, and a 3-digit block for positioning, training and engineering flights

| Aircraft | Region | Priority 1 | Priority 2-3 | Positioning |
|---|---|---|---|---|
| G-EMLN | London (EGGW) | EMV101-149 | EMV1101-1199 | EMV150-199 |
| G-EMNI | Northern Ireland (EGAA) | EMV201-249 | EMV2101-2199 | EMV250-299 |
| G-EMNW | North West (EGCC) | EMV301-349 | EMV3101-3199 | EMV350-399 |
| G-EMSC | Scotland (EGPH) | EMV401-449 | EMV4101-4199 | EMV450-499 |
| G-EMWL | Wales (EGFF) | EMV501-549 | EMV5101-5199 | EMV550-599 |
| G-EMED | National (EGSC) | EMV601-649 | EMV6001-6999 | EMV650-699 |

## 0.05 (10 Dec 2026)
- "Clear page" button on finished, missed, declined, abandoned and planned call-outs
- New setting "Clear finished call-outs automatically" (on by default): completed, missed and abandoned call-outs clear the screen by themselves
- The fastest standby frequency is now called "Urgent" (was "Demo")

## 0.04 (10 Dec 2026)
- New iPad-style design: floating glass sidebar and cards, iOS switches and segmented controls, large titles, light and dark mode
- Declining a call-out now clears the screen, ready for the next call-out

## 0.03 (10 Dec 2026)
- Automatic updates from GitHub, with a banner and one-click restart; manual "Check for updates" button
- Version shown in the settings panel

## 0.02 (10 Dec 2026)
- Opens maximised and scales the layout to the window
- Standby mode: random call-outs with Windows notifications and pager tone, at Quiet, Normal, Busy or Demo frequency
- 15-minute accept/decline window; missed call-outs are logged
- Accepted jobs block new call-outs until each leg is flown and the mission is completed
- Runs in the system tray when the window is closed
- Status column in the shift log

## 0.01 (10 Dec 2026)
- First desktop release in the Ember Group livery
- Scotland base moved to Edinburgh (EGPH)
