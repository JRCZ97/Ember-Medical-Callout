'use strict';
// Call from the desktop host or a native bridge, outside the browser renderer.
// Ship the EXE as a real file beside this module. Only pass user-approved paths.
const { execFile } = require('node:child_process');
const { createHash } = require('node:crypto');
const { createReadStream } = require('node:fs');
const { join } = require('node:path');
const exe = join(__dirname, 'Ember-AW139-Setup.exe');
const expected = '1801e29ac23d4fc2bb985fec8a3a87029543ff65b9b90e02f817d3681ed65c37';

async function runAW139(action = 'install', { xpRoot, aircraft } = {}) {
  if (!['check', 'install', 'verify', 'restore'].includes(action)) throw Error('Unknown action');
  const args = ['--silent', '--' + action];
  for (const [name, value] of [['--xp-root', xpRoot], ['--aircraft', aircraft]]) {
    if (value == null) continue;
    if (typeof value !== 'string' || !/^[A-Za-z]:[\\/]/.test(value)) throw Error('Expected an absolute local path');
    args.push(name, value);
  }
  const hash = createHash('sha256');
  for await (const chunk of createReadStream(exe)) hash.update(chunk);
  if (hash.digest('hex') !== expected) throw Error('Unexpected AW139 installer build');
  return new Promise((resolve, reject) => {
    execFile(exe, args, { windowsHide: true, shell: false, encoding: 'utf8' }, (error, stdout) => {
      if (error && typeof error.code !== 'number') return reject(error);
      try {
        const result = JSON.parse(stdout.trim());
        if (result.code !== (error ? error.code : 0) || result.ok !== (result.code === 0))
          throw Error('Unexpected installer result');
        resolve(result); // Includes recoverable errors such as multiple aircraft.
      } catch (err) { reject(err); }
    });
  });
}

// The host provides the actual folder picker, progress state and status label.
// An ambiguous match opens the picker only after the installer declines to write.
function bindAW139Install({onClick, setBusy, showStatus, chooseAircraft, xpRoot}) {
  let busy = false;
  onClick(async () => {
    if (busy) return;
    busy = true;
    try {
      setBusy(true);
      showStatus('Checking the AW139 and installing Ember Air Ambulance…');
      let result = await runAW139('install', {xpRoot});
      if (result.code === 13 && chooseAircraft) {
        const aircraft = await chooseAircraft(result.candidates);
        if (!result.candidates.includes(aircraft)) { showStatus('Installation cancelled.'); return; }
        result = await runAW139('install', {xpRoot, aircraft});
      }
      showStatus(result.message);
      return result;
    } catch (error) {
      showStatus('AW139 setup could not finish. ' + error.message);
    } finally {
      busy = false;
      setBusy(false);
    }
  });
}
module.exports = { runAW139, bindAW139Install };

