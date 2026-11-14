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
camera angles) and a **first-person** world. They **share the same geometry and
deliberately global data, but nothing else**. Each world has its own:

- enemies
- items
- props (their textures/materials may differ per mode)
- gameplay rules
- inventory
- player position
- ambience (lighting, sounds)

Swapping perspective is **event-driven**: `ModeManager.Toggle()` broadcasts
`ActionsManager.OnModeChanged`, and systems (`CameraSwitcher`, `WorldSwitcher`,
mode-gated `ModeBehaviour` components) react. Nothing is hard-wired to the swap.

Every new component is placed in a world. Decide which kind it is before writing it:

- **World-owned** (the default) — enemies, items, props, rules, ambience. It lives
  under that world's root and turns off with it; it needs no swap code. Its
  materials and data are that world's own.
- **Shared** — a component on an object both worlds use (the Player). It must be
  correct in both modes: gate it with `ModeBehaviour`, or subscribe to
  `ActionsManager.OnModeChanged` and sync to `ModeManager.CurrentMode` on enable.
  Never poll the mode.
- **Cross-cutting infrastructure** — event queue, audio, UI. Mode-agnostic; any
  world-specific state it holds is kept per world.

**State is per world unless it is deliberately global.** Data that genuinely spans
both worlds is allowed: it is held once, outside the world roots, and is clearly
global by its owner and name — never a per-world value that happens to be shared.
Before adding state, decide which of the two it is.

**Target: per-world persistent state** — each world remembers the player position
and its own state across swaps. Per-world state must be able to persist per world;
global state is unaffected by the swap.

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
  a distinct name.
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
- **Flyweight** — shared stats assets (`ActorStats`, `WeaponStats`) referenced by
  every instance that uses them.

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

## Architectural rules

Rules new code must respect. Each one constrains a *kind* of code, not one feature;
how a given feature works is documented by its code and commit history, not here.
Class names below are examples of the rule, not an inventory.

- **One source of truth.** Data has one owner. Don't add a parallel list or a
  back-reference that must be kept in sync (an `Equippable` owns its held prefab;
  `Equipment` derives what is held from the bag; `Gun` doesn't point back at its
  item).
- **One authority per swap.** A world-owned object lives under its world root and
  turns off with it. `ModeBehaviour` is only for components on objects shared by
  both worlds. Never both for the same object.
- **Shared mechanics don't check the mode.** A mechanic both worlds use (inventory,
  items, equipment) behaves the same in each. What a world allows comes from the
  items it holds, not from code that refuses by mode. Rules that belong to one world
  stay world-owned.
- **AI and input drive the same seams.** AI enqueues the same commands on
  `EventQueueManager` and uses the same `IMovable` strategies as player input. No
  AI-only movement, no `Update` that moves a transform directly.
- **New behaviour is a new type.** Enemy behaviour is a State machine (`IAIState`);
  movement and firing are Strategies. Add a state or strategy, not a branch.
- **Presentation follows what actually happened.** Animation, footsteps and other
  feedback derive from observed results (measured displacement, animation events),
  never from a copy of AI/input intent kept in sync. Timing may come from the
  animation; content (which sound) comes from the actor's data.
- **The HUD is views over events.** A view holds no gameplay state and never polls:
  whoever owns a value exposes a change event on its own abstraction (`IDamageable`,
  `IEquipment`, `IGun`), and the view subscribes to that object and redraws from it.
  The owner never knows who listens.
- **`Actor` owns its stats.** `Actor` is the entity root and the single owner of its
  `ActorStats`. Parts (`Movement`, `Turn`, `BasicLife`) are components, not actors:
  they read stats from `GetComponentInParent<Actor>()` and never hold their own.
- **Identify by type, never by string.** Triggers filter with
  `GetComponentInParent<Player>()` (or the relevant type), not tags or layers.
  Scene names are code-side consts, not Inspector strings.
- **Gameplay objects stay ignorant of items.** Ammo, keys and consumables are
  `Item`s; a stack's count is the quantity. Item-dependent actions are mediated by
  the owner behind an interface (reload goes through `IEquipment`, which feeds
  rounds to the held object).
- **Interaction is a key press on a place or a pickup.** `IInteractable` is the
  contract for places in the map and for pickups; nothing is collected by walking
  into it. Reach and effect are separate components, and one press resolves to
  exactly one interactable through the actor's `IInteractor`. An interactable that
  becomes unavailable withdraws from the interactor instead of refusing the call. A
  place is world-agnostic — which world it sits in is a scene decision.
- **Authored data is never degraded by tools or play.** Editor tools apply derived
  values as idempotent scene overrides; they don't bake results into prefabs or
  shared `.mat` assets. Runtime state on a ScriptableObject is `[NonSerialized]`.
- **No pathfinding.** Patrols walk authored waypoints; a blocked path gets another
  waypoint, not a NavMesh.
- **Scene changes go through `ScenesAdministrator`.** A slow-loading destination
  goes through the loading scene; that's a per-destination choice made there.
- **Pause is one cross-cutting authority.** Freezing gameplay is a single owner
  (`GameManager`) that sets `Time.timeScale` and broadcasts a pause event; gameplay
  input stands down on that event instead of each action guarding itself. Menu/UI
  input is separate and runs while paused.

## Maintaining this file

Do not edit this file as part of ordinary feature or bug work. The one exception:
if your change makes an existing rule here false, update or remove that rule in
the same change and say so in your summary. Do not add new rules on your own.

If your work suggests a new rule, propose the wording in your final summary and
let the user decide. A rule belongs here only if it:

- changes code someone would otherwise write differently,
- would still hold if the feature it came from were rewritten, and
- names no private fields, asset paths, counts or tuning values.
