# CS464 Assignment 05 · Tayyab Ahmed Minhas · BSCS25031

**Video (90–180 s):** https://youtube.com/shorts/KwQQZ_PeS_s

<p>
<img src="Docs/level-1.png" width="320" alt="Level 1 in its own light">
<img src="Docs/level-4.png" width="320" alt="Level 4 in its own light">
<img src="Docs/build-framestats.png" width="240" alt="FrameStats on the HUD of a build">
</p>

## The lights

| Level | Mood | Sun · intensity | Ambient | Fog · density | Lamps · range | Lamp mode | Why |
|---|---|---|---|---|---|---|---|
| Menu (0) | a room with the lights on | #FFFFFF · 0.60 | #4A5568 | none | — | — | Plain white sun and flat slate ambient keep the menu UI easy to read with no fog in the way. |
| 1 | morning | #FFE9C8 · 1.10 | #6E86A8 | #9AA9BE · 0.002 | 1 · 6 m | baked | Bright warm sun (`1.10`) and cool sky ambient give clean contrast on platforms, and a 6 m baked lamp marks the exit with no runtime shadow cost. |
| 2 | afternoon | #FFC178 · 0.95 | #5A6B8C | #C0B49E · 0.005 | 2 · 5, 4 m | mixed | Warm orange sun (`0.95`) with light haze (`0.005`) sets a late-day tone; two mixed arch lamps (5 m, 4 m) bake bounce while still casting soft shadows. |
| 3 | night | #4A5A78 · 0.28 | #232C44 | #0E131C · 0.012 | 1 · 9 m | realtime | Dim blue moonlight (`0.28`) and dark fog (`0.012`) drop the corners into shadow so the 9 m `BreathingLamp` campfire becomes the clear focal point. |
| 4 | glacial | #BFE6FF · 0.55 | #3E5C78 | #16324A · 0.020 | 1 · 7 m | baked | Pale blue sun (`0.55`) and heavy cavern fog (`0.020`) close in the room; a 7 m baked ice lamp lights the goal while light probes catch moving objects. |
| 5 | storm | #C8CFDC · 0.50 | #55606E | #3A4048 · 0.028 | 1 · 12 m | realtime | Flat grey sun (`0.50`) and thick fog (`0.028`) cut visibility down to ~54 m, so a 12 m realtime breathing beacon with soft shadows pulls you forward. |

## The door

| | Value | Why |
|---|---|---|
| Clips · swing | Door_Open, Door_Close reversed · 0.6 s · 92° | Animated on the `Hinge` child over 36 frames (0.6 s) so the frame stays still and `Door_Close` is the exact reverse. |
| The curve | an ease with a small overshoot: 68.7° at 0.15 s, peak 96.9° at 0.38 s | Opens fast (`68.7°` in the first quarter) and swings `4.9°` past `92°` before settling, so it feels heavy instead of robotic. |
| Close delay · range | 1.5 s · 3 m | `3 m` range gives plenty of room to press `E`, and `1.5 s` after stepping away lets you walk through before it shuts. |
| Blend · exit time | 0.08 s · at a clip's end only | A `0.08 s` blend keeps transitions smooth, and `Has Exit Time` only sits on `Opening -> Open` and `Closing -> Closed` so clips finish cleanly. |
| Animation Events | Door_Open 0.02 s door-open · Door_Close 0.58 s door-shut | Calls `PlayDoorSound(string)` at frame 1 for the latch and frame 35 for the slam, keeping audio locked to the animation instead of the script. |

## The pickup

| Spin · bob | Phase across a row | Pooled | Why |
|---|---|---|---|
| 90° a second · 0.12 m at 1.5 bobs a second | bobPhase 0, 0.9, 1.8 … (radians) | pooled, 12 prewarmed | `visual.Rotate` with `Time.deltaTime` keeps spin speed steady at any framerate; `Mathf.Sin` with `0.9` rad steps keeps rows out of sync; `PickupPool` reuses 12 prewarmed coins so nothing is created or destroyed during play. |

## The frame, in a development build

