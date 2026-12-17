# Musical Snail Race

A one-button musical platformer, part of the **aWkward snail games** line.
Formerly called Beat Runner (repo renamed from `fdimer/beat-runner`).

## Where it lives

| What | Where |
|---|---|
| Source (main) | `fdimer/musical-snail-race` |
| Mirror | `AwkwardSnail/musical-snail-race`: push every change there too, so both stay identical |
| Played copy | `musical-snail-race/app/index.html` in `fdimer/fdimer.github.io`, live at https://fdimer.github.io/musical-snail-race/app/ (`beat-runner/` there only redirects) |
| Project page | `musical-snail-race/index.html` in `fdimer/fdimer.github.io`, listed in its aWkward sn@ail section under Games |
| Business site | listed under "games" on awkwardsnail.com.au (`AwkwardSnail/awkwardsnail.github.io`) |

After changing `index.html` here, copy it and `fonts/` to the played copy and push all three repos.
The browser game is free. A Windows version for the Microsoft Store (A$1.50) is built but not
yet submitted; see "Windows app" below.

## Rules the game must keep

- **aWkward snail promise:** minimal, sensory-friendly, no flashing, no streaks or
  badges, no ads, no data collected. Animations stay gentle; respect
  `prefers-reduced-motion`.
- **Licence (LICENSE):** source-available, not open source. Free modified versions
  are allowed (credit, changes stated, different name, same licence); commercial use
  needs permission. Individual music teachers may use it in their own lessons, even
  paid; schools and organisations need a licence, including lessons teachers give
  on their behalf. Copyright: Felipe Dimer de Oliveira, trading as aWkward snail.
- **Public contact is a Hide My Email address only:** fixings_wafer1f@icloud.com.
  Never put any other personal address in the repo or its history.
- `localStorage` key stays `beatrunner` so saved scores and timing carry over.

## How it works

One file, `index.html`, plain HTML/CSS/JS, no libraries or build. Its pixel font (Press Start 2P,
SIL OFL) is in `fonts/`, loaded from there: the game requests nothing from any other site.

- **Levels** are strings in `LEVELS`: `h` = 1/2, `q` = 1/4, `e` = 1/8, spaces between
  bars. Level 5 is random (`CELLS`). Platform height `k` sets the pitch (`PENTA`).
  Levels 6 to 17 are public-domain songs with their words (`SONGS`, written with `song()`:
  bars split by `|`, notes like `q.F#4` or `hr`, one syllable per sung note, `_` for none):
  Frère Jacques, Twinkle Twinkle, Mary Had a Little Lamb, London Bridge, Ode to Joy (German
  words), Jingle Bells (chorus), Row Your Boat (6/8), Silent Night (3/4, first verse),
  This Old Man, Old MacDonald, When the Saints (starts off the beat), Amazing Grace (3/4).
  New songs go at the end, so saved scores keep their level numbers. Each
  becomes a tune like an opened one, the level's third entry. Only add songs that are in the
  public domain in Australia (words too). Clearing a level moves on to the next, up to the last.
- **Tunes from SimpleMusic** (`fdimer/SimpleMusic`, `.smusic` JSON: notes with Dur
  W/H/Q/E/S, Dot, Rest, Step = octave*7+letter, Acc; Beats; BeatTicks, 32 = whole note).
  "Open a SimpleMusic tune…" at the end of the level list reads one (`readTune`); the last 6
  are kept in `save.tunes` as `[ticks, midi or 0 for a rest]`, level id `'t'+id`, best scores
  under the same id. Real pitches sound; height `k` is the pitch scaled to 0..5.
- **Words** (`Lyric` per note, trailing "-" when the word carries on; older sheets had
  one `Lyrics` text, split one syllable per sung note as SimpleMusic does) are kept as the
  tune's third value and drawn under the beat counts by `words()`: centred, squeezed
  rather than touching, hyphen halfway to the next word. A sung tune on a narrow screen
  shows one bar per score row (`per()`).
