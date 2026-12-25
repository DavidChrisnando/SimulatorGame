# Session handoff

Rewrite this file at the end of every session. Keep it under one page and describe only the present.

**Updated:** 26 December 2026, early morning Melbourne time, by Claude

## Where things stand
- **The stable version is 77453d8 plus the corrected test 7ebb57e** (the code of fd905b3 with its scene). In Unity on David's Mac 400 of 400 Edit Mode tests pass. The full Play Mode run passed 100 of 101. The one failure was a test that stood in the wrong place. It is corrected and passes on its own, but there was no second full Play Mode run. Carrying, the sign preview, the main screen, 2x and hiring Sari also work by hand. Before it: 42e6270 (387 and 99, all passed), and 6be5c07.
- **53917a5 with scene 7071981 (Warung Bu Sri, the list of what is locked, furniture) passes in Unity:** Edit 416 of 416, Play 103 of 104, hand checks good, no Console errors. The one failure, PartsOfTheHotelAreJoinedToDrawLess, counted hidden furniture. The earlier run that hung was most likely caused by a test script on the Mac (not proven).
- **0f40dfb (Jiliani's room models, a girl or boy owner, rooms like Jiliani's Kamar 1) passes in Unity** with import settings that Unity wrote on the Mac: Edit 418 of 418, Play 121 of 122, hand checks good. The one failure was a button of 110 that must be 120.
- **bd7de52 with scene f20cefc passes in Unity:** Edit 419 of 419, Play 122 of 122. Two hand checks are open: long words on buttons at 20:9, and a guest walking past the chair.
- **3b3f83e (Jiliani's live game, faces, storage list) has not passed in Unity:** Edit 420 of 420, Play 124 of 128. The four failures were tests that measured something hidden or were too strict. One more fault was found while checking them: guests on the stools of the food stall stood up, and guests in rooms wore their backpack.
- **The newest commit has not run in Unity.** It repairs all of that and adds the modern room (pull request 10) and Dimas' uniform (13) from the second star, the one-time Rp950.000 for older saves with one room, and the team's first batch: warmer light, lamp light at Kamar 1, and rows that pop. Expected Edit 429 and Play 137, after Build Neighbourhood. The coordinator chose the star, and David can still change it.
- Commit `Room colours.mat` and its .meta together with the scene, or the models lose their colours on other laptops.
- David approved all of Jiliani's designs on 24 December. Still in the old look: title, name, evening recap and mini-games.
- Draw batches with the phone's settings, measured in the Editor: 429 with the third-star save (363 before the models), 543 with eight full rooms and guests (499 before). At 3b3f83e: 402 and 513.
- **A new model or picture needs a full .meta file from Unity.** One with only an id imports wrongly without any message.
- Everything is on branch `claude/project-thread-fg436x`, pull request 1, unmerged. On 26 December David allowed merging into main and installing. Only a commit that has fully passed in Unity goes into main. Buying and publishing still need David's yes.
- Old saves keep their money, rooms and stars, and start without furniture.
- What became of each point that David and Jiliani raised is in FEEDBACK_24_DEC.md. Prices and what was only simulated are in ECONOMY.md.
- Ads are only simulated. An e-wallet is left out on purpose, see "Bank account" in ECONOMY.md.
- The project uses Unity 6000.3.31f1. Scene Fusion is on pull request 4 and isn't part of this branch. The partner's work is on pull requests 2, 3 and 5 to 17.

## Waits for David
1. PLAN_LAYOUT.md: may the toilet and the laundry move between marked places, and does a move cost money?
2. Buying the land of the warung. It has no plan yet and comes after the second star.
3. For the phone: disk space, Android support, a package name and a phone.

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
2. On the newest commit: Build Neighbourhood, save the scene, then Edit Mode and Play Mode tests.
3. By hand: the owner's shoes, the chair in every room, and a guest asleep on each kind of bed.
4. After David's answers: the layout. Still open from the feedback: more events in and around the hotel, and more people in the street as days pass.
