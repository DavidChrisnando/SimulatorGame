# Architecture

This is the plan. No game code exists yet. Mark a section "Built" once it exists and has been tested.

## Technical choices
| Area | Choice | Status |
|---|---|---|
| Unity version | 6000.3.31f1 (6.3 LTS), chosen because Scene Fusion officially supports it | Decided by David, 22 December 2026 |
| Rendering | Universal Render Pipeline, mobile settings | Set by the brief |
| Input | Unity Input System, so keyboard and touch share the same actions | Planned |
| Interface | Unity UI (uGUI) with TextMeshPro | Planned |
| Guest movement | Unity AI Navigation (NavMesh) | Planned |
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
- Generators support Undo and list what they changed.

## Performance
Targets: a stable 30 FPS on affordable Android phones and 60 FPS on capable ones. These count only when measured on a real phone.

Use few real-time shadows, baked lighting where it helps, shared materials, reused objects for repeated spawns, and little physics. ART_STYLE.md has the budgets for models and textures.
