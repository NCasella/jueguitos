# CLAUDE.md

Guidance for AI agents working in this repository.

## Guiding principle

Favor clean, well-designed code over code that merely "makes it work." Quality is
the point of this document. When a quick fix would conflict with good design, flag
it or ask rather than bolting it on.

This project is a Unity game (Unity 6, `6000.5.7f1`). Your own code lives in
`Assets/Scripts/`.

## Game concept

The game has two worlds — a **third-person** world (Resident Evil–style fixed
camera angles) and a **first-person** world. They **share the same geometry but
nothing else**. Each world has its own:

- enemies
- items
- props (their textures/materials may differ per mode)
- gameplay rules
- inventory
- player position
- ambience (lighting, sounds)

A new enemy, prop, or item belongs to **one** world's root, not both. Materials are
mode-specific.

Swapping perspective is **event-driven**: `ModeManager.Toggle()` broadcasts
`ActionsManager.OnModeChanged`, and systems (`CameraSwitcher`, `WorldSwitcher`,
mode-gated `ModeBehaviour` components) react. Nothing is hard-wired to the swap.

**Target: per-world persistent state** — each world remembers the player position
and its own state across swaps. (The current reset-on-swap behavior is a temporary
simplification to be replaced.)

Items use **one unified `Item` abstraction** — "a gun is an item that could shoot."
`Use()` is the stable seam. There are no per-category managers and no enum
type-tags; identify variants by type or direct reference.

## Conventions

- `I`-prefixed interfaces (`IGun`, `IDamageable`, `ICommand`).
- `_camelCase` for private fields.
- Expose serialized state as a `[SerializeField]` field paired with an
  expression-bodied property (`public int Damage => _damage;`).
- **Interface-first**: depend on abstractions, not concrete types. Do not leak a
  concretion through an interface (e.g. an interface method should take `IGun`,
  not `Gun`).
- Every file has a **namespace** matching its folder path. A folder name must not
  collide with a type it contains or a heavily-used engine type; when it would, pick
  a distinct name (see the naming notes under *Architecture*).
- **No explanatory comments.** Write self-documenting code — clear names over
  commentary.

Existing code may not follow all of these yet. Follow this document, not the
surrounding code, and do not propagate patterns that contradict it.

## Project layout

`Assets/Scripts/` holds **only code** (`.cs`, and later `.asmdef`s). Authored
ScriptableObject instances do **not** live under `Scripts/` — they go in
`Assets/ScriptableObjectsData/`, organized by domain.

Script *definitions* stay in `Scripts/` (e.g. `Scripts/Audio/SoundEvent.cs`);
only the `.asset` instances live in the data folder. Imported media (raw
`AudioClip`s, models, textures) stays in its media folder (`Audio/`, etc.); a
`SoundEvent` references its clips by GUID across folders. Move and rename assets
in the Unity Editor so references and `.meta` GUIDs are preserved.

## SOLID

Apply SOLID pragmatically, within Unity's grain — do not fight the engine. Aim for
the ideal:

- **S** — one reason to change per class. Keep input, state, and behavior separate.
- **O** — extend via new types/strategies, not by editing branching logic.
- **L** — subtypes honor their base/interface contract; no `NotImplementedException`
  in an implemented interface.
- **I** — small, focused interfaces; do not force empty implementations.
- **D** — high-level code depends on abstractions; keep pure logic out of engine
  glue where practical.

## Design patterns

Follow and extend the patterns already in use. Consider a pattern only when it
removes real coupling or duplication — never for its own sake.

- **Command** — `ICommand`, `EventQueueManager` (actions/input).
- **Strategy** — movement and weapon-fire behavior.
- **Observer** — events via `ActionsManager` (`OnModeChanged`, `OnGameOver`,
  `OnInventoryChanged`).
