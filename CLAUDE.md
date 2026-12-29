# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

Unity 2D app for drawing and playing back rugby plays: place players, draw each player's running line, attach events (such as a pass) to points on a line, then animate.

## Commands

The `unity` CLI drives the project; it lives in `~/.unity/bin` if it is not on PATH. Run from the repo root.

```bash
unity status                                   # is an Editor connected?
unity recompile                                # compile in the open Editor, report errors
unity command console get --level error        # read the Editor console
unity command test run --mode editor --filter MyFixture.MyTest   # one test, open Editor
unity test --mode EditMode --filter MyFixture.MyTest             # one test, Editor closed
unity build --target StandaloneOSX --output Builds/SportPlaybook.app   # player build, Editor closed
```

- `unity recompile` and `unity command` need an open Editor that has loaded `com.unity.pipeline`. If `unity status` lists nothing while Unity is open, ask the user to focus the Unity window. The `unity-pipeline` skill covers these commands in depth.
- `unity test` and `unity build` start their own Editor, and Unity allows one Editor per project.
- Tests can reference `SportPlaybook.Core` (`Assets/Core`) but not `Assembly-CSharp`, which holds all other game code. EditMode tests are in `Assets/Tests/EditMode`.
- EditMode tests fail with "An unexpected error happened while running tests" while the Editor is in Play Mode. Wait for the user to leave Play Mode, or ask them to.
- `CorruptManifestIsBackedUpAndLogged` logs a "manifest is corrupt" error on purpose, so ignore that one in the console after a test run.

With no connected Editor, type-check using Unity's bundled compiler. It covers `Assembly-CSharp` only and reuses the file list from the last Editor compile, so changes to `Assets/Core`, tests and newly added scripts are missed:

```bash
OUT=$(mktemp -d)
R=/Applications/Unity/Hub/Editor/6000.4.0f1/Unity.app/Contents/Resources/Scripting
grep -vE '^[-/](out|refout|analyzer|additionalfile|generatedfilesout)' Library/Bee/artifacts/*.dag/Assembly-CSharp.rsp > "$OUT/check.rsp"
"$R/NetCoreRuntime/dotnet" "$R/DotNetSdkRoslyn/csc.dll" /nologo /noconfig @"$OUT/check.rsp" /out:"$OUT/Check.dll"
```

## Conventions

- Change scenes and prefabs through the `unity` CLI or Editor APIs, which keep file IDs and references valid. Treat their YAML as read-only: search it, never edit it. If no Editor is connected, ask the user to open one.
- Put new game logic in plain C# classes in `Assets/Core`, with EditMode tests, and keep MonoBehaviours to input, scene references and calls into that logic. Pass in file paths and the current time, so tests never touch real saved plays.
- Stay on the existing stack: the Built-in Render Pipeline, uGUI for UI, the Input System package, and coroutines for work that spans frames. Ask before introducing an alternative.

## Definition of done

1. The code compiles: `unity recompile`, or the type-check above when no Editor is connected.
2. EditMode tests pass.
3. The Editor console shows no errors.
4. The user has a short list of visuals and interactions to check by hand, if the change affects any.

Report any step that could not be run, such as the console check with no Editor connected.

## Architecture

### Scenes

- `HomePage` lists, creates and deletes plays, then loads the pitch scene named in `LandingPageController.pitchSceneName`.
- `RugbyPitch` is the pitch scene in the build settings. It has the event, rewind and speed controls and `PitchSessionBootstrap`, but its `Players.prefab` holds UI slots with no `Player` components.
- `RugbyPitch2` is outside the build settings. It has a working `Player` and the draw/edit button, but no `PlayerMenuScript`, so the code that reads `PlayerMenuScript.players` finds nothing.

Neither pitch scene supports the full flow, so check which one a feature is wired into before changing or testing it.

### Drawing and playback

Each `Player.prefab` carries `Player`, `PlayerMovement`, `LineCreator`, `LineDestroyer` and `MoveWithMouse`. `DrawAndEdit.isDrawAndEditMode` decides whether a press on a player draws a line or drags the player.

1. `Player` detects the press and calls `LineCreator.MakeLine`, which instantiates `Line.prefab` as a child and sets `Player.runningLine`.
2. `LineCreator.Update` feeds pointer positions to `Line`, which owns the points, the `LineRenderer` and the `EdgeCollider2D`.
3. In event mode, clicking a line stores an `EventInformation` and vertex index on that `Line`. Only pass events can be placed.
4. `PlayButtonScript.LightTheBeacons` calls `Player.GondorCallsForAid` on each player, which starts the `PlayerMovement.MusterTheRohirrim` coroutine. It walks the points and triggers `LineBasedEvent.DoEvent` at the event's vertex.

Shared state is static: `PlayerMenuScript.players`, `Player.ballCarrier`, `EventModeButtonScript.isEventModeEnabled` and the current type in `EventTypeHandler`.

### Saving

- `PlayStore` (Core) reads and writes the manifest, `manifest.json` (names and timestamps), and creates and deletes `<id>.json` play files in the folder it is given. `PlayLibrary` wraps it with the real folder, `Plays` under `Application.persistentDataPath`, and the current time.
- `PlaySessionContext` (static) carries the active play and its JSON from `HomePage` to the pitch. `PitchSessionBootstrap` waits one frame for `PlayerMenuScript.Start` to fill `players`, then applies the JSON through `PlaybookSaveLoad`.
- `PlaybookSaveLoad` converts between scene objects and `PlayData`, matching players by `playerNumber`. No button or code calls `SavePlay` yet.

## Gotchas

- Read pointer input through `PointerInput`, which handles mouse and touch. The project uses only the Input System package, so `UnityEngine.Input` throws. `InputSystemUiEnsure` replaces legacy UI input modules at runtime.
- `Player.prefab` serializes `runningLine` as the `Line.prefab` asset. A player who has not drawn can therefore have a non-null `runningLine` whose `GetLine()` returns null.
- `Destroy` takes effect at the end of the frame, so `GetComponentInChildren<Line>()` still finds a line just removed by `LineDestroyer.DeleteLine`, while `Player.runningLine` is already null.
- Buttons call methods by name from scene and prefab YAML. Before renaming or deleting a public method, search `*.unity` and `*.prefab` for it.
- Move or rename assets together with their `.meta` files, because scenes reference scripts by the GUID stored there.
