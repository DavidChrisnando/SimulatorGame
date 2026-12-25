# Session handoff

Rewrite this file at the end of every session. Keep it under one page and describe only the present.

**Updated:** 26 December 2026, early morning Melbourne time, by Claude

## Where things stand
- **The stable version is `main` (f21bee8), with the game of 9cad1f8.** In Unity on David's Mac: Edit 429 of 429. Play 135 of 137, and the two failures were faults in the tests, which pass since 6981c24. There was no second full Play run. The hand checks found nothing that blocks playing, and there were no Console errors. It holds pull request 1 and Jiliani's 2, 3 and 5 to 16.
- Older stable versions, if one is needed: bd7de52 with scene f20cefc (419 and 122, all passed) and 42e6270 (387 and 99, all passed).
- **The newest version has not run in Unity.** It is on branch `claude/project-thread-fg436x` in a new draft pull request. It gives the last old screens Jiliani's style and repairs small overlaps on the main screen. Expected Edit 429 and Play 137, after Build Neighbourhood.
- David approved all of Jiliani's designs on 24 December. Her style is now on every screen except the simulated ad.
- Draw batches with the phone's settings, measured in the Editor: at 3b3f83e 402 with the third-star save and 513 with eight full rooms and guests.
- **A new model or picture needs a full .meta file from Unity.** One with only an id imports wrongly without any message.
- On 26 December David allowed merging into main and installing. Only a commit that has fully passed in Unity goes into main. Buying and publishing still need David's yes.
- Old saves keep their money, rooms and stars, and start without furniture.
- What became of each point that David and Jiliani raised is in FEEDBACK_24_DEC.md. Prices and what was only simulated are in ECONOMY.md.
- Ads are only simulated. An e-wallet is left out on purpose, see "Bank account" in ECONOMY.md.
- The project uses Unity 6000.3.31f1. Scene Fusion is on pull request 4 and isn't in `main`.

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
1. David plays the version on `main` (PLAYTEST.md). A new game shows the present start better than the older save. Copy the save first.
2. On the newest commit: Build Neighbourhood, save the scene, then Edit Mode and Play Mode tests.
3. After David's answers: the layout. Still open from the feedback: more events in and around the hotel, and more people in the street as days pass.
