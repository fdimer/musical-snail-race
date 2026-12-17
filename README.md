# Musical Snail Race

An aWkward snail game. A one-button musical platformer in Atari style: a snail runs left to right to a 4/4 metronome, and every platform is a note, 1/2, 1/4 or 1/8. The bottom third of the screen shows the rhythm as a real score.

Play it in your browser: https://fdimer.github.io/musical-snail-race/app/

## How to play

The first time, a short timing setup has you tap along with some clicks, so the game can allow for the delay of your speaker or headphones. Redo it with "Set up timing" if you change them.

Press Play, listen to the four-beat count-in, then tap the screen (or press Space or the up arrow) on each note. Esc stops.

- The power bar and the snail's shell fill over the current note. Green is strong enough to reach the next platform; white is exactly on the beat.
- Jump too early and the jump falls short. The charge is spent, so that note is lost.
- The beat never stops. After a fall the snail comes back, faded, on the next platform.
- Hitting 80% of the notes clears a level. There are seventeen levels: rhythms that get harder, a random shuffle, then twelve public-domain songs with their words under the score (Frère Jacques, Twinkle Twinkle, Mary Had a Little Lamb, London Bridge, Ode to Joy, Jingle Bells, Row Your Boat, Silent Night, This Old Man, Old MacDonald, When the Saints and Amazing Grace), and the tempo runs from 50 to 140 bpm.

## Your own tunes

Write a tune in [SimpleMusic](https://fdimer.github.io/music-editor/), save it as a `.smusic` file, then pick "Open a SimpleMusic tune…" at the end of the level list. The tune becomes a level: you hear its real notes, and the platforms rise and fall with the melody. Words written under the notes show under the score. Whole notes, dotted notes, rests (don't jump: wait them out) and any time signature work. When a tune has sixteenth notes, or is in 6/8, each click counts a shorter note. The last six tunes stay in the list on your device; nothing is uploaded.

After each run you see your average timing error and its spread in ms.

Each note you catch is rated Perfect, Good or Just made it. When you clear a level with steady timing, its power bar fades a little, until you play by ear alone; it comes back if you struggle.

## Windows app

A Windows version for the Microsoft Store is on the way. It is the same game in a small window, and it works offline. Building it yourself: `desktop/MusicalSnailRace` (WPF, .NET 10, WebView2), packaged with `packaging/pack.ps1`.

## Code

The game is `index.html`: plain HTML, CSS and JavaScript, no libraries or build step. Its pixel font, Press Start 2P (SIL Open Font Licence), is in `fonts/`. Open it in a browser to run it. `CLAUDE.md` explains how it works and how to release changes.

## Licence

Free to play, learn from and build on. You may publish a changed version if it stays free, credits the original, uses a different name and keeps the same licence. Individual music teachers may use it in their own lessons, paid or not; schools and other organisations need authorisation or a licence first. No commercial use without permission. See [LICENSE](LICENSE).

Permissions and school licences: fixings_wafer1f@icloud.com

Built with Claude.
