# Smoothie

A client-side performance mod for SPT. Bots stay sharp, your frame rate stays smooth.

Much of what eats your CPU in SPT is work nobody sees: bots animated at full speed 200 m
behind a wall, buildings drawn behind other buildings, level of detail worked out every frame
for objects too far away to draw. Smoothie cuts that waste without changing what bots do or
what you see.

## What it does

| | Vanilla | With Smoothie |
|---|---|---|
| Far or unseen bots | animated every frame | fewer updates (down to 15/s on screen at 200 m, 10/s off screen); fighting and audible bots stay smooth |
| Close bots you can't see | full hand and head aiming | skipped until you have a line of sight |
| Small gear on far bots | always drawn | skipped past 60 m (lasers and lights stay) |
| Corpses | ragdoll for 15–30 s | settle after 5 s (left to Rupture when it's installed) |
| Level objects behind nearer ones | drawn, shadows too | not drawn while fully covered (checked against your scope's view too) |
| Lamps lighting only rooms you can't see | lit, shadows drawn | skipped until their light may come into view |
| Level of detail for objects behind you or too far to draw | worked out every frame | skipped |
| Huge bot counts when you host | freezes on spawn waves | only as many as fit, gear built a bit per frame |
| Requests to the SPT server | a new connection every time | one connection kept open |

Scope zoom counts: through a 4x scope a bot 200 m away is treated like one at 50 m. A few
things the game wastes every frame are fixed too, like the main menu's background video
playing through your whole raid.

## Engine code patch

Smoothie rewrites a few of Unity's per-frame loops in memory (`UnityPlayer.dll`) to do the same
work faster, and reads some of Unity's internal data directly. Nothing on disk changes, and it
only applies to the exact engine build it was made for: Smoothie checks the build id and the
original bytes first, and on any other build these parts switch themselves off and the log says
so. Untick **Faster engine culling loops (code patch)** in the F12 menu to put Unity's code back.

**On SPT 5.0.0 (EFT 1.3.5.1) the engine patches are off.** Its `UnityPlayer.dll` is build
`F4251B64C860449F81C850EDAF6036DC1`; the patches were made for `3C9C828B7504489DB8FD348F0F90ADE01`.
Smoothie notices, and these parts stay off: the engine culling loops, skipping LOD work for
objects out of view, the cheaper animator pauses, and the direct reads of Unity's renderer data
(hiding covered objects still works, through Unity's own API). F12 shows two settings as
"not made for this game version".

**Hiding covered objects is also unavailable on SPT 5.0.0.** EFT 1.3.5 runs Unity 6, which only
keeps the engine's internal calls that the game's own code uses, and the game never reads the
GPU depth buffer back. Without that readback the check can't run, so **Hide objects covered by
nearer ones**, **Skip lamps lighting only covered areas** and **Covered objects also stop casting
shadows** show "(disabled: ...)" in F12 and stay off. Everything else works as described above.
How the patches were found and how to redo them after a game update is in
`src/Smoothie/EnginePatch.cs` and `tools/engine-patches/`.

## Compatibility

- **Client-side only.** Nothing goes on the server.
- **Fika is optional.** Works offline, as a Fika host and as a Fika client.
- **Rupture:** Smoothie's corpse settle time switches itself off when Rupture is installed.
- **AI Limit:** works alongside it; AI Limit switches far bots off, Smoothie makes the rest cheaper.

## Install

Needs SPT `5.0.0` (EFT 1.3.5.1, IL2CPP). For SPT 4.1.6, use Smoothie 1.1.x. Extract the zip into
your SPT folder, so you end up with:

```
<SPT>/BepInEx/plugins/Smoothie/Smoothie.dll
<SPT>/BepInEx/plugins/Smoothie/SmoothieNative.dll
```

`BepInEx/LogOutput.log` shows `Loading [Smoothie ...]` when it loaded.

## Changes in 1.2.1 (SPT 5.0.0)

- Hiding covered objects checks for the GPU readback it needs once, at start, and stays off when the
  game lacks it, instead of failing in the first raid.
- **Run physics at most 60 times a second** is off by default: objects moved by physics can look
  jittery at high frame rates on 1.3.5.

## Changes in 1.2.0 (SPT 5.0.0)

- Built for SPT 5.0.0 / EFT 1.3.5.1 (IL2CPP, BepInEx 6), from the SPT 5.0 port of 1.1.1.
- The scope check reads the new optic camera managers (1.3.5 moved `IsAnyOpticCameraRendering`).
- The server responses follow 1.3.5's `ResponseData`.
- **Keep server connection open** is off by default: 1.3.5 changed the game's request path, and
  this feature isn't proven on it yet. Turn it on in F12 to try it.
- Engine patches are off on this build (see **Engine code patch**).

## Settings

Everything is in the F12 menu under **Smoothie** and applies straight away. The defaults are the
recommended ones; each setting's description explains what it does. **Show advanced settings**
reveals the sliders and the testing tools, including **Turn off all fixes (A/B test)** to compare
with vanilla and a performance overlay.

The ones you may want to change:

- **Hide objects covered by nearer ones** (on): something coming into view can show up a few
  frames late while you move.
- **Draw level objects grouped by material** (on): moves a little work to the graphics card; if
  the overlay shows GPU wait going up, switch it off.
- **Prevent memory cleanup stutters in raids** (off): pauses memory cleanup again after the
  inventory turns it back on. Only on PCs with enough RAM.

## Building

You need the .NET 10 SDK, gcc and mingw-w64 (for `SmoothieNative.dll`, built by
`src/SmoothieNative/build.sh`), and the path to your SPT folder.

```bash
cp .env.example .env    # set SPT_PATH, then:
./package.sh            # builds Smoothie_<version>.zip

export SPT_PATH=/path/to/SPT                    # MSBuild doesn't read .env
dotnet build -p:SptDeploy=true                  # compile and install into your game
dotnet run --project tests/Smoothie.SelfCheck   # run the checks
```

## Licence

[CC BY-NC-SA 4.0](LICENSE), same as SPT and Fika.
