# Session handoff

Rewrite this file at the end of every session. Keep it under one page and describe only the present.

**Updated:** 24 December 2026, afternoon Melbourne time, by Claude

## Where things stand
- **42e6270 is the newest version with a full pass in Unity** (scene e647d38: 387 Edit Mode and 99 Play Mode tests on David's Mac). Its checks by hand are still open. The version before it with everything checked, also by hand, is 6be5c07.
- **fd905b3 with scene 77453d8** passes 400 of 400 Edit Mode and 100 of 101 Play Mode tests, and carrying, the sign preview, the main screen, 2x and hiring Sari work by hand. The one failure was the test about Sari, which stood where a waiting guest comes first. 7ebb57e corrects that test and hasn't run in Unity yet. fd905b3 adds carrying by hand, the storage with pictures, Sari who goes home after a no, a look at each sign, apps that open from the main screen, and 2x.
- **54daf07 is the newest game code and has NOT run in Unity.** It adds Warung Bu Sri, the list of what is still locked, and furniture. It needs Build Neighbourhood. Expected 414 Edit Mode and 104 Play Mode tests. The rule tests pass outside Unity.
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
1. Run the corrected test `SariIsHiredInTheYardAndCleansARoom` (7ebb57e) in Unity.
2. Run Build Neighbourhood and all tests on 54daf07, then check by hand what AUTONOMOUS_PROGRESS.md lists as not run.
3. David plays the new version (PLAYTEST.md). A new game shows the present start better than the older save. Copy the save first.
4. After David's answers: the layout. Still open from the feedback: more events in and around the hotel, and more people in the street as days pass.
