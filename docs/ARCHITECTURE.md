# Architecture

How the game is built. PROGRESS.md says which features have been tested. "Tested" below means in Unity on David's Mac, not on a phone.

## Technical choices
| Area | Choice | Status |
|---|---|---|
| Unity version | 6000.3.31f1 (6.3 LTS), chosen because Scene Fusion officially supports it | Decided by David, 22 December 2026 |
| Rendering | Universal Render Pipeline, mobile settings | Set by the brief |
| Input | Unity Input System for keyboard and mouse. The on-screen joystick feeds the same OwnerController, and FollowCamera handles zoom and rotation | Tested, except pinch zoom |
| Interface | Unity UI (uGUI). Version 0.1 uses its basic Text, which needs no font setup. TextMeshPro comes with the Phase 2 interface | Tested |
| Guest movement | Unity NavMesh, built each time the game starts, so moved furniture never needs a manual bake | Tested |
| Save files | Versioned JSON on the device, with one backup. New fields are optional, so older saves keep loading | Tested |
| Online services | None | Planned |

Once the project is in the repository, `ProjectSettings/ProjectVersion.txt` is the record of the version in use.

## Repository layout
The repository root is the Unity project root.

```
CLAUDE.md, AGENTS.md      AI instructions
docs/                     These documents
Assets/_Game/
  Scenes/                 Neighbourhood, the game. HotelMain is outside, in Assets/Scenes/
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

## Where to find things
| To change | Open |
|---|---|
| Rules for the plot, rooms, guests and bargaining | `Core/HotelGame.cs`, with `Room.cs` and `Guest.cs` for their states |
| Money and its record of changes | `Core/Wallet.cs` |
| The day and time | `Core/GameClock.cs`. `HotelGame.PassTime` decides what happens at each minute |
| What a stay cost, and its receipt | `Core/Stay.cs` |
| Reviews and tips | `Core/GuestOpinion.cs` |
| Guests who come back, and the mother who needs Kamar 1 | "ReturningGuest" in `HotelGame.cs`; the words are chosen in `UI/GuestConversation.cs` |
| How many guests come | `Core/Demand.cs`. The same game always gets the same guests, also after loading |
| The jasmine pots that grow with the number of guests | `Gameplay/LandGarden.cs` |
| The terrace canopy, its bench and drinks | `Gameplay/CanopySpot.cs`; the rules are in `HotelGame` |
| Kinds of streets, visitors, buyers and celebrations | `Core/Demand.cs` |
| Business levels and what they need | `Core/LevelGoal.cs`; their look is `Gameplay/LevelLooks.cs`, and `NightLamps.cs` lights the lamps |
| Arrow to the next place for a new player | `Gameplay/GoalArrow.cs`; the hints at the bottom are `Hint()` in `UI/GameScreen.cs` |
| The four mini-games | `UI/MatchScreen.cs` and `MatchPiece.cs` hold what they share. `TidySheetScreen.cs` and `SheetShape.cs` are the sheet, `LaundryGame.cs` the sorting, `WireGame.cs` the repair, `BreakfastOrderScreen.cs` and `Core/BreakfastOrders.cs` the trays. Results are `HotelGame.TidySheet` and `ServeOrders` |
| Storage, suppliers and deliveries | `Core/Stock.cs`, with the rules in `Core/HotelGame.Storage.cs`. A new item needs a `StockItem`, a price in `SupplierValues` and `stock.item.N` in Texts.txt. `Gameplay/DeliveryView.cs` drives the vehicles and `BoxSpot.cs` is the boxes at the gate; both only follow the orders |
| Laundry | `Core/Laundry.cs`, `Core/HotelGame.Storage.cs`, and `Gameplay/StorageSpot.cs` between the rooms |
| The hotel's name | `UI/HotelNameScreen.cs` asks for it, `Gameplay/HotelNameSign.cs` shows it |
| The bank | `Core/HotelGame.Bank.cs`. What is in it follows from the transactions, so nothing extra is saved |
| What is said on the screen, and in which order | `Core/SpeechLine.cs`: news and new levels go first and are never lost |
| What needs the player first | `Tasks()` in `Core/HotelGame.Tasks.cs` sorts everything that waits, and the goal line shows the first |
| The checklist for a star | `Core/HotelGame.Stars.cs` |
| The weekly tax | `Core/HotelGame.Tax.cs` |
| Helpers for a daily wage | `Core/HotelGame.Team.cs`, `Gameplay/TeamView.cs`, and `AddTeam` in `UI/PhoneScreen.Hotel.cs`. Another one needs a `HelperRole`, a line under `helpers` in `Data/EconomyConfig` and words |
| The food stall | `Core/HotelGame.Restaurant.cs`, `Gameplay/RestaurantSpot.cs`, `BuildRestaurant` in the generator and `restaurant` in `Data/EconomyConfig`. Another level needs a line there, its models and its texts |
| Decoration in fixed places | `Core/HotelGame.Decor.cs`, `Gameplay/DecorLooks.cs` and `DecorPaint.cs`, `BuildDecor` in the generator, and `AddDecor` in `UI/PhoneScreen.Hotel.cs`. The free looks also use `YardView`, `StarLooks`, `BreakfastSpot` and `TeamView`. Another place needs a `DecorSlot`, a line under `decor` in `Data/EconomyConfig`, models and words |
| Furniture in the rooms | `Core/HotelGame.Furniture.cs`, `furniture` in `Data/EconomyConfig`, `Furniture` in the generator, `RoomView.cs` and `AddFurniture` in `UI/PhoneScreen.Hotel.cs` |
| The street past the gateways: "Pulang", the slower clock | `UI/HomeButton.cs`, `MinutesPerSecond` in `Gameplay/HotelDirector.cs` |
| Warung Bu Sri and her orders | `Core/HotelGame.Warung.cs`, `Gameplay/WarungSpot.cs`, `Gameplay/OrderSpot.cs`, `UI/WarungConversation.cs` |
| Rain, and who shelters from it | `Core/HotelGame.Rain.cs`, `Gameplay/ShelterSpot.cs` and `StreetLife.cs`. How often: `rainChance` in `Data/EconomyConfig` |
| The cat of the yard | `Core/HotelGame.Cat.cs`, `Gameplay/CatSpot.cs`, `UI/CatConversation.cs` and `Editor/NeighbourhoodGenerator.Cat.cs`. Its way is in `CatSpot`, and `CatLookTest` checks that nothing stands on it |
| The owner's moments of rest | `Core/HotelGame.Moments.cs`, `Gameplay/RestSpot.cs` (daybed), `Gameplay/WashSpot.cs` (tap), `UI/MomentConversation.cs` and `Editor/NeighbourhoodGenerator.Moments.cs`. `OwnerController.Settle` puts the owner where nobody can walk |
| Evenings: Pak RT's request, and tea for a guest | `Core/HotelGame.Favour.cs` with `Gameplay/PakRtSpot.cs` and `UI/PakRtConversation.cs`, `Core/HotelGame.Tea.cs` with `Gameplay/GuestLife.cs` and `ChatSpot.cs` |
| Stories in a chat | `story.` in Texts.txt, `ChatsWith` in `Core/HotelGame.Memories.cs`, `Gameplay/ChatSpot.cs` |
| The list of what is still locked | `Core/HotelGame.Locked.cs`. It only reads the conditions, so a new feature with a condition needs a line there |
| Electricity, water, WiFi and noise | `Core/Trouble.cs` and `Core/HotelGame.Troubles.cs`; the page is `AddTrouble` in `UI/PhoneScreen.Guests.cs` |
| Rewarded ads | Rules in `Core/HotelGame.Ads.cs`, the pretend ad in `UI/AdScreen.cs` |
| The phone | `UI/PhoneScreen.cs` opens the pages; what stands on them is in `PhoneScreen.Hotel.cs`, `.Money.cs` and `.Guests.cs`. A page makes `PhoneRow`s with words, a value, a picture, a colour (`PhoneTone`) and a bar, and `PhoneRowView` shows each as a line or a card. `HasCards` says which pages use cards. A new app needs a value in `PhonePage`, a picture in `UI/AppIcon.cs`, a name in Texts.txt and a place in `BuildPhoneHome`. A new picture needs a value at the end of `PhonePicture` and a PNG from `docs/ui/phone-pictures` |
| The wrap-up at midnight | `Core/DaySummary.cs` adds up, `UI/DayRecap.cs` shows it |
| Shared toilet | `Core/Toilet.cs`, `Gameplay/ToiletSpot.cs` at its door, `UI/ToiletMarker.cs` above it. It stands inside the fence at `ToiletPlace` in the generator, and its lamp, the tap and the places of the guests follow from that number. Until the first star it is a simple brick one, then Jiliani's model. Rooms use `UI/RoomMarker.cs`; both build on `DoorMarker.cs`. A sign glides down when the goal or the hotel's name is in its way, and fades out where that isn't possible. Signs of the floor the owner isn't on only show if they need the player |
| Icons | `UI/GameIcon.cs` draws each `Symbol`, `UI/IconSet.cs` holds pictures that replace the drawings, `UI/DrawnIcon.cs` has the shapes it shares with the apps on the phone. A door sign is white and only shows within 7 metres when nothing has to be done; one that needs the player is coloured and shows from everywhere, below another sign if that is in its way |
| The goal line and its second choice | `Core/HotelGame.Goals.cs` (what to offer), `UI/GameScreen.cs` (the words) |
| Messages | `Core/SpeechLine.cs` decides the order. `UI/GameScreen.cs` shows one message at a time: a panel with answers, then important words, then the panel of the thing nearby, then ordinary words |
| The start on the family land | `Gameplay/TidyLandSpot.cs`, `UI/SignConversation.cs`, `Gameplay/HotelNameSign.cs`. The save field `ownsPlot` now means that the land is tidy |
| Sounds | `Core/SoundMaker.cs` calculates them, `UI/GameSounds.cs` plays them, `UI/SoundSet.cs` holds recordings that replace them |
| Frame rate on a phone | `UI/FrameRate.cs` |
| Sari the cleaner | `Core/Cleaner.cs` and "Sari, the cleaner" in `HotelGame`; `Gameplay/CleanerSpot.cs` is her corner, `CleanerView.cs` her body and `UI/CleanerConversation.cs` the talk |
| Work that takes time | `Core/Job.cs` is one piece of work, "Work that takes time" in `HotelGame` holds the rules. A new kind of work needs a `JobKind`, a row in the `jobs` table of `Data/EconomyConfig` and its own ending, like `FinishCleaning` |
| Skills and experience | `Core/Skills.cs`; the page is `AddSkills` in `UI/PhoneScreen.Hotel.cs` |
| Which room Sari cleans first | `NextRoomForCleaner` and `PutRoomFirst` in `HotelGame`, chosen in `UI/CleanerConversation.cs` |
| Land beside the hotel | `Core/HotelGame.Rooms.cs` has the rules, `Gameplay/SideLand.cs` changes the fences and `LandSpot.cs` sells the land beyond Kamar 3. The land for Kamar 3 comes with the first star (`HotelGame.Stars.cs`) |
| Another room | A line in `Core/RoomPlan.cs` (its land, its place in the row, near the toilet or not), its steps under `moreRooms` in `Data/EconomyConfig`, and `BuildRoom`, a door point and a place for Sari in the generator. The game has as many rooms as both lists allow. A conversation has eight buttons (`ChoicePanel`), so it holds seven rooms and a no |
| Sari's walk | `WalkMinutes` in `Core/Cleaner.cs`. The rules count it on the game clock, and her body only follows |
| Cooking breakfast | "Breakfast" in `HotelGame`, and `Gameplay/BreakfastSpot.cs`. Its job has room number 0 |
| Fans, ACs, guests who ask for a fan, and the technician | `Core/Fans.cs` and "Fans" in `HotelGame`; the choice at the door is `UI/FanConversation.cs`. An AC takes the place of the fan (`Room.HasAc`) and uses the same fault with a longer repair |
| Improving a room | `Core/HotelGame.Upgrades.cs`. Something new, such as a TV, needs a value in `RoomExtras`, a line under `roomExtras` in `Data/EconomyConfig`, a look in `RoomView` and its words. The choice at the door is `UI/UpgradeConversation.cs` |
| Prices, length of stay, wishes, saying no | `Core/HotelGame.Prices.cs`; the talk at the table is `UI/GuestConversation.cs`, the page is `AddPrices` in `UI/PhoneScreen.Hotel.cs` |
| What a guest liked and minded | `Core/GuestOpinion.cs`. Stars, review and advice all come from `PointsOf` |
| What guests do during a stay | `Gameplay/GuestLife.cs` for going out, `Gameplay/RoomGuest.cs` for the guest inside, `Gameplay/ChatSpot.cs` for a chat. Only the chat is in the rules |
| The room booked by phone | `Core/HotelGame.Booking.cs`, `Core/Booking.cs`; the message is `AddMessage` in `UI/PhoneScreen.Guests.cs`. `takesBookings` in EconomyConfig turns it off |
| Towels and sweeping by the staff | `Core/HotelGame.Chores.cs` |
| Which apps the phone has | `Core/HotelGame.Apps.cs`. Another one needs a `PhoneApp`, a page in `PhonePage` at the same place in the list, a condition in `HasUseFor`, a picture in `UI/AppIcon.cs` and a tenth place on the first screen |
| Supplies that order themselves | `Core/HotelGame.AutoOrder.cs` |
| Pavements, roads and crossings for people on foot | the one list is `Gameplay/StreetPlan.cs`; when the road is quiet: `QuietStreet.cs`; where people come from: `StreetEnd.cs`; how they walk: `GuestActor.WalkTo` |
| Parts of the village that open with stars, and the garden | `Core/HotelGame.Village.cs`. A new area needs a `VillageArea`, its `IsMade`, and `village.area.N` and `village.open.N` in Texts.txt. The barrier is `Gameplay/AreaGate.cs`, the garden `Gameplay/GardenSpot.cs` with `UI/GardenGame.cs` |
| The clinic after a hit | `UI/ClinicVisit.cs`, which listens to `OwnerBump.Happened` |
| The drawn map of the village | `UI/VillageMap.cs`: one call of `Show`. It has no numbers of its own about what is open |
| What isn't drawn while its room is closed | `Gameplay/ClosedRooms.cs` on the camera, with the layer "Room inside" |
| Leaves, inviting people, quick nights | `Core/HotelGame.Yard.cs`; the people in the street are `Gameplay/StreetLife.cs` and `Gameplay/InviteSpot.cs` |
| Comparing the first investments | `Core/InvestmentAdvice.cs` |
| Light for day and night | `Gameplay/DayLight.cs`, on the Sun |
| The phone (HP) | `UI/PhoneScreen.cs` |
| The arrow at the edge of the screen | `UI/EdgeArrow.cs`, with its sums in `UI/ScreenEdge.cs`. A new button on the screen belongs in its `keepClear` list |
| What a saved game contains | `Core/SaveData.cs` |
| Things that take time, such as building | `Gameplay/HotelDirector.cs` |
| What the owner can do at a place | A script based on `Gameplay/ActionSpot.cs`, such as `RoomSpot` or `PakRtSpot` |
| Prices, chances and waiting times | `Data/EconomyConfig` in the Inspector |
| Any words the player reads | `Data/Texts.txt` |

**Time and money:** there is one clock, and everything that happens is recorded as a minute on it. The list of transactions is the only truth about money: the balance is their sum, and a stay can't pay for the same thing twice. The clock stands still while a screen blocks the owner (`OwnerController.SetBlocked`). Only the phone lets the owner walk on (`CanWalk`), and the time goes on with them.

The scene and the screen listen to `HotelGame.Changed` and redraw themselves, so a rule never needs to know what is on the screen.

## Rules for generators
Editor tools build walls, rooms and furniture so nobody places them one by one.
- Everything a generator makes sits under one parent object and carries a `Generated` marker component with a stable ID.
- Running it again updates objects by ID. It never creates duplicates.
- It never changes objects without the marker. To protect a generated object from later runs, remove its marker.
- It skips generated objects that were moved, resized, reworded or given another material by hand, and never recreates ones that were deleted.
- Generators support Undo and list what they changed.

## The game scene
**Hotel Juragan > Build Neighbourhood** in Unity's menu bar creates or updates `Assets/_Game/Scenes/Neighbourhood.unity`, following the layout in V0_1_SPEC.md. It never opens or changes HotelMain.

**Trying things out quickly:** in Play mode, **Hotel Juragan > Test** adds money or finished stays, or passes time. The Lewati button does the same for a player, but stops when something happens.

The third step of the second floor makes it longer, for the rooms of `Site.UpstairsWest`. Another floor works like another room: `HotelGame.Floors.cs` has its steps, `RoomPlan` says which rooms are on it, and `Floors.Height` is its height. `FloorView` hides a whole floor while the owner is below it, `RoomRow` opens the fronts only for an owner on the same floor, and an `ActionSpot` can only be reached from its own floor.

Walking, camera angle and zoom are in `Data/WalkAndCameraConfig`. You can change them while the game is playing, and the new values stay. Add `HideWhenBlocking` to anything tall that may cover the owner.

## Performance
Targets: a stable 30 FPS on affordable Android phones and 60 FPS on capable ones. These count only when measured on a real phone.

**Reviewed in the code on 22 December 2026, not measured on a phone.** Android already uses the Mobile quality level: 80% render scale, one light with one shadow cascade, and no depth or opaque texture. The rules need under 1 KB of memory per frame. Without a frame-rate setting, Unity runs Android games at 30 FPS.

**The save grows by about 1.3 KB per game day,** because it keeps every transaction and stay. Simulated with an attentive player:
| Game day | Save size |
|---|---|
| 30 | 40 KB |
| 365 | 0.5 MB |
| 1,000 | 1.3 MB |
| 1,400 | 1.9 MB |

It is written about 24 times per game day. If a phone stutters when saving, add up transactions older than about 60 days into one total per kind, and keep counts for stays that are removed.

**Only a phone can answer:**
- FPS with shadows, two guests and Sari, and whether 60 is possible (`Application.targetFrameRate`)
- Heat and battery after 20 minutes
- A stutter when saving, with an old save, and when the walkable area is rebuilt after building
- Loading time and memory
- Whether words and buttons feel large enough in the hand, drag feeling and the safe area
- Whether the game is saved when Android closes it in the background

**The scene with eight rooms, reviewed on 23 December 2026.** Counted in the scene file, not measured on a phone:

| | Drawn objects | Triangles |
|---|---|---|
| Everything in the file | 1,320 | 310,000 |
| New game, estimate | about 70 | 15,000 |
| Complete hotel, estimate, one style in each place | about 750 | 160,000 |

- **Not bought or not chosen costs almost nothing.** Scaffolding, building steps, sale signs, other styles and empty rooms are switched off when the game starts, with their scripts and colliders. In the file they look active. They do make loading a little longer and take some memory.
- **Hidden isn't switched off.** Walls that open for the player still cast their shadow, and a floor out of sight keeps its colliders. Both are on purpose.
- **Lights:** only the sun, with hard shadows. All lamps are bright materials without a light.
- **Shadows: changed.** Everything used to cast one, so the phone drew it twice. The generator now leaves out things up to 4 cm high, bars thinner than 9 cm and things under 25 cm, about a quarter of the objects in a complete hotel. A shadow setting changed by hand is kept.
- **Materials: left alone.** There are 54, almost all with the same simple shader and no pictures. Unity's SRP Batcher joins those by shader, so sharing them would gain little, and separate names let the partner change one colour at a time.
- **Too many separate drawings.** Measured in the Editor at 691f7b7, before joining: with eight rooms 1,450 draw batches with the PC settings, and 636 with `Mobile_RPAsset`, of which more than half were shadows. With three rooms 629 with the PC settings. `JoinedParts` on the parent of the neighbourhood now joins parts with one material when the game starts. That halved the batches: 776 with the PC settings and 333 with `Mobile_RPAsset`, 143 without shadows. Triangles rose by 10 to 17%, because larger pieces are skipped less often outside the picture.
- **Round shapes are the most triangles.** A placeholder ball has 768 whatever its size, and balls are most of the triangles of a complete hotel. Real models solve this: a flower or a lamp needs fewer than 100.

**How joining works.** Build Neighbourhood lists parts that always appear, move and hide together: the ones no script knows, under the same nearest object that a script does know. At the start of the game, parts from that list with the same material, layer and shadow setting become one mesh, and only their colliders stay. The scene in the Editor doesn't change. Anything switched off, moved or given another component by hand keeps working, because the game checks each part again.
- A script that hides, moves or colours one part needs a reference to it. Then Build Neighbourhood leaves it out. Code that uses the children of an object instead has to be named in `ListJoinedParts`, like `Plot rubbish`.
- To compare, switch off `Join` on `Neighbourhood (generated)` before pressing Play.

**Lighter shapes of people.** Written on 26 December 2026, not run in Unity yet. Build Neighbourhood makes two lists in `Art/Placeholder` from the finished models and never changes a model. `Simple shadows` has a shape of 700 triangles for the shadow of each person, which `BodyShadow` moves together with the body. `Seen sides` has the guests who sit or sleep without the triangles that a camera from above never sees. Estimated for a full hotel: about 23,000 to 29,000 triangles less by day and 50,000 to 63,000 less at dinner.
- To compare, switch off `Use` on a list. For `Seen sides`, run Build Neighbourhood after that.
- A new model of a person gets its shapes with the next Build Neighbourhood. If its number of points stays the same but its form changes, delete its pair from both lists first.
- `Hotel Juragan > Test > Count triangles in the picture` writes in Play mode which groups need the most.

If a phone is too slow, try these in this order, and measure after each one:
1. Shadow distance from 50 to 30 metres, and HDR off, in `Mobile_RPAsset`.
2. One picture with all colours, so that parts with different colours can be joined too. Not built, because the numbers for a phone are already moderate. By count that would leave about 410 drawings.
3. Real models that are one object with one material. A room of 47 parts can be 5 to 8.
4. The phone and the main screen on separate canvases, because one changed word rebuilds the whole canvas.

Use few real-time shadows, baked lighting where it helps, shared materials, reused objects for repeated spawns, and little physics. ART_STYLE.md has the budgets for models and textures.

## Sizes on a phone
Calculated, not yet seen on a real phone. The screen is drawn as if it were 1920 x 1080 at 16:9, and about 2147 x 966 at 20:9. Android asks for body text of about 16 sp and buttons of about 48 dp, where 160 dp is one inch.

| Phone | Units per inch | 16 sp | 48 dp |
|---|---|---|---|
| 5.5 inch, 16:9 | 400 | 40 | 120 |
| 6.5 inch, 20:9 | 362 | 36 | 109 |

So words are at least 40 and buttons at least 120 on both sides (`WordSize` and `ButtonHeight` in ScreenGenerator, checked by a Play Mode test). Phones that count more pixels as one dp would ask for a little more, up to 48 and 144. If words don't fit, shorten them or use a second line. The game doesn't follow the phone's own setting for larger text.
