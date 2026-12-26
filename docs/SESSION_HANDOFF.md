# Session handoff

Rewrite this file at the end of every session. Keep it under one page and describe only the present.

**Updated:** 26 December 2026, morning Melbourne time, by Claude

## Where things stand
- **`main` holds the tested game** (80308ad): the simple start with free looks to choose in Hias, Jiliani's style on every screen, the warmer evenings, the yard with a stone path and terrace pots, and her pull requests 2, 3 and 5 to 17. In Unity on David's Mac 428 of 428 Edit Mode tests and 142 of 142 Play Mode tests passed, and the checks by hand.
- The way back if something is wrong: 27c73ac, the version before it, which also passed everything.
- **Not in `main`:** only Scene Fusion, on pull request 4.
- **David decided on 26 December:** Penginapan Melati with its simple room is the early game. Everything richer is an upgrade or furniture that the player chooses. The third star keeps needing the complete hotel. The list is in OPTIONAL_UPGRADES.md.
- On 26 December David allowed merging into `main` and installing. Only a commit that has passed in Unity goes into `main`. Buying and publishing still need David's yes.
- The modern room and Dimas' uniform can be chosen from the second star. The coordinator chose that, and David can still change it.
- Draw batches with the phone's settings, measured in the Editor: 347 with the third-star save, 416 with eight full rooms. Triangles with eight full rooms: about 118,000, below the proposed limit of 200,000. Both were measured before the yard, which adds a little.
- Commit `Room colours.mat` and its .meta together with the scene, or the models lose their colours on other laptops.
- **A new model or picture needs a full .meta file from Unity.** One with only an id imports wrongly without any message.
- Old saves keep their money, rooms and stars, and start without furniture.
- What became of each point that David and Jiliani raised is in FEEDBACK_24_DEC.md. Prices and what was only simulated are in ECONOMY.md.
- Ads are only simulated. An e-wallet is left out on purpose, see "Bank account" in ECONOMY.md.
- The project uses Unity 6000.3.31f1.

## Waits for David
1. PLAN_LAYOUT.md: may the toilet and the laundry move between marked places, and does a move cost money?
2. Buying the land of the warung. It has no plan yet and comes after the second star.
3. For the phone: disk space, Android support, a package name and a phone.

## Known and left alone
- When everything for a star is ready, only the goal line and the app Usaha say so, and any waiting job hides the goal (T-39). David's Omah Santai has everything for its third star.
- From the far side of the street a goal of three lines can still touch the hotel's name.
- Two icons above doors can touch for a moment while the owner walks (about 1% of the pictures).
- A thin line between Kamar 3 and Kamar 1 while the walls are hidden.
- With the keyboard, answers in a conversation still need the mouse.

## Not tested
A real phone, an Android build, performance. On the phone, look also for flicker on the paving. How the sounds really sound to a person. Whether the goal arrow is easy to see on the stone. A guest who walks to the shared toilet across the new yard. Furniture adds about 400 hidden objects to the scene with eight rooms, so check how long loading takes.

## Risks
- Android support needs 10.5 GB of free space on the Mac.
- Changing the product or company name moves the folder of the saved game, so copy the save.
- The save grows by about 1.3 KB per game day.
- The old 6.7 project "Simulator Game" is not the game project. Never open it in 6000.3.31f1.

## Next actions
1. David plays the version in `main` (PLAYTEST.md, T-17). A new game shows the present start better than the older save. Copy the save first.
2. After that, choose the next version with David. Nobody has `NeighbourhoodGenerator.cs` or the scene reserved now.
3. The partner continues with her first open task in TASKS.md.
4. After David's answers: the layout. Still open from the feedback: more events in and around the hotel, and more people in the street as days pass.
