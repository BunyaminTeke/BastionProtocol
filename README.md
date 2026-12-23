# \# BASTION PROTOCOL
![Bastion Protocol](Screenshots/cover.png)
# 

# \*\*DEFEND. SURVIVE. PREVAIL.\*\*

# 

# !\[Unity](https://img.shields.io/badge/Unity-6-black?logo=unity)

# !\[C#](https://img.shields.io/badge/Language-C%23-512BD4)

# !\[Platform](https://img.shields.io/badge/Platform-Windows-blue)

# !\[Version](https://img.shields.io/badge/Version-1.0.0-green)

# !\[Status](https://img.shields.io/badge/Status-Released-success)

# 

# \## Overview

# 

# Bastion Protocol is a 3D first-person, wave-based defense game developed using Unity 6 and C#.

# 

# Players must defend their base against increasingly challenging waves of hostile robots by managing ammunition, collecting supplies, using grenades, and operating a powerful laser turret.

# 

# The project focuses on modular gameplay systems, component-based architecture, event-driven communication, and responsive combat mechanics.

# 

# \## Download \& Play

# 

# The game is available for free on Itch.io.

# 

# \*\*\[Download Bastion Protocol on Itch.io](https://bunyaminteke.itch.io/bastion-protocol)\*\*

# 

# A standalone Windows build is also available in the GitHub Releases section.

# 

## Screenshots

| Gameplay | Laser Turret |
|---|---|
| ![Gameplay](Screenshots/gameplay.png) | ![Laser Turret](Screenshots/laser-turret.png) |

| Combat | Main Menu |
|---|---|
| ![Combat](Screenshots/combat.png) | ![Main Menu](Screenshots/main-menu.png) |


# \## Gameplay Features

# 

# \### Player Controller

# 

# \- First-person movement and mouse-based camera control

# \- CharacterController-based movement

# \- Sprinting and stamina management

# \- Jumping and gravity

# \- Interactive castle entrance for player recovery

# 

# \### Weapon System

# 

# \- Rifle and SMG with distinct weapon characteristics

# \- ScriptableObject-based weapon configuration

# \- Hitscan shooting using Physics.Raycast

# \- Magazine and reserve ammunition management

# \- Coroutine-based reloading

# \- Weapon switching with persistent ammunition states

# \- Height-based damage multipliers

# \- Weapon-specific camera recoil

# \- Muzzle flash, bullet tracers, and weapon audio

# 

# \### Grenade System

# 

# \- Physics-based grenade throwing

# \- Timed explosions

# \- Area-of-effect damage using Physics.OverlapSphere

# \- Duplicate damage prevention using HashSet

# \- Explosion particles and spatial audio

# \- Limited grenade inventory

# 

# \### Laser Turret System

# 

# \- Interactive and controllable stationary laser turret

# \- Independent yaw and pitch rotation

# \- Player and turret camera switching

# \- Energy consumption and regeneration

# \- Penetrating laser damage using Physics.RaycastAll

# \- Duplicate target damage prevention

# \- State-based turret behavior

# \- Dynamic laser visualization using LineRenderer

# 

# \### Enemy AI \& Wave System

# 

# \- NavMesh-based enemy navigation

# \- Randomized enemy spawn locations

# \- Progressive wave difficulty

# \- Automatic wave transitions and countdowns

# \- Enemy movement, attack, and death behavior

# \- Animator-based robotic enemy animations

# \- Event-based enemy tracking

# \- Castle targeting and damage

# 

# \### Supply System

# 

# \- Automatic supply spawning between enemy waves

# \- Ammunition and grenade pickups

# \- Configurable ammunition supply amounts

# \- Grenade inventory capacity management

# \- Duplicate pickup prevention

# 

# \### Combat Feedback

# 

# \- Dynamic hit markers

# \- Red hit markers for lethal damage

# \- Floating damage numbers

# \- Camera recoil

# \- Visual and audio feedback

# 

# \### User Interface

# 

# \- Main menu and gameplay instructions

# \- Castle health bar

# \- Ammunition and grenade counters

# \- Stamina bar

# \- Wave counter and remaining enemy count

# \- Wave countdown

# \- Laser turret energy and status indicators

# \- Interaction prompts

# \- Victory and defeat screens

# \- Restart and main menu navigation

# 

# \## Technical Architecture

# 

# The project uses Unity's component-based approach to separate gameplay responsibilities and maintain modular systems.

# 

# | System | Responsibility |

# |---|---|

# | Health | Damage processing, health tracking, and death events |

# | Weapon | Shooting, ammunition, and reloading |

# | WeaponData | ScriptableObject-based weapon configuration |

# | WeaponController | Weapon switching and ammunition distribution |

# | PlayerMovements | Movement, jumping, sprinting, and stamina |

# | PlayerLook | First-person camera control |

# | CameraRecoil | Weapon recoil and smooth camera recovery |