- **State** — the world/mode swap.
- **Component** — composable `MonoBehaviour` behaviors (Unity's model).
- **Type Object** — `Item : ScriptableObject` and its subclasses (data-defined
  variants).

**Singletons / global access.** A singleton is a reasonable choice for genuinely
single, cross-cutting infrastructure — the event queue, a global event hub
(`ActionsManager`), UI, audio. For stateful *gameplay*, prefer explicit references
(`[SerializeField]`) or ScriptableObject event channels, so behavior isn't locked to
an "exactly one" assumption that fights the two-worlds design.

## Guardrails

Never directly edit Unity-generated or managed files:

- `.meta` files
- `*.csproj`, `*.sln`
- `Library/`, `Temp/`, `obj/`

Do **not** hand-edit serialized `.unity` (scene), `.prefab`, or `.asset` data — fix
those in the Unity Editor.

**Materials (`.mat`):** Unity nulls texture links on reimport. If material texture
references break, `git restore` the `.mat` files — do not reimport-all.

You are **not** confined to `Assets/Scripts/`. Work elsewhere in the project when the
task needs it or when asked.

## Verification

You **cannot build or run** the game — verification happens in the Unity Editor,
which the user runs. Compensate:

- Re-read your changes before finishing.
- Check that symbols and namespaces resolve against existing code.
- Avoid half-finished edits.
- **Flag anything you could not verify.** Never claim code runs or compiles when you
  have not confirmed it.

## Architecture: emerging / TBD

The architecture is still forming. When an architectural or design decision is made,
record it here so the doc stays the source of truth.

- **Weapon loadout is data-driven.** A `WeaponItem` owns its `Gun` prefab
  (`WeaponItem.GunPrefab`). The player's loadout is declared once, as the starting
  items seeded into each world's `PlayerInventory`; `Equipment` instantiates a gun
  per `WeaponItem` present in the bag, snaps it to a serialized `_socket`, and equips
  the selected slot. There is no parallel gun list on `Equipment` and no `WeaponItem`
  back-reference on `Gun` — the item is the single source of truth.

- **World membership, not mode gating, is how a world-owned object turns off.** A
  first-person-only actor lives under the `First Person World` root and
  `WorldSwitcher` deactivates it on swap. `ModeBehaviour` is for components on
  *shared* objects (the Player), where the GameObject must stay alive in both
  worlds. Don't do both for the same object — that gives the swap two authorities.
- **AI drives the same movement strategies as input does.** `Actors.AI` enqueues
  `CmdPlayerTurn` / `CmdPlayerMove` on `EventQueueManager`, exactly as
  `InputManager` does for the Player. No AI-only movement code and no
  `Update` that moves a transform directly. `Steering` is the shared seam: plain
  C#, it turns the body toward a world point and advances with whatever `IMovable`
  gait it is handed.
- **Enemy behaviour is a State machine, and the gait comes from the state.**
  `Follower` owns `IAIState` instances and one transition rule: `ConeVision` sees
  the prey, so chase; `_memory` seconds after losing sight, go back to patrolling.
  `PatrolState` walks a `PatrolRoute`, `ChaseState` runs at the prey. A new
  behaviour is a new `IAIState`, not another branch. Its speeds live in
  `ScriptableObjectsData/Actors/FollowerStat.asset` so tuning it does not touch the
  Player's `ActorStat`.
- **Animation follows measured displacement, never the AI or the input.**
  `LocomotionAnimatorDriver` (a rename of `PlayerAnimatorDriver` — it is not
  player-specific) feeds the blend tree's `Speed` from how far the transform
  actually moved. So walk/run animation falls out of which gait the state picked,
  with nothing to keep in sync. `LocomotionSetup` is the shared editor path that
  imports Mixamo FBXs as Humanoid and builds those blend trees; each actor gets
  its own controller, and clips are shared across them by reference.
- **Patrol routes are authored waypoints, not a NavMesh.** `PatrolRoute` holds
  `Transform`s and the follower walks straight at the current one. There is no
  pathfinding: where a wall sits between two waypoints, the fix is another
  waypoint. `FollowerSetupTool` seeds the route from the ground-floor `CameraZone`
  volumes at tool time only — nothing at runtime depends on camera zones.
- **Brightness has three sources, not one.** The map's light comes from the 96
  lamps, from skybox *ambient* (`AmbientMode.Skybox`, a flat fill that hits every
  surface equally), and from skybox *reflections*. Dimming only the lamps leaves
  the map grey instead of dark, so `LightingMoodTool` scales all three by one
  factor. Emissive lamp materials are a fourth source it deliberately does not
  touch — they are shared `.mat` assets, and materials are mode-specific.
- **Light values stay authored where they are; mood is applied on top.** The 96
  lights keep their authored intensities in `Asylum.prefab` and the tool writes
  scene *instance* overrides derived from those values on every run — so it is
  idempotent, "100%" is the undo, and the asset is never degraded. Do not bake a
  mood into the prefab. Ambient and reflection baselines are constants in the tool
  because `RenderSettings` has no prefab to derive them from, which means the
  presets overwrite hand-tuning of those two. `Asylum.unity` has no lighting data
  asset, so the Mixed lights behave as realtime and need no re-bake.
  **Still open:** ambience is supposed to be per-world, and this dims both at once.
- **`Actor` is the entity and the single stats owner.** `Actor` is the abstract root
  every actor entity derives from (`Player`, `Follower`); it holds the one
  `[SerializeField] ActorStats _stats` for that actor and exposes the shared parts
  (`Stats`, its `IDamageable Life`). Each subclass adds its own (`Player` → `Aim`,
  `Equipment`; `Follower` casts `Stats` to `EnemyStats` for attack tuning). Movement
  and life *components* (`Movement`, `Turn`, `BasicLife`) are parts an actor owns, not
  actors — they never inherit `Actor` and never carry their own stats; they read
  `GetComponentInParent<Actor>().Stats`. So a movement/life component only works under
  an `Actor`. Stats stay data-driven in the `ActorStats` assets; the entity just owns
  the single reference.
- **Triggers identify the player by the `Player` type, never a tag.** A volume that
  should react only to the player (`CameraZone`, `ItemPickup`) filters with
  `other.GetComponentInParent<Player>()`, not a string tag or layer. This keeps
  bullets and enemies — which also carry colliders — from tripping camera swaps or
  pickups.
- **Ammo is an item; the reload seam spans gun and inventory.** Spare rounds are a
  stackable `AmmoItem` in the world's `PlayerInventory` — the slot `Count` *is* the
  reserve. A `WeaponItem` names the `AmmoItem` it consumes (direct reference, no type
  tag); `Gun` stays ignorant of items. Reload is mediated by `Equipment`, behind the
  `IEquipment` abstraction (in `Inventory`, with its implementer) that `Player` and
  the commands depend on: `Equipment.ReloadWeapon()` reads the reserve, calls
  `IGun.Reload(int available)` — which loads `min(magazine space, available)` and
  *returns the rounds consumed* — then `Consume`s exactly that many from the reserve,
  so a short reserve yields a partial reload. `CmdReload` targets `IEquipment`, not
  the gun; `IGun.Reload(int)` is the round-loading primitive, `ReloadWeapon()` the
  whole-weapon action. Magazines start full
  (`Gun` seeds `_bulletCount = Capacity` in `Awake`); firing an empty magazine does
  nothing (manual reload only). Pickup bundle size lives on the `ItemPickup`
  (`_amount`), threaded through `Collect`/`TryAdd`.
- **Footsteps are timed by the animation; the sound belongs to the actor.** Each
  locomotion clip carries `OnFootstep` Animation Events at its foot-plant frames,
  authored in the FBX import settings. `FootstepEmitter` receives them, so it must
  sit on the `Animator`'s GameObject (`Player/Visual`), and it plays
  `ActorStats.FootstepSound` — the clip never names a sound, so actors sharing a clip
  keep their own footsteps. A blend tree fires events from every weighted clip, so
  the emitter ignores clips below half weight. `LocomotionSetup.ImportClipAsHumanoid`
  reuses the importer's authored clip settings when they exist, so re-running a setup
  tool keeps the events.
- **A heavy scene is loaded behind a loading scene; the caller names the
  destination.** The loading scene exists to replace the freeze of a slow load (the
  Asylum), so it is a per-destination choice, not a rule for every scene change: a
  typed method on `ScenesAdministrator` either loads its scene directly or calls the
  private `LoadWithScreen`. `LoadWithScreen` writes the destination into the
  `SceneLoadRequest` ScriptableObject and loads the light `Async` scene;
  `LoadScreenManager` there consumes the request, loads the destination with
  `LoadSceneAsync`, and activates it once it is ready and a minimum display time has
  passed. The request is runtime-only (`[NonSerialized]`, cleared when consumed), so
  play sessions never dirty the asset; an empty request falls back to
  `LoadScreenManager`'s serialized scene, which is what makes the loading scene
  playable on its own. Scene names stay code-side consts, never Inspector strings.
  The wait runs on unscaled time so a paused caller cannot stall it. The loading
  screen is static: `LoadScreenManager` orchestrates only, and a progress display
  would be a separate view component, not more code in the manager. Music stays
  per-scene (`MusicManager` is not persistent), so a scene change is a hard cut.
- **The HUD is views over events.** A HUD view holds no gameplay state and never
  polls: whoever owns a value exposes a change event on its own abstraction
  (`IDamageable`, `IEquipment`, `IGun`), and the view subscribes to that object and
  redraws from it. The owner never knows who listens.
- **Interaction is a key press on a place; the world swap is one such place.**
  `IInteractable` is the contract for places in the map, not for items — pickups stay
  walk-in. Reach and effect are separate components, and the player's `IInteractor`
  holds a single target, so one press acts on exactly one place. A place that is
  unavailable withdraws from the interactor instead of refusing the call. The swap
  place is world-agnostic: which world it sits in is a scene decision.