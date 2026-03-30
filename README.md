<div align="center">

# Space Ball

<img src="https://img.shields.io/badge/Unity-2019.2.0f1-000000?style=for-the-badge&logo=unity&logoColor=white" />
<img src="https://img.shields.io/badge/C%23-18%20Scripts-239120?style=for-the-badge&logo=csharp&logoColor=white" />
<img src="https://img.shields.io/badge/Platform-Desktop%20%7C%20Mobile-lightgrey?style=for-the-badge" />
<img src="https://img.shields.io/badge/Genre-Arcade-f59e0b?style=for-the-badge" />
<img src="https://img.shields.io/badge/Type-3D%20Game-6366f1?style=for-the-badge" />

<br/>

*Arcade ball game in space — roll fast, dodge enemies, collect coins, beat the clock. Full menu-to-win flow with GPU visual effects.*

</div>

---

## Overview

A fast-paced **3D arcade game** where you roll a ball through a space-themed arena, collecting coins while evading enemies and racing against a timer. Features a complete game loop across four scenes — main menu, gameplay, game over, and victory — plus GPU-accelerated visual effects via SoftEffects.

---

## Scenes

| Scene | Description |
|---|---|
| `Menu.unity` | Main menu |
| `SampleScene.unity` | Core gameplay |
| `GameOver.unity` | Game over screen |
| `YouWin.unity` | Victory screen |

---

## Scripts

| Script | Role |
|---|---|
| `PlayerMovement.cs` | Ball movement and player input |
| `SphereMovement.cs` | Physics and rolling behaviour |
| `EnemyFollow.cs` | Enemy AI that chases the player |
| `CoinRotation.cs` | Spinning coin collectibles |
| `Instantiated.cs` | Dynamic object spawning |
| `Timer.cs` | Countdown timer |
| `CameraMovement.cs` | Camera follow |
| `MenuManager.cs` | Menu and scene transitions |
| `PauseMenu.cs` | In-game pause |

---

## How to Open

1. Install **Unity 2019.2.0f1** (via Unity Hub)
2. Clone this repo and open the `Space Ball/Space Ball` folder as a Unity project
3. Open `Assets/Scenes/Menu.unity` to start from the menu
4. Hit Play or build to your target platform

---

<div align="center">

Built by [Akhila Susarla](https://github.com/Akhila-Susarla) · Undergrad Game Development

</div>