# | EnemyMovement | Enemy navigation, attacks, and death behavior |

# | EnemySpawner | Enemy spawning and wave progression |

# | GrenadeController | Grenade inventory and throwing |

# | Grenade | Explosion and area-of-effect damage |

# | LaserTurret | Turret states, energy management, and laser attacks |

# | IInteractable | Shared interaction contract |

# | PlayerInteraction | Raycast-based interaction detection |

# | SupplySpawner | Between-wave supply management |

# | GameManager | Game state and scene navigation |

# | HitMarkerUI | Visual hit and kill confirmation |

# | DamageTextSpawner | Floating damage feedback |

# 

# \## Software Engineering Concepts

# 

# The following programming concepts were applied throughout development:

# 

# \- Object-Oriented Programming

# \- Encapsulation

# \- Separation of Concerns

# \- Component-Based Architecture

# \- Interface-Based Programming

# \- Event-Driven Communication

# \- Observer Pattern

# \- State-Based Gameplay Logic

# \- Coroutines

# \- Data-Driven Configuration

# \- Reusable Gameplay Components

# 

# \### Event-Driven Communication

# 

# C# events and delegates are used to communicate between gameplay systems and UI components.

# 

# For example:

# 

# \- Health changes update health bars.

# \- Enemy deaths update remaining enemy counts.

# \- Wave completion triggers supply spawning.

# \- Weapon changes update ammunition displays.

# \- Damage events trigger hit markers and floating damage numbers.

# \- Game state changes control player input and result screens.

# 

# This approach reduces direct dependencies between gameplay logic and visual presentation.

# 

# \### Data-Driven Weapon Configuration

# 

# Weapon properties are stored in ScriptableObjects, allowing weapon characteristics to be configured independently of weapon behavior.

# 

# Configurable properties include damage, fire rate, range, magazine capacity, reserve ammunition, reload duration, and recoil.

# 

# \### Interface-Based Interaction

# 

# The interaction system uses a shared `IInteractable` interface, allowing different objects to implement their own interaction behavior without requiring separate player interaction systems.

# 

# This approach is used by both the laser turret and the castle entrance.

# 

# \## Technologies \& Tools

# 

# | Technology | Usage |

# |---|---|

# | Unity 6 | Game engine |

# | C# | Gameplay programming |

# | Universal Render Pipeline | Rendering and post-processing |

# | Unity AI Navigation | Enemy pathfinding |

# | TextMeshPro | UI and floating damage numbers |

# | Unity Physics | Collision detection and combat |

# | Unity Animator | Enemy animations |

# | Unity Particle System | Combat visual effects |

# | Git | Version control |

# | GitHub | Source code hosting and release distribution |

# | Itch.io | Game distribution |

# 

# \## Controls

# 

# | Input | Action |

# |---|---|

# | WASD | Movement |

# | Mouse | Aim |

# | Left Mouse Button | Fire |

# | Left Shift | Sprint |

# | Space | Jump |

# | R | Reload |

# | 1 / 2 | Switch weapon |

# | G | Throw grenade |

# | E | Interact / Operate turret |

# 

# \## Installation

# 

# \### Windows Build

# 

# 1\. Download the latest Windows x64 release.

# 2\. Extract all files from the ZIP archive.

# 3\. Launch `BastionProtocol.exe`.

# 4\. Select Play from the main menu.

# 

# \### Run from Source

# 

# 1\. Clone or download this repository.

# 2\. Open the project using Unity Hub.

# 3\. Use Unity version `6000.6.10f1`.

# 4\. Allow Unity to import the project assets and dependencies.

# 5\. Open the MainMenu scene.

# 6\. Enter Play Mode.

# 

# \## Development Goals

# 

# Bastion Protocol was developed as a practical game programming project to improve experience in:

# 

# \- Designing interconnected gameplay systems

# \- Building modular and reusable components

# \- Implementing enemy AI and navigation

# \- Managing gameplay states and transitions

# \- Developing responsive FPS combat mechanics

# \- Connecting gameplay systems through C# events

# \- Balancing gameplay and resource management

# \- Testing, building, and publishing a complete game

# 

# \## Project Status

# 

# \- \*\*Version:\*\* 1.0.0

# \- \*\*Status:\*\* Released

# \- \*\*Platform:\*\* Windows x64

# \- \*\*Engine:\*\* Unity 6

# \- \*\*Game Type:\*\* Single-player FPS / Wave-Based Defense

# 

# \## Credits

# 

# Third-party models, animations, and audio assets are used in accordance with their respective licenses.

# 

# Generative AI assistance was used during development for programming guidance, implementation support, and documentation.

# 

# \## Developer

# 

# \*\*Bünyamin Teke\*\*

# 

# Software Engineering Graduate | Game Programming

# 

# \[Itch.io Profile](https://bunyaminteke.itch.io/)

# 

# \---

# 

# \*Bastion Protocol — Defend. Survive. Prevail.\*

