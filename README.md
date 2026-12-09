# Musical Snail Race

A one-button musical platformer in Atari style. A snail runs left to right to a 4/4 metronome, and every platform is a note: 1/2, 1/4 or 1/8. The bottom third of the screen shows the rhythm as a real score.

Play it: https://fdimer.github.io/musical-snail-race/app/

## How to play

The first time, a short timing setup has you tap along with some clicks, so the game can allow for the delay of your speaker or headphones. Redo it with "Set up timing" if you change them.

Press Play, listen to the four-beat count-in, then tap the screen (or press Space or the up arrow) on each note. Esc stops.

- The power bar and the snail's shell fill over the current note. Green is strong enough to reach the next platform; white is exactly on the beat.
- Jump too early and the jump falls short. The charge is spent, so that note is lost.
- The beat never stops. After a fall the snail reappears on the next platform.
- Hitting 80% of the notes clears a level. There are five levels, the last one random, and the tempo runs from 50 to 140 bpm.

After each run you see your average timing error and its spread in ms.

## Code

Everything is in `index.html`: plain HTML, CSS and JavaScript, no libraries or build step. Open it in a browser to run it.

Levels are strings in `LEVELS` (`h` = 1/2, `q` = 1/4, `e` = 1/8, a space between bars). `winFor` sets the timing window: 140 ms either side of a note, less at fast tempos. The clicks are all booked in advance on the audio clock, which also drives the movement and the judging.

The copy on the website is `musical-snail-race/app/index.html` in `fdimer/fdimer.github.io`; copy `index.html` there after a change.

Built with Claude.

## Licence

Free for personal use, and for individual music teachers to use in their own lessons, paid or not. Schools and other organisations need authorisation or a licence first. No other commercial use, and no repackaging into other products, paid or free. See [LICENSE](LICENSE).

School licences and other permissions: fixings_wafer1f@icloud.com
