# Frantic – Survivor-Style Top-Down Shooter (Unity Prototype)

> ⚠️ **This is a prototype / playable demo, not a finished game.**
> It was built in about one month during my summer internship at Frantic Games (July–August 2025) to practice gameplay programming and clean game architecture in Unity. The core gameplay loop is fully playable, but there is no win condition, no progression between runs, and the art and audio are placeholder assets. See [Prototype Status](#prototype-status) for details.

A mobile-oriented, 3D top-down "survivor-like" shooter. You move with a virtual joystick, your character automatically aims at and shoots the nearest enemy, and you try to survive endless, ever-growing waves while collecting XP gems and choosing upgrades on every level-up.

---

## Table of Contents

- [Gameplay](#gameplay)
- [How to Play](#how-to-play)
- [How to Run the Project](#how-to-run-the-project)
- [Prototype Status](#prototype-status)
- [Technical Overview](#technical-overview)
- [Project Structure](#project-structure)
- [Third-Party Assets](#third-party-assets)
- [Roadmap](#roadmap)

---

## Gameplay

**Core loop:** Move → auto-shoot enemies → collect the gems they drop → level up → pick an upgrade → survive the next, bigger wave.

- **Auto-targeting combat.** The player never aims manually. Every 0.08 seconds the targeting system scans for the closest enemy that is both within range and visible on screen, and the character fires projectiles at it automatically. The upper body turns toward the target using Animator IK.
- **Endless waves.** Enemies spawn in a ring 40–60 units around the player and walk straight toward them. Each spawner handles one enemy type. A wave ends when all of its enemies are dead; after a 5-second break the next wave starts with **more enemies** (+2 × wave number) and a **10% faster spawn rate**.
- **Four enemy types**, each defined by a ScriptableObject (`EnemyData`) with its own health, speed, spawn interval, spawn radius, and the color, size, and XP value of the gem it drops.
- **XP and leveling.** Killing an enemy drops a gem; walking over it gives XP. The first level needs 100 XP, and the requirement grows steeply after each level (×2.5 up to level 5, ×2.2 after that).
- **Level-up upgrades.** On level-up the game pauses, one heart is restored, and three random upgrade cards appear:
  | Upgrade | Effect |
  |---|---|
  | Fire Rate | −0.07 s between shots (minimum 0.1 s) |
  | Projectile Damage | +10 damage per shot |
  | Projectile Speed | +10 projectile speed |
  | Player Speed | +3 movement speed |
- **Health.** The player has 3 hearts. Touching an enemy costs one heart (and destroys that enemy). Losing all hearts ends the run.
- **Game feel.** Enemies flash white and "pop" in scale when hit, floating damage numbers appear above them, the screen flashes red when the player is hurt, and level-ups and wave clears show animated notices. All UI animation is done with DOTween.

## How to Play

| Action | Control |
|---|---|
| Move | Drag the on-screen joystick (touch on mobile, mouse click-and-drag in the Editor) |
| Shoot | Automatic, aims at the nearest visible enemy |
| Collect XP | Walk over the gems dropped by enemies |
| Choose an upgrade | Tap / click one of the three cards shown on level-up |
| Pause | Pause button in the HUD |
| Debug pause / resume | `P` / `R` keys (Editor and desktop only) |

**HUD:** hearts, kill count, current level, XP bar with gained-XP popups, and a run timer.

**Pause menu:** continue, return to the main menu, music and sound-effect volume sliders, and next/previous music track buttons.

**Game over screen:** shows total kills and waves cleared, with a button to return to the main menu.

## How to Run the Project

### Requirements

- **Unity 2022.3.25f1 (LTS)**. Other 2022.3.x versions should also work, but this is the version the project was built with.
- Unity Hub
- Git

### Steps

1. Clone the repository:
   ```bash
   git clone https://github.com/mooringaa/FranticInternshipProject.git
   ```
2. Open **Unity Hub → Add → Add project from disk** and select the cloned folder.
3. Open the project with Unity 2022.3.25f1. The first import can take a few minutes because the `Library` folder is regenerated.
4. In the Project window, open **`Assets/Scenes/GameScene.unity`**. This is the only scene used by the game. `MainMenuScene` and `GameOverScene` are leftovers from an earlier version: the main menu and game over screens now live as UI panels inside `GameScene`.
5. Press **Play** in the Editor, then click **Play** on the main menu.
6. Click and drag with the mouse in the Game view to move with the joystick.

> Tip: Set the Game view to a portrait phone resolution (e.g. 1080×1920) to see the UI the way it was designed for mobile.

### Building for Mobile (optional)

The game was designed for touch input. To try it on a phone, go to **File → Build Settings**, switch the platform to Android or iOS, make sure only `GameScene` is enabled in *Scenes In Build*, and build. Builds are not included in the repository.

## Prototype Status

This project is intentionally a **demo-scope prototype**. It was made to build and practice a clean, extendable gameplay architecture rather than to ship a complete game. Here is what works and what doesn't yet.

### ✅ Working

- Full run loop: Main Menu → Gameplay → Game Over → back to Main Menu (and restart from the pause menu)
- Joystick movement, auto-targeting and shooting
- Four enemy types with endless, scaling waves
- Gem drops, XP, leveling, and the random upgrade selection screen
- Health system with heart UI, damage feedback, and healing on level-up
- Central pause system that freezes the player, enemies, spawners, projectiles, input, and the timer
- Music and SFX managers with in-game volume and track controls

### 🚧 Not yet implemented / known limitations

- **No win condition.** A `SuccessUI` screen exists in the code, but nothing triggers it yet, so a run only ends when the player dies. (The plan was a final boss at minute 15; see [Roadmap](#roadmap).)
- The game over screen shows waves cleared as `x/10`. The "10" is a placeholder because there is no fixed wave limit yet.
- The **God Mode** toggle in the pause menu is in the UI but is not connected to any logic.
- `WaveConfig` (a ScriptableObject for hand-designed waves) is defined but not used. Wave growth is currently handled procedurally inside `EnemySpawner`.
- Level-up healing can raise the internal heart count above 3, while the heart UI always shows a maximum of 3.
- When the player dies, the character is simply hidden. A ragdoll or death animation was planned.
- No saving, no currency, and no progression between runs.
- XP balancing is rough, and leveling may feel too fast or too slow at times.
- Art, animation, and audio are placeholder Asset Store assets, chosen for prototyping speed rather than a consistent art style.
- Mainly tested in the Unity Editor. Mobile builds have not been fully tested.

## Technical Overview

All gameplay code in `Assets/Scripts` was written by me. The focus was on a clear structure that would be easy to extend later.

### Architecture

```
GameManager (singleton, game state machine)
 ├── InputManager          (joystick input)
 └── LevelManager          (creates / destroys the Level prefab for each run)
      └── Level
           ├── PlayerManager  → ProjectileShooter → TargetingSystem
           │                  → PlayerLevel (XP, upgrades)
           ├── EnemyManager   → EnemySpawner (×4, one per enemy type) → Enemy
           └── GemFactory     → Gem

UIManager  (listens to GameState changes and switches UI pages)
 └── UIPage (abstract) → MenuUI, GameplayUI, PauseMenuUI, LevelUpUI, FailUI, SuccessUI

PauseManager (static) ← every IPausable object registers itself
SoundManager / MusicManager (static access, enum-based)
```

### Key design decisions

- **Game state machine.** `GameManager` holds a `GameState` (`Menu`, `Gameplay`, `PauseMenu`, `Success`, `Fail`) and raises a `GameStateChanged` event. The UI reacts to that event instead of being called directly by gameplay code.
- **Event-driven communication (observer pattern).** Systems talk through C# events such as `PlayerTookDamage`, `PlayerDied`, `EnemyDied`, `GemSpawned`, `WaveCleared`, and `CurrentPlayerXpChanged`. Each system subscribes on start and unsubscribes on finish to avoid leaks between runs.
- **Clear lifecycle methods.** Managers follow the same pattern: `Initialize → StartGameplay → FinishGameplay → EndGameplayCompletely`, plus `PauseGameplay` and `ResumeGameplay`. This makes the order of setup and teardown predictable.
- **Interface-based pause system.** Anything that needs to stop during a pause implements `IPausable` and registers with the static `PauseManager`. One `Pause()` call freezes movement, AI, projectile velocity, spawn coroutines, animators, and the timer, and `Resume()` restores their previous state (e.g. projectile velocity and animator speed).
- **Data-driven enemies.** Enemy stats, spawn settings, and gem rewards live in `EnemyData` ScriptableObjects, so new enemy types can be added in the Editor without changing code.
- **Level as a prefab.** Each run creates a fresh `Level` instance and destroys it at the end, which keeps run resets simple and clean.
- **Performance-minded targeting.** Target scanning runs on a timer (every 0.08 s) instead of every frame, uses squared distances, and filters enemies by camera viewport so the player never shoots at something off screen.
- **Reusable UI base class.** All screens inherit from an abstract `UIPage` that handles showing and hiding through a `CanvasGroup`.

### Tech stack

- Unity 2022.3 LTS, C#
- Rigidbody-based physics movement, Animator with IK for upper-body aiming
- TextMesh Pro, Unity UI (uGUI)
- DOTween for UI and feedback animations
- Git and GitHub for version control (~240 commits during development)

## Project Structure

```
Assets/
├── Scripts/                 # All of my gameplay code
│   ├── Audio/               # SoundManager
│   ├── Collectibles/        # Gem
│   ├── Enemy/               # Enemy, EnemyData, EnemyManager, EnemySpawner, WaveConfig
│   ├── Input/               # InputManager
│   ├── Player/              # CameraFollow, PlayerLevel, PlayerHealthUI
│   ├── Projectile/          # Projectile, ProjectileShooter
│   ├── UI/                  # UIManager and all UI pages
│   ├── GameManager.cs, LevelManager.cs, Level.cs, PlayerManager.cs
│   ├── TargetingSystem.cs, PauseManager.cs, IPausable.cs
│   └── MusicManager.cs, LevelUpUI.cs, GemFactory.cs, UpgradeType.cs
├── ScriptableObjects/       # EnemyData assets for the four enemy types
├── Scenes/                  # GameScene (main), plus two legacy scenes
├── Prefabs/, Materials/, Animations/, Textures/, Fonts/, Models/
├── Audio/                   # Sound effects and music
└── AssetStore/, Plugins/, DOTween/, TextMesh Pro/   # Third-party packages
```

## Third-Party Assets

The gameplay code is my own, but the project uses the following third-party packages and assets, mainly from the Unity Asset Store. All rights belong to their respective authors.

- **Code / tools:** DOTween (Demigiant), Joystick Pack, iTween (Pixelplacement), TextMesh Pro
- **Characters and animation:** Jones Player Asset, Robot Soldier, Biomechanical Mutant, enemy asset packs, AnimPack
- **Environment and VFX:** Yughues Free Ground Materials, BTM Assets, particle FX packs, Procedural Fire
- **UI:** Health Heart System sprites, progress bar sprites
- **Audio:** various free SFX packs (Casual FX Shot, UI Soundpack, SoundBits Free SFX, PostApocalypse Guns Demo, NPC/Player sounds)
- **Music:** the tracks in `Assets/Audio/Musics` are commercial songs and remixes used only as temporary placeholders for testing. They are not mine and are not licensed for distribution.

## Roadmap

These were the next planned steps when the prototype was paused:

- Turn level-up upgrades into ScriptableObject-based cards
- Coins earned from kills
- A mini boss every 5 minutes (bonus XP and coins)
- A final boss at minute 15. Defeating it wins the run and shows the Success screen
- A marketplace screen to spend coins between runs
- A ragdoll on player death
- New, consistent art for the player, enemies, and environment, plus a redesign of the upgrade cards
- Better XP balancing and a connected God Mode toggle for testing

## Acknowledgments

Developed during my internship at **Frantic Games**. Thanks to the team for their code reviews and feedback, which also included some refactoring of the event structure.

---

**Developer:** Onur Kaya – [GitHub @mooringaa](https://github.com/mooringaa)
