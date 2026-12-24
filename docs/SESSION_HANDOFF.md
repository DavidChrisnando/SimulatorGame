# Session handoff

Rewrite this file at the end of every session. Keep it under one page and describe only the present.

**Updated:** 24 December 2026, afternoon Melbourne time, by Claude

## Where things stand
- **The stable version is 77453d8 plus the corrected test 7ebb57e** (the code of fd905b3 with its scene). In Unity on David's Mac 400 of 400 Edit Mode tests pass. The full Play Mode run passed 100 of 101. The one failure was a test that stood in the wrong place. It is corrected and passes on its own, but there was no second full Play Mode run. Carrying, the sign preview, the main screen, 2x and hiring Sari also work by hand. Before it: 42e6270 (387 and 99, all passed), and 6be5c07.
- **The newest code, bdaf119 with scene 2687e90, has no result from Unity yet.** It adds Warung Bu Sri, the list of what is still locked, furniture, and small corrections (bdaf119, listed in CHANGELOG.md). Expected 416 Edit Mode and 104 Play Mode tests. It needs Build Neighbourhood once more, for the place of the hand pictures.
- **The first Unity run of it (c1010f7) hung.** It compiled without Console errors and Build Neighbourhood lost nothing, but Edit Mode showed no result for 15 minutes and was cancelled, and Play Mode was stopped before any result. The cause is unknown. Outside Unity all tests finish in about a minute, on .NET and on Mono, the kind of runtime that Unity uses. So a loop in the tests or rules is unlikely. A guess that nobody checked: Unity was waiting for something else, such as a question about saving the freshly built scene, or for memory. Since 0b3c662 a loop in an Edit Mode test that never ends fails with its line.
- Everything is on branch `claude/project-thread-fg436x`, pull request 1, unmerged. Merging, installing Android support, buying and publishing still need David's yes.
- Old saves keep their money, rooms and stars, and start without furniture.
- What became of each point that David and Jiliani raised is in FEEDBACK_24_DEC.md. Prices and what was only simulated are in ECONOMY.md.
- Ads are only simulated. An e-wallet is left out on purpose, see "Bank account" in ECONOMY.md.
- The project uses Unity 6000.3.31f1. Scene Fusion is on pull request 4 and isn't part of this branch. The partner's colours and dialogue are on pull requests 2 and 3, and her Kamar 1 is on pull request 5.

## Waits for David
1. PLAN_LAYOUT.md: may the toilet and the laundry move between marked places, and does a move cost money?
2. ECONOMY.md: a one-time Rp950.000 for older saves with one room, such as David's, because they started with less.
3. Buying the land of the warung. It has no plan yet and comes after the second star.
4. For the phone: disk space, Android support, a package name and a phone.

## Known and left alone
- From the far side of the street a goal of three lines can still touch the hotel's name.
- Two icons above doors can touch for a moment while the owner walks (about 1% of the pictures).
- A thin line between Kamar 3 and Kamar 1 while the walls are hidden.
- With the keyboard, answers in a conversation still need the mouse.

## Not tested
A real phone, an Android build, performance. How the sounds really sound to a person. Furniture adds about 400 hidden objects to the scene with eight rooms, so check how long loading takes.

## Risks
- Android support needs 10.5 GB of free space on the Mac.
- Changing the product or company name moves the folder of the saved game, so copy the save.
- The save grows by about 1.3 KB per game day.
- The old 6.7 project "Simulator Game" is not the game project. Never open it in 6000.3.31f1.

## Next actions
The Mac belongs to David now. The next Unity run waits for a word from David.
1. David plays the stable version (PLAYTEST.md). A new game shows the present start better than the older save. Copy the save first.
2. On bdaf119: Build Neighbourhood, save the scene, and restart Unity. Run only `WarungTests` first, then all Edit Mode tests, then Play Mode. If it hangs again, look for an open question in Unity and read the end of Editor.log before stopping it.
3. By hand: the warung after 16.00, the list in Usaha, furniture, 2x that dims, a message at the storage, and whether the hand pictures leave the "WC" sign free at 16:9.
4. Someone saw the storage shelf in a new game before it opens. The code hides it and a Play Mode test checks that, so a picture and the steps are needed.
5. After David's answers: the layout. Still open from the feedback: more events in and around the hotel, and more people in the street as days pass.
