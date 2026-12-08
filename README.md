# Beat Runner

A one-button musical platformer in Atari style. A square runs left to right to a 4/4 metronome, and every platform is a note: 1/2, 1/4 or 1/8. The bottom third of the screen shows the rhythm as a real score.

Play it: https://fdimer.github.io/beat-runner/app/

## How to play

Press Play, listen to the four-beat count-in, then tap the screen (or press Space or the up arrow) on each note. Esc stops.

- The power bar fills over the current note. Green is strong enough to reach the next platform; white is exactly on the beat.
- Jump too early and the jump falls short. The charge is spent, so that note is lost.
- The beat never stops. After a fall the square reappears on the next platform.
- Hitting 80% of the notes clears a level. There are five levels, the last one random, and the tempo runs from 50 to 140 bpm.

After each run you see your average timing error and its spread in ms. Bluetooth audio adds delay, so use a built-in speaker.

## Code

Everything is in `index.html`: plain HTML, CSS and JavaScript, no libraries or build step. Open it in a browser to run it.

Levels are strings in `LEVELS` (`h` = 1/2, `q` = 1/4, `e` = 1/8, a space between bars). `WIN` is the timing window in beats either side of a note. The audio clock drives the metronome, the movement and the judging.

The copy on the website is `beat-runner/app/index.html` in `fdimer/fdimer.github.io`; copy `index.html` there after a change.

Built with Claude.

## Licence

Free for personal use, and for individual music teachers to use in their own lessons, paid or not. Schools and other organisations need authorisation or a licence first. No other commercial use, and no repackaging into other products, paid or free. See [LICENSE](LICENSE).

School licences and other permissions: fixings_wafer1f@icloud.com
