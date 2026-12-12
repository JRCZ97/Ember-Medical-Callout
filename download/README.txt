Ember Medical Call-out  -  version 0.19
==========================================

A desktop app for flight-simulation aeromedical flying. It puts you on 24/7
standby for the Ember Medical Falcon 8X fleet (G-EMLN, G-EMNI, G-EMNW, G-EMSC,
G-EMWL and G-EMED) and pages you with random call-outs: callsigns, legs, local
times, block times, cruise levels, crew and patients.

Getting started
---------------
1. Unzip this folder somewhere you can write to, such as your Desktop or
   Documents (not Program Files). The updater needs to write there.
2. Double-click "Ember Medical Call-out.exe". It opens maximised.
3. The first time, Windows may show "Windows protected your PC" because the app
   is not code-signed. Click "More info", then "Run anyway".

Standby and call-outs
---------------------
- Pick your aircraft at the top. Random call-outs come for that aircraft.
- Standby is on by default. Choose how often: Quiet (2-5 h), Normal (45-180 min),
  Busy (15-60 min) or Urgent (1-3 min). Night-time gaps are longer.
- When a call-out arrives you get a Windows notification and the pager tone, and
  the window comes to the front (both can be switched off).
- You have 15 minutes to Accept or Decline. Unanswered call-outs are logged as
  missed and passed to another crew.
- Once you accept, you are on task: no new call-outs arrive and the Call out
  button is locked until you mark each leg as flown and press Mission complete.
  Abandon stands the job down (press it twice).
- Closing the window keeps the app running in the system tray, still on standby.
  Right-click the tray icon to open it, pause or resume call-outs, or quit.

Start with Windows (optional)
-----------------------------
Press Windows+R, type  shell:startup  and press Enter, then put a shortcut to
"Ember Medical Call-out.exe" in the folder that opens.

Requirements
------------
- Windows 10 or 11, 64-bit, with the Microsoft Edge WebView2 Runtime (built into
  Windows 11 and almost all Windows 10 PCs). If the window stays blank, install
  the "Evergreen" runtime from Microsoft's WebView2 download page.
- No internet connection is needed. SimBrief buttons open SimBrief in your web
  browser.

Briefings, statements and reports
  Accepting a call-out saves a pre-flight briefing pack to Documents > Ember
  Medical > Briefings; monthly statements go to Statements.
  When you complete a mission, an Ember Group mission report PDF is saved to
  Documents > Ember Medical > Mission reports and opened.

Live flight map (X-Plane 12 and SimBrief)
  The "Live flight" panel connects to X-Plane 12 (12.1.1 or later) by itself
  while X-Plane is running, and shows your aircraft on the map. In X-Plane,
  Settings > Network must not have incoming traffic disabled. Put your SimBrief
  username or Pilot ID in the sidebar, generate the flight on SimBrief, then
  press "Load SimBrief plan" to draw the route. The map needs the internet.
  Each touchdown is measured (landing rate, G, bounces) and saved on the
  Flight log tab.
  Microsoft Flight Simulator works too: install FSUIPC7 and the app connects
  through it.
  If the web connection doesn't work, install the XPUIPC plug-in in X-Plane
  and the app will use that instead (Connection: Automatic or XPUIPC).

Updates
-------
The app checks GitHub for updates when it starts and every 3 hours, downloads
new versions by itself and asks you to restart. You can also press "Check for
updates" in the settings panel. Keep "resources.neu" next to the .exe.

Your data
---------
Your settings, current job and shift log are saved in a ".storage" folder next to
the .exe. Keep the .exe and that folder together if you move the app.

For flight simulation only. Aircraft, callsigns, people and medical details are
invented; hospital names are real places used as destinations.
Fonts: Barlow and Inter, SIL Open Font License.
