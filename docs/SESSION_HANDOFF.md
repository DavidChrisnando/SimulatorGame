# Session handoff

Rewrite this file at the end of every session. Keep it under one page and describe only the present.

**Updated:** 22 December 2026, 6:10 PM Melbourne, by Claude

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
- **Measured pace on ccdaf9d,** always using Lewati: breakfast 2.5 minutes, mattress 7.3, Kamar 2 at 19 (day 17). About 62 seconds per game day. Days 8 to 15 had too little to decide.
- d778add, not run in Unity yet: the finished sheet covers the whole bed, and a terrace canopy, celebrations and three kinds of streets give days 8 to 15 more to decide (ECONOMY.md).
- Written after that, not run in Unity: Kamar 2 in three paid steps, an arrow and hints for a new player, sign lamps that glow at night, and totals on the last level's page. 78 rule tests pass outside Unity.
- The project uses Unity 6000.3.31f1. Scene Fusion is on pull request 4 and isn't part of this branch.
- The partner's colours and dialogue are on pull requests 2 and 3, waiting for the updates in PARTNER_TASKS.md.

## Not tested
A real phone, an Android build, performance, pinch zoom.

## Risks
- David's Mac had about 11 GB of free disk space at last check. Android Build Support needs at least 7 GB.
- The save grows by about 1.3 KB per game day (ARCHITECTURE.md). Writing it hasn't been timed on a phone.
- The old 6.7 project "Simulator Game" is not the game project. Never open it in 6000.3.31f1.

## Next actions
1. Run d778add, then the newest commits, in Unity and correct what fails. Then only fixes and polish.
2. David playtests (T-17). Points to watch:
   - A new game gets one of three streets, and Pak RT gives a hint about it. Is the difference noticeable? Older saves keep the ordinary street.
   - Breakfast or mattress first: the simulated difference is only about 1% on two of the three streets. Does the choice still feel like it matters?
   - Do the arrow and hints help in the first five minutes, or are they too much?

## Questions for David
1. Paying off the land takes about 1,400 game days with two small rooms, roughly 25 hours of play. Keep that as the long goal, or change the price or the 20% share?
2. Kamar 2 comes after about 19 minutes when always using Lewati. Your target was 30. Does it feel right when you play?