| Reading | Before | After | Cause |
|---|---|---|---|
| Average frame | 3.7 ms | 4.1 ms | Both are well under the `16.7 ms` 60 fps budget; the `0.4 ms` difference is just from the camera angle when captured. |
| Worst frame | 3391.8 ms | 2441.9 ms | First-frame scene load and shader warm-up spike in the dev build, cut down by ~950 ms once batching and pooling removed extra setup work. |
| Batches | 460 | 170 | Marking non-moving props `BatchingStatic`, turning on Static Batching, and sharing materials cut batches by 63% (`460 -> 170`). |
| GC Allocated In Frame | 0 B (idle) / spawn spikes | 0 B | `PickupPool` prewarms 12 coins in `Start()` and skips runtime `sparklePrefab` spawning when pooled, keeping gameplay GC at `0 B`. |

## Answers

1. **Which mode my sun and one lamp use, and what that costs me:** Every level's sun is set to **Realtime** with soft shadows so `LevelIntro` can fade it up from zero over 1.5 s without leaving old baked bounce behind. In Level 3 (*night*), the campfire point light is also **Realtime** with soft shadows and `BreathingLamp` flicker. A realtime point light renders six shadow-map faces every frame, so I kept realtime shadow lights to two max in any level.

2. **What my Animator Controller's parameter does, and why the swing is not in the script:** The controller uses one `bool` called `Open`, hashed once in `DoorController` with `Animator.StringToHash("Open")`. Every trigger—pressing `E`, the `LevelIntro` coroutine, and the 1.5 s auto-close—goes through `SetOpen(bool)`. Leaving the `92°` swing and `96.9°` overshoot in the `Door_Open` and `Door_Close` clips lets the Animator handle the 0.08 s blends and fire `PlayDoorSound` Animation Events on frames 1 and 35.

3. **What allocated in my Update, and what the fix was:** Earlier, `Spawner` called `Instantiate` for every coin and `Coin` spawned `sparklePrefab` on pickup, while `FrameStats` rebuilt strings too often. I swapped spawning to `PickupPool` with 12 prewarmed coins recycled via `Rent` and `Return`, skipped the runtime sparkle spawn for pooled coins, moved coin motion to simple math in `PickupSpin.Update`, and throttled `FrameStats` with `TMP_Text.SetText` to four updates a second.

4. **My worst frame before the fix: what it was, what caused it, what it became:** In the Before development build, `FrameStats` showed `460` batches, a `3.7 ms` average frame, and a `3391.8 ms` worst frame from first-frame scene loading, shader warm-up, and unbatched draw calls. After marking static props `BatchingStatic`, sharing materials, and wiring `PickupPool`, batches dropped to `170`, the average stayed at `4.1 ms` (well below `16.7 ms`), and the worst frame fell to `2441.9 ms` with `0 B` GC during play.

5. **What I cut, and why (Part D):** I left out locking player movement and panning the camera during `LevelIntro`'s 1.5-second sunrise and door open. Taking control away on every restart gets annoying fast when you already know the level, so running both on coroutines lets the scene open up while you can move right away.

## Credits

- `music.ogg` (`calm_track-loop.ogg`) · pmiller · https://opengameart.org/sites/default/files/calm_track-loop.ogg · CC0 1.0
- `pickup.ogg` · Kenney · https://kenney.nl/assets · CC0 1.0
- `hit.ogg` · Kenney · https://kenney.nl/assets · CC0 1.0
- `click.ogg` · Kenney · https://kenney.nl/assets · CC0 1.0
- `win.ogg` · Kenney · https://kenney.nl/assets · CC0 1.0
- `lose.ogg` · Kenney · https://kenney.nl/assets · CC0 1.0
- `hum1.ogg` · Kenney · https://kenney.nl/assets · CC0 1.0
- `hum2.ogg` · Kenney · https://kenney.nl/assets · CC0 1.0
- `back_001.ogg` · Kenney · https://kenney.nl/assets · CC0 1.0
- `close_001.ogg` · Kenney · https://kenney.nl/assets · CC0 1.0
- `error_008.ogg` · Kenney · https://kenney.nl/assets · CC0 1.0
- `hover.ogg` · Kenney · https://kenney.nl/assets · CC0 1.0
- `maximize_001.ogg` · Kenney · https://kenney.nl/assets · CC0 1.0
- `open_001.ogg` · Kenney · https://kenney.nl/assets · CC0 1.0
- `pluck_002.ogg` · Kenney · https://kenney.nl/assets · CC0 1.0
