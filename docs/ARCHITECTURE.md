# Architecture

This is the plan. The prototype code is written but has not run in Unity yet. Mark a section "Built" once it exists and has been tested.

## Technical choices
| Area | Choice | Status |
|---|---|---|
| Unity version | 6000.3.31f1 (6.3 LTS), chosen because Scene Fusion officially supports it | Decided by David, 22 December 2026 |
| Rendering | Universal Render Pipeline, mobile settings | Set by the brief |
| Input | Unity Input System for keyboard and mouse. The on-screen joystick and look area call the same PlayerController | Written |
| Interface | Unity UI (uGUI). The prototype uses its basic Text, which needs no font setup. TextMeshPro comes with the Phase 2 interface | Written |
| Guest movement | Unity NavMesh, built each time the game starts, so moved furniture never needs a manual bake | Written |
| Save files | Versioned JSON on the device | Planned for Phase 2 |
| Online services | None | Planned |

Once the project is in the repository, `ProjectSettings/ProjectVersion.txt` is the record of the version in use.

## Repository layout
The repository root is the Unity project root.

```
CLAUDE.md, AGENTS.md      AI instructions
docs/                     These documents
Assets/_Game/
  Scenes/                 HotelMain and test scenes
  Scripts/Core/           Rules with no Unity scene code: money, rooms, guests, time
  Scripts/Gameplay/       Components that connect the rules to the scene
  Scripts/UI/
  Scripts/Editor/         Generators and other Editor tools
  Tests/
  Data/                   Balancing values and settings
  Prefabs/  Art/  Audio/
Assets/ThirdParty/        Imported assets, listed in ASSETS.md
Packages/  ProjectSettings/
```

## How the parts depend on each other
```
UI  ───────►  Gameplay  ───────►  Core  ◄───────  Tests
                                   ▲
                                 Data
```
- **Core** holds the rules and never refers to Gameplay or UI. That lets us test the economy and booking quickly, without running a scene.
- **Gameplay** handles movement, doors, guests walking and interactions.
- **UI** shows state and passes on button presses. It contains no rules.

## Core systems for the prototype
| System | Responsible for |
|---|---|
| Wallet | Balance and the record of every change |
| Rooms | Room state changes |
| Booking | Accept, reject, assign, pay, check out |
| Guests | Guest state changes |
| Upgrades | Cost, ownership and effect |
| Interaction | What the player is looking at and can do |

Room and guest states are defined in GAME_DESIGN.md.

## Rules for generators
Editor tools build walls, rooms and furniture so nobody places them one by one.
- Everything a generator makes sits under one parent object and carries a `Generated` marker component with a stable ID.
- Running it again updates objects by ID. It never creates duplicates.
- It never changes objects without the marker. To protect a generated object from later runs, remove its marker.
- It skips generated objects that were moved, resized or given another material by hand, and never recreates ones that were deleted.
- Generators support Undo and list what they changed.

## Prototype hotel
**Hotel Juragan > Build Prototype Hotel** in Unity's menu bar creates or updates `Assets/_Game/Scenes/HotelPrototype.unity`. It never opens or changes HotelMain. Prices and waiting times are in `Data/EconomyConfig`, and the guest's lines are in `Data/GuestDialogue`. The generator creates both files the first time.

Start reading the code at `HotelDirector.cs`, which lists a guest's visit in order, and `HotelGame.cs`, which holds the rules.

## Performance
Targets: a stable 30 FPS on affordable Android phones and 60 FPS on capable ones. These count only when measured on a real phone.

Use few real-time shadows, baked lighting where it helps, shared materials, reused objects for repeated spawns, and little physics. ART_STYLE.md has the budgets for models and textures.
