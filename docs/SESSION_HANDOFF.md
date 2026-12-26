# Session handoff

Rewrite this file at the end of every session. Keep it under one page and describe only the present.

**Updated:** 26 December 2026, evening Melbourne time, by Claude

## Where things stand
- **`main` holds the tested game** (8152dc9, pull request 28). New since the morning: a moving sun and lamps that light the street, a livelier street, sounds of the day, guests with stories that go on, small things to do in the evening, a village cat, and a clear message when a star is ready. Prices, star requirements and hotel size are the same.
- In Unity on David's Mac 491 of 491 Edit Mode tests passed. In the full Play Mode run 155 of 156 passed. The one failure was a fault of the test itself, and the repaired test passes alone. The full run wasn't repeated after that repair.
- The way back if something is wrong: 80308ad, the version before it, which passed everything.
- **Not in `main`:** the next version on pull request 26 (rain, people who walk with legs and arms, houses and vehicles, a busier street), which is being tested in Unity, and Scene Fusion on pull request 4. The rules for rain are already in the code of `main`, but nothing shows them.
- **David decided on 26 December:** Penginapan Melati with its simple room is the early game. Everything richer is an upgrade or furniture that the player chooses. The third star keeps needing the complete hotel. The list is in OPTIONAL_UPGRADES.md.
- On 26 December David allowed merging into `main` and installing. Only a commit that has passed in Unity goes into `main`. Buying and publishing still need David's yes.
- The modern room and Dimas' uniform can be chosen from the second star. The coordinator chose that, and David can still change it.
- Draw batches with the phone's settings, measured in the Editor: 347 with the third-star save, 416 with eight full rooms. Triangles with eight full rooms: about 118,000, below the proposed limit of 200,000. Both were measured before the yard and the new light and street.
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
- A pile of leaves nearby takes the button from the cat ("Sapu" instead of "Elus") and from a guest who wants to chat, until it is swept. The repair comes with the next version.
- From the far side of the street a goal of three lines can still touch the hotel's name.
- Two icons above doors can touch for a moment while the owner walks (about 1% of the pictures).
- A thin line between Kamar 3 and Kamar 1 while the walls are hidden.
- With the keyboard, answers in a conversation still need the mouse.

## Not tested
Of the new things: the guest that Pak RT sends the next day, refusing him or "Sebentar, ya", Bu Sri's evening messages, a guest's story after tea, draw batches with one room, and quick taps.

Still open from before: A real phone, an Android build, performance. On the phone, look also for flicker on the paving. How the sounds really sound to a person. Whether the goal arrow is easy to see on the stone. A guest who walks to the shared toilet across the new yard. Furniture adds about 400 hidden objects to the scene with eight rooms, so check how long loading takes.

## Risks
- Android support needs 10.5 GB of free space on the Mac.
- Changing the product or company name moves the folder of the saved game, so copy the save.
- The save grows by about 1.3 KB per game day.
- The old 6.7 project "Simulator Game" is not the game project. Never open it in 6000.3.31f1.

## Next actions
1. David plays the version in `main` (PLAYTEST.md, T-17). A new game shows the present start better than the older save. Copy the save first.
2. After that, choose the next version with David. Pull request 26 changes the scripts, `NeighbourhoodGenerator` and the scene, so nobody else edits those until it is merged.
3. The partner continues with her first open task in TASKS.md.
4. After David's answers: the layout. Still open from the feedback: more events in and around the hotel, and more people in the street as days pass.
