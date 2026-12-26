# Session handoff

Rewrite this file at the end of every session. Keep it under one page and describe only the present.

**Updated:** 27 December 2026, morning Melbourne time, by Claude

**This week,** until about 2 January 2027, Jiliani and her Claude continue alone: [WEEK_HANDOVER.md](WEEK_HANDOVER.md). It also has the list for David's side on return.

## Where things stand
- **`main` holds the whole expansion (pull request 34), and its full test is still open.** David asked for it on 27 December, knowing that. New: phone with pictures, toilet inside the fence, the path behind the hotel with a garden, a clinic, solid vehicles, a simpler early look, daybed, tap, Sunday exercise, Friday singer, stories of the neighbours, music. Prices, star requirements and hotel size are the same.
- Seen in Unity on this version (scene 8cdbe73): it compiles, a second build changes 0, Play starts up to the title, no Console errors. **Edit and Play tests have not run on it.** Outside Unity 535 of 535 Edit tests passed.
- The version just before it, 997f18b, had Edit 535 of 535 and Play 248 of 253 in Unity, with good hand checks. The five failures and four small faults are repaired since, but the repairs are not confirmed in Unity.
- **The way back is 7c3e0bd in `main`** (game 33fe5f8), which passed everything: Edit 497, Play 169. Copy the save first.
- **Next run:** first OpeningTest, KampungLookTest, HouseLookTest, ClosedRoomsTest, GatheringLookTest, PathBehindTest and PhoneLookTest, then everything. Expected Edit 535, Play 254. By hand: "Cuci Tangan" just inside the door, Friday 20.00 at the TOILET sign, the word KLINIK after a hit, "Cerita tamu" without stories.
- Missing: night puddles are almost invisible at 20.00 and 21.00. Scene Fusion is on pull request 4.
- **David decided on 26 December:** Penginapan Melati with its simple room is the early game. Everything richer is an upgrade or furniture that the player chooses. The third star keeps needing the complete hotel. The list is in OPTIONAL_UPGRADES.md.
- On 26 December David allowed merging into `main` and installing. Normally only a commit that has passed in Unity goes into `main`; the expansion is David's exception. Buying and publishing still need David's yes.
- The modern room and Dimas' uniform can be chosen from the second star. The coordinator chose that, and David can still change it.
- With the phone's settings, measured in the Editor with eight full rooms: about 421 draw batches, and 154,000 triangles in rain. The proposed limit is 200,000 triangles.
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
- From the far side of the street a goal of three lines can still touch the hotel's name.
- Two icons above doors can touch for a moment while the owner walks (about 1% of the pictures).
- A thin line between Kamar 3 and Kamar 1 while the walls are hidden.
- With the keyboard, answers in a conversation still need the mouse.

## Not tested
Of the new things: how rain and vehicles run on a phone, the guest that Pak RT sends the next day, refusing him or "Sebentar, ya", Bu Sri's evening messages, a guest's story after tea, draw batches with one room, and quick taps.

Still open from before: A real phone, an Android build, performance. On the phone, look also for flicker on the paving. How the sounds really sound to a person. Whether the goal arrow is easy to see on the stone. A guest who walks to the shared toilet across the new yard. Furniture adds about 400 hidden objects to the scene with eight rooms, so check how long loading takes.

## Risks
- Android support needs 10.5 GB of free space on the Mac.
- Changing the product or company name moves the folder of the saved game, so copy the save.
- The save grows by about 1.3 KB per game day.
- The old 6.7 project "Simulator Game" is not the game project. Never open it in 6000.3.31f1.

## Next actions
1. David plays the version in `main` (PLAYTEST.md, T-17). A new game shows the present start better than the older save. Copy the save first.
2. Run the full test of `main` and repair what it finds. After that, choose the next version with David.
3. The partner continues with her first open task in TASKS.md.
4. After David's answers: the layout. Still open from the feedback: buying the land of the warung.
