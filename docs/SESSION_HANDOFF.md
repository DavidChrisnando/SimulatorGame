# Session handoff

Rewrite this file at the end of every session. Keep it under one page and describe only the present.

**Updated:** 22 December 2026, 7:49 PM Melbourne, by Claude

## Autonomous session
David is away. Start 4:30 PM on 22 December, deadline 1:30 AM on 23 December, Melbourne time. Don't restart the count. At the deadline, stop new work and write one report. No merges, purchases, Unity changes or publishing.

## Where things stand
- Version 0.1 (T-13) is complete on branch `claude/project-thread-fg436x`, pull request 1, unmerged. At b2159ba all 29 automatic tests passed in Unity on David's Mac.
- At b8850f6, version 0.1 also passed a simulated play-through on the Mac. The screen problems it found are fixed in c0e4f62.
- **Version 0.1.1 is tested at 69ea072:** 50 automatic tests and a play-through on the Mac pass, starting from an old save, with a clean Console. It has the clock, transactions and receipts, towel, tip, review, midnight summary and phone. Text fits at 1920x1080 and 2400x1080.
- **Version 0.2 part 1 is tested at a27c5ff:** 65 automatic tests and the play-through pass: breakfast display, missed guests, comparing the first investments, and night light.
- **ccdaf9d is tested in Unity:** safer saving, sheets and soap with two suppliers, jasmine pots for land progress. All automatic tests and the play-through pass.
- **5e4ba7c is tested in Unity:** Seprai Rapi, an optional mini-game at the door of a dirty room, and "Ketuk lagi" before a button spends money. All 89 automatic tests and the hand checks pass. The scene is 1653d7f.
- **846dab6 is tested in Unity:** business levels 1 to 3, lighter saving and phone history, a milder evening light, and an empty breakfast table after 09.00. All 92 automatic tests and the hand checks pass. The scene is ba82d00.
- **Measured pace on 277db38,** always using Lewati, one game: breakfast 2.6 minutes, mattress 7.3, terrace 10.3, Kamar 2 finished at 17.7 (day 17). Details in ECONOMY.md.
- **bfee30b is tested in Unity:** the finished sheet covers the whole bed, a terrace canopy, celebrations, three kinds of streets, Kamar 2 in three paid steps, an arrow and hints for a new player, sign lamps that glow at night. All 100 automatic tests and the hand checks pass, except that the Lewati hint showed without its button. The scene is 8bfb4a5.
- **277db38 is the stable version to return to.** All 102 automatic tests pass in Unity. The Lewati hint shows only with its button, during the first guest's stay.
- **d502d25 is tested in Unity:** the shared toilet, which runs out of paper or gets dirty, and a rating that changes income (ECONOMY.md). All 117 automatic tests and the hand checks pass. The scene is a5ca71b. "Rating naik" on the screen was not seen.
- **a707f6b passes all 124 automatic tests in Unity,** scene 80c8a75: agreed prices on the room buttons, a visible TOILET sign, words and buttons for a phone screen, and Pesanan Sarapan, a second optional mini-game at the breakfast display. The hand checks found five problems, fixed in the next version.
- Not run in Unity yet: taps on a tray that already holds something, separate pieces on a tray, and door markers that keep clear of the words on signs. Also: a guest who pays after midnight stays one night instead of two and asks for no towel at night, nobody waits on the bench at night, and building stops the fast time. 104 rule tests pass outside Unity.
- Newest, not run in Unity yet: level 4 "Usaha Keluarga" and Sari, who cleans rooms for Rp15.000 a day (ECONOMY.md). 113 rule tests pass outside Unity.
- **Cash or wallet payment is left out on purpose.** With free instant transfers and one number, "Bisa dipakai", it only adds a tap. It becomes a real choice when a wallet has a cost or a benefit, such as a fee, a delay or guests who only pay by QR. The direction document unlocks it at level 3, together with a bank account and deposits.
- The project uses Unity 6000.3.31f1. Scene Fusion is on pull request 4 and isn't part of this branch.
- The partner's colours and dialogue are on pull requests 2 and 3, waiting for the updates in PARTNER_TASKS.md.

## Not tested
A real phone, an Android build, performance, pinch zoom.

## Risks
- David's Mac had about 11 GB of free disk space at last check. Android Build Support needs at least 7 GB.
- The save grows by about 1.3 KB per game day (ARCHITECTURE.md). Writing it hasn't been timed on a phone.
- The old 6.7 project "Simulator Game" is not the game project. Never open it in 6000.3.31f1.

## Next actions
1. Run Build Neighbourhood and the newest commit in Unity and correct what fails. Then only fixes and polish.
2. David playtests (T-17). PLAYTEST.md has the route, what to watch for and the open questions.