- **`build(lev)`** turns a level or tune into `notes` (b onset and d length in clicks, nb next
  onset, f pitch) and score `marks` (notes split at bar lines into tied pieces, like
  SimpleMusic's own `buildUnits`, rests, rests filling the last bar). One click = the beat;
  a dotted beat (6/8) or notes closer than half a click switch to shorter clicks (`u`, in
  ticks). `B` clicks per bar, count-in `lead` = one bar (two if the bar is under 3 clicks),
  `per()` bars per score view (2, or 1 for bars over 4 clicks).
- **Rests** are stretches of violet ground after a note: the power bar fills over note plus
  rest, so a strong tap in a rest spends the charge and loses the next note.
- **Timing.** The jump happens on the note (jump on the beat, not land on it).
  `winFor(spb)` gives the judging window: 140 ms either side, capped at 0.22 beats
  for fast tempos. All metronome clicks are scheduled up front on the Web Audio
  clock (`clicks`), so a busy phone can't delay one. `sync()` maps the audio clock
  to `performance.now()` with heavy smoothing; `beatAt()` converts a tap time to
  beats, minus output latency (`lat`) and the player's measured delay
  (`save.cal`).
- **Timing setup** (`setup`): 4 clicks to listen, 8 to tap; the median tap offset
  becomes `save.cal`. Runs automatically before the first game.
- **Power bar** (`power`): fills over the current note; under 40% a stray tap is
  harmless, above that an early tap spends the charge and the snail falls short. It fades
  per level (`save.fade[lev]`, steps in `FADE`): a clear with 90%+ and spread within 45 ms
  fades it a step, down to none; a run that doesn't clear brings it back a step. The demo
  always shows it full.
- **Ratings** (`rate`): Perfect within 35 ms (or 30% of the window at fast tempos), Good
  within 65% of the window, else Just made it; counted on the end card.
- **Sounds**: metronome clicks; each caught note plays its pitch; a miss slides softly down
  from the platform's note (triangle wave); a cleared level plays a four-note jingle.
- **Misses** (`miss`): the snail falls, comes back faded on the next platform; the
  beat never stops. 80% of notes clears a level.
- **Drawing:** the game canvas uses blocky pixels but scrolls in real screen pixels;
  the score is engraved once per two-bar view into an off-screen canvas, and only
  the playhead moves each frame.

## Testing

There is no test suite. The previous session tested with Playwright and Chrome:
a script presses Space at chosen offsets from each note (perfect, early, late,
double taps, a simulated device delay in the timing setup, a stuttering main
thread) at 50, 80 and 140 bpm, and takes screenshots. Expose a debug hook only in
a test copy, never in the shipped file.

## Windows app (Microsoft Store)

`desktop/MusicalSnailRace`: a WPF (.NET 10) window holding WebView2, which shows the same
`index.html` and `fonts/`, copied into the app as `game/` at build time. They are served under
the made-up host `game.musicalsnailrace`; every other request and navigation is refused, so
the app is offline and collects nothing. Saved scores live in `%LOCALAPPDATA%\MusicalSnailRace`
(inside the package's own storage once installed). Browser keys, context menu and dev tools
are off.

- `packaging\pack.ps1` builds the unsigned MSIX for Store upload (self-contained, x64);
  `-Install` installs it for testing (Developer Mode). Output in `packaging\out\` (ignored).
- `packaging\make-icon-master.py` draws `icon-master.png` (the pixel snail);
  `packaging\generate-icons.ps1` makes the tiles and `app.ico` from it.
- Reserved in Partner Center: Store ID 9NX10RN3SB0H, Identity Name
  `AkwardSnail.MusicalSnailRace` (already in `packaging\AppxManifest.xml`). Price A$1.50.
  Listing text drafts are in the local, uncommitted `Claude outputs/` folder.
- After the Store release, list it on awkwardsnail.com.au with Store and source links, and
  update the project page.

## Ideas not done yet

More public-domain songs; an ARM64 package.
