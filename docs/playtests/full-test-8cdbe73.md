# Full Unity test of the expansion (T-45)

**27 December 2026, 10.34 to 11.43, on Jiliani's MacBook Pro 13 inch (M1, 8 GB, macOS 27.0.1), Unity 6000.3.31f1.** Tested `main` 22c2a86, which has the game of b29a3da and scene 8cdbe73. The only difference was a local product name, so the test used its own folder for the saved game. Pull request 37 was not in it, and Build Neighbourhood was not run.

| Tests | Ran | Passed | Failed |
|---|---|---|---|
| Edit Mode | 535 | 534 | 1, passed when run again |
| Play Mode | 254 | 254 | 0 |

The Console had no errors before the tests or after the checks by hand. The Mac ran on its battery, and the lowest free memory seen was 27%.

**The one failure:** `MoneySafetyTests.NothingIsEverPaidTwice(8)`: "Timeout value of 180000 ms was exceeded." Run alone, all eight cases passed, in 199 seconds together. So it was too slow in the long run on this Mac, and no wrong amount was found. The same case ran out of time in a long run of the version before this one. The cause of the slowness is not known. The whole Edit Mode run took 939 seconds.

The seven classes from the handoff ran first: OpeningTest 92, PhoneLookTest 8, GatheringLookTest 5, PathBehindTest 4, HouseLookTest 3, ClosedRoomsTest 3 and KampungLookTest 2. All passed.

`AMoveShowsAndEndsByItsTime`, which failed on an older version, passes now. Play Mode ran in 37 groups, about 39 minutes plus breaks. No test or script was changed.

## By hand, with a copy of a one-star save
| Check | Result |
|---|---|
| "Cuci Tangan" just inside the door | The button shows from just inside the door (1.04 m from the middle of the room). In the doorway itself (1.14 m) there is none. It was not pressed |
| Friday 20.04 at the TOILET sign | The sign is readable, with people on both sides of it. A passer-by walked in front of the listeners |
| KLINIK DESA after a hit | Nothing stands in front of it. The speech bubble of Bidan Rini covers its upper half until the player answers. The hit came from the game's own code, not from a real vehicle |
| "Cerita tamu" without stories | One card with a book: "Belum ada apa-apa di sini." Ulasan has no row for it then, so the page was opened directly |

## Files that Unity changed by itself
- Twelve in `Assets/_Game/Art/UI`: the `.png.meta` of `Icon_Broken`, `Building`, `Dirty`, `Free`, `Occupied`, `Paper`, `Phone`, `Request`, `Reserved`, `Review`, `Sheet` and `Working`. Unity adds a sprite entry such as `Icon_Phone_0`, the same each time, so this will probably happen on David's Mac too.
- `ProjectSettings/SceneTemplateSettings.json` is new.

None of them is in this pull request.

## Found before, while trying this version
- With leaves near the daybed, at about (-3.70, 7.60), the button says **Sapu** unless the owner stands right against the bed.
