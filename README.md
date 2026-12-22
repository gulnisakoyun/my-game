<p align="center">
  <img src="docs/banner.png" alt="SkyBound" width="100%">
</p>

<p align="center">
  <b>An endless vertical platformer for Android, built with Unity 6.</b><br>
  Jump from platform to platform, collect coins, chain combos and climb from sunset into the night sky.
</p>

<p align="center">
  <img src="https://img.shields.io/badge/Unity-6000.5-000000?logo=unity&logoColor=white" alt="Unity 6">
  <img src="https://img.shields.io/badge/C%23-scripts-239120?logo=csharp&logoColor=white" alt="C#">
  <img src="https://img.shields.io/badge/platform-Android-3DDC84?logo=android&logoColor=white" alt="Android">
  <img src="https://img.shields.io/badge/status-in%20development-F6B47A" alt="Status: in development">
</p>

---

## About

SkyBound is a two-person team project: a Doodle Jump–style endless climber designed for one-handed play in portrait mode. The character jumps automatically, and the player only steers left and right. The world gets harder the higher you climb, and the sky slowly turns from sunset to night.

The project was planned and built in weekly sprints with clearly divided ownership, managed through a shared GitHub repository.

## Features

**Gameplay**
- Automatic jumping with left/right touch controls (on-screen arrows) and keyboard support in the editor
- Four platform types: normal, moving, breaking and mystery (random reward)
- Endless procedural platform generation with a difficulty curve: moving and breaking platforms become more common with height
- Coins with a **combo system**: collecting coins in quick succession multiplies the reward
- Power-ups: **Magnet** (pulls nearby coins) and **Rocket** (fast vertical boost)
- **Coin Rain** world event at score milestones

**Presentation**
- Layered parallax background with a gradual day-to-night transition
- Squash-and-stretch character feedback, particle effects and floating reward text
- Main menu with an animated intro, HUD, pause menu and settings
- Game over screen with an animated score count-up, best score and a "NEW BEST!" badge
- Settings (music, sound, vibration) and high score saved between sessions

## My contributions

I worked on the **player systems** and on the **UI/UX and presentation** of the game:

| Area | What I built |
|---|---|
| Player & camera | Player movement, touch input (`TouchButton`), auto-jump with fall-speed cap, upward-only camera follow |
| Game flow | `GameManager` (fall detection, game over, restart), pause system and return-to-menu flow |
| Systems | Combo system, coin counter, settings system that persists across scenes |
| Feedback | Squash-and-stretch player feedback, floating text, pop-in spawn effect, mystery platform and power-up pickup feedback |
| UI/UX | Visual style direction and logo, main menu and intro animation, HUD, pause and settings screens, game over screen with count-up animation |

**Teammate:** Aliye Arslan built the platform systems, main menu scene switching, procedural spawner and difficulty curve, score system, Coin Rain, the Magnet and Rocket power-ups, the parallax sky background and gameplay effects.

## Technical highlights

- **Settings that survive scene changes.** `SettingsManager` uses `DontDestroyOnLoad` and saves to `PlayerPrefs`. Because UI toggles are destroyed on every scene load, each settings panel re-binds its toggles to the manager when it opens (`PauseSettingsBinder`).
- **UI animation while the game is paused.** The game over and pause screens run while `Time.timeScale = 0`, so their animations use `Time.unscaledDeltaTime` in coroutines with ease-out curves.
- **Difficulty curve.** Platform type chances are interpolated with `Mathf.Lerp` between a start and a maximum height, so difficulty rises smoothly instead of in steps.
- **Upward-only camera.** The camera tracks the highest point reached, which also defines a fair, fixed "fall line" for game over detection.
- **Decoupled pickups on moving platforms.** Items follow their platform by offset instead of being parented, which avoids inheriting non-uniform scale.
- **Code-generated effects.** Particle bursts and rings are created at runtime without extra sprite assets.

## Project structure

```
Assets/
├── Scenes/          MainMenu, SampleScene (gameplay)
├── Scripts/
│   ├── Player/      PlayerController, PlayerJump, PlayerFeedback, CameraFollow, TouchButton
│   ├── Platform/    Platform, MovingPlatform, BreakingPlatform, MysteryPlatform, PlatformSpawner
│   ├── Managers/    GameManager, ScoreManager, CoinManager, ComboManager, PauseManager,
│   │                SettingsManager, MainMenuManager, CoinRainManager
│   ├── UI/          GameOverUI, MenuIntro, FloatingText, PauseSettingsBinder
│   ├── Background/  SkyBackground (parallax, day-to-night)
│   ├── Effects/     GameFX
│   ├── Coin/ · Magnet/ · Rocket/
├── Sprites/
└── Prefabs/
```

## Getting started

1. Install **Unity 6000.5.2f1** (with Android Build Support) via Unity Hub.
2. Clone the repository and open the folder in Unity Hub.
3. Open `Assets/Scenes/MainMenu.unity` and press Play.
4. To build: *File → Build Profiles → Android*, portrait orientation.

**Tech:** Unity 6 · C# · Universal Render Pipeline (2D) · TextMeshPro · uGUI

## Roadmap

- [ ] Sound effects and background music
- [ ] Testing on Android devices across screen ratios
- [ ] Performance pass
- [ ] Google Play release
