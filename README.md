# BASTION PROTOCOL

![Bastion Protocol](Screenshots/cover.png)

**DEFEND. SURVIVE. PREVAIL.**

![Unity](https://img.shields.io/badge/Unity-6-black?logo=unity)
![C#](https://img.shields.io/badge/Language-C%23-512BD4)
![Platform](https://img.shields.io/badge/Platform-Windows-blue)
![Version](https://img.shields.io/badge/Version-1.0.0-green)

## Overview

Bastion Protocol is a single-player, 3D first-person, wave-based defense game developed with Unity 6 and C#. Defend your base against increasingly challenging waves of hostile robots, manage ammunition, collect supplies, and operate a powerful laser turret.

The project focuses on modular gameplay systems, component-based architecture, event-driven communication, and responsive FPS combat.

**[Download and play for free on Itch.io](https://bunyaminteke.itch.io/bastion-protocol)** · [GitHub Releases](../../releases)

## Screenshots

| Gameplay | Laser Turret |
|---|---|
| ![Gameplay](Screenshots/gameplay-2.png) | ![Laser Turret](Screenshots/laser.png) |

| Combat | Battlefield |
|---|---|
| ![Combat](Screenshots/gameplay-3.png) | ![Battlefield](Screenshots/gameplay-4.png) |

| Main Menu | How to Play |
|---|---|
| ![Main Menu](Screenshots/menu.png) | ![How to Play](Screenshots/howtoplay.png) |

## Gameplay Features

### Player and Weapons

## Gameplay Features

### Player and Weapons

- First-person movement, mouse look, jumping, sprinting, and stamina management.
- Rifle and SMG with distinct damage, fire rates, ammunition capacities, and recoil.
- Hitscan combat, magazine and reserve ammunition, coroutine-based reloading, and weapon switching.
- Height-based damage multipliers that reward precise aiming.
- Castle entrance interaction that allows players to return to the base after falling.

### Grenades and Laser Turret

- Physics-based grenade throwing, timed explosions, and area-of-effect damage.
- Controllable laser turret with independent yaw and pitch rotation, camera switching, penetrating damage, and energy management.
- State-based turret behavior and automatic energy regeneration.

### Enemies and Wave Progression

- NavMesh-based robotic enemies with movement, attack, and death animations.
- Randomized spawn locations and progressively larger enemy waves.
- Automatic wave countdowns and progression.
- Ammunition and grenade pickups between waves, with duplicate pickup prevention.
- Castle health, victory and defeat conditions, restart, and main menu navigation.

### Combat Feedback and UI

- Hit markers with lethal-hit confirmation, floating damage numbers, and smooth camera recoil.
- Muzzle flashes, bullet tracers, explosion particles, and combat audio.
- HUD displaying castle health, stamina, ammunition, grenades, wave progress, and turret energy.
- Main menu, gameplay instructions, and result screens.

## Technical Architecture

Gameplay responsibilities are separated into Unity components. Shared interfaces and C# events connect systems where appropriate.

| Component | Responsibility |
| --- | --- |
| `Health` | Damage, health tracking, and death events |
| `WeaponData` | ScriptableObject-based weapon configuration |
| `Weapon` | Shooting, ammunition, and reloading |
| `WeaponController` | Weapon switching and ammunition distribution |
| `PlayerMovements` | Movement, gravity, jumping, and stamina |
| `PlayerLook` / `CameraRecoil` | Camera input and weapon recoil |
| `EnemyMovement` | Navigation, attacks, and death behavior |
| `EnemySpawner` | Enemy spawning and wave progression |
| `GrenadeController` / `Grenade` | Grenade inventory, throwing, and explosions |
| `LaserTurret` | Turret states, energy, and laser combat |
| `IInteractable` / `PlayerInteraction` | Shared interaction contract and raycast detection |
| `SupplySpawner` | Between-wave supply spawning |
| `GameManager` | Game states and scene navigation |
| `HitMarkerUI` / `DamageTextSpawner` | Combat feedback |

### Event-Driven Communication

C# events connect gameplay logic to dependent systems without requiring gameplay components to directly manage UI elements.

- Health changes update health displays.
- Enemy deaths update remaining enemy counts.
- Wave completion triggers supply spawning.
- Damage events trigger hit markers and floating damage numbers.
- Game state changes control player input and result screens.

### Data-Driven Weapon Configuration

Weapon characteristics are stored in ScriptableObjects, allowing damage, range, fire rate, ammunition, reload duration, and recoil to be adjusted independently of weapon behavior.

### Interface-Based Interaction

The `IInteractable` interface provides a common interaction contract for the laser turret and castle entrance. The player uses a shared raycast-based interaction system instead of separate input logic for each object.

### Physics and Combat

- `Physics.Raycast` for hitscan weapons and interaction detection.
- `Physics.RaycastAll` for penetrating laser attacks.
- `Physics.OverlapSphere` for grenade area damage.
- `HashSet<Health>` to prevent duplicate damage to targets with multiple colliders.
- `Mathf.InverseLerp` and `Mathf.Lerp` for height-based weapon damage.

## Technologies & Tools

| Technology | Usage |
| --- | --- |
| Unity 6 | Game engine |
| C# | Gameplay programming |
| Universal Render Pipeline (URP) | Rendering and post-processing |
| Unity AI Navigation | Enemy pathfinding |
| TextMeshPro | HUD and floating damage numbers |
| Unity Animator | Enemy animations |
| Unity Physics | Movement, collision detection, and combat |
| Particle System / LineRenderer | Combat visual effects |
| Git / GitHub | Version control and releases |
| Itch.io | Game distribution |

## Controls

| Input | Action |
| --- | --- |
| WASD | Move |
| Mouse | Aim |
| Left Mouse Button | Fire |
| Left Shift | Sprint |
| Space | Jump |
| R | Reload |
| 1 / 2 | Switch weapon |
| G | Throw grenade |
| E | Interact / operate turret |

## Installation

### Windows Build

1. Download the Windows x64 ZIP from Itch.io or GitHub Releases.
2. Extract all files into a folder.
3. Launch `BastionProtocol.exe`.
4. Select Play from the main menu.

### Run from Source

1. Clone or download this repository.
2. Open the project using Unity Hub with Unity `6000.6.10f1`.
3. Allow Unity to import assets and package dependencies.
4. Open the MainMenu scene.
5. Enter Play Mode.

## Development Goals

This project was developed to practice building a complete game, from gameplay prototyping to release. Key areas include separation of concerns, reusable components, event-driven communication, state-based gameplay, AI navigation, resource balancing, combat feedback, and build testing.

## Project Status

- **Version:** 1.0.0
- **Status:** Released
- **Platform:** Windows x64
- **Genre:** Single-player FPS / Wave-Based Defense

## Credits

Third-party models, animations, and audio assets retain their respective licenses. Refer to the asset attribution documentation included with the project where applicable.

Generative AI assistance was used for programming guidance, implementation support, and documentation.

## Developer

**Bünyamin Teke** — Software Engineering Graduate | Game Programming

[Itch.io Profile](https://bunyaminteke.itch.io/)

---

*Bastion Protocol — Defend. Survive. Prevail.*
