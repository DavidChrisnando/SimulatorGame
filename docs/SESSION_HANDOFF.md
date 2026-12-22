# Session handoff

Rewrite this file at the end of every session. Keep it under one page and describe only the present.

**Updated:** 22 December 2026, 5:34 PM Melbourne, by Claude

## Autonomous session
David is away. Start 4:30 PM on 22 December, deadline 1:30 AM on 23 December, Melbourne time. Don't restart the count. At the deadline, stop new work and write one report. No merges, purchases, Unity changes or publishing.

## Where things stand
- Version 0.1 (T-13) is complete on branch `claude/project-thread-fg436x`, pull request 1, unmerged. At b2159ba all 29 automatic tests passed in Unity on David's Mac.
- At b8850f6, version 0.1 also passed a simulated play-through on the Mac. The screen problems it found are fixed in c0e4f62.
- **Version 0.1.1 is tested at 69ea072:** 50 automatic tests and a play-through on the Mac pass, starting from an old save, with a clean Console. It has the clock, transactions and receipts, towel, tip, review, midnight summary and phone. Text fits at 1920x1080 and 2400x1080.
- **Version 0.2 part 1 is tested at a27c5ff:** 65 automatic tests and the play-through pass: breakfast display, missed guests, comparing the first investments, and night light.
- **ccdaf9d passes all 86 automatic tests in Unity:** safer saving, sheets and soap with two suppliers, and jasmine pots for land progress. Play so far passes: an old save, no double breakfast sale, deliveries, text. Not played yet: cleaning without stock, several pots, Pak RT's text. The scene is 987e695.
- a464066 adds Seprai Rapi, an optional mini-game at the door of a dirty room. 5e4ba7c makes every purchase at a room or the display need a second press, "Ketuk lagi". 70 rule tests pass outside Unity. Not run in Unity yet.
- The commit after 5e4ba7c adds business levels 1 to 3, with the next target on the phone and a visible change on the sign. 71 rule tests pass outside Unity. Not run in Unity yet.
- The commit after the levels makes saving lighter and stops the phone from building the whole history for every page. ARCHITECTURE.md lists what only a real phone can answer.
- The project uses Unity 6000.3.31f1. Scene Fusion is on pull request 4 and isn't part of this branch.
- The partner's colours and dialogue are on pull requests 2 and 3, waiting for the updates in PARTNER_TASKS.md.

## Not tested
A real phone, an Android build, performance, pinch zoom.

## Risks
- David's Mac had about 11 GB of free disk space at last check. Android Build Support needs at least 7 GB.
- The save grows by about 1.3 KB per game day (ARCHITECTURE.md). Writing it hasn't been timed on a phone.
- The old 6.7 project "Simulator Game" is not the game project. Never open it in 6000.3.31f1.

## Next actions
1. Finish playing ccdaf9d, run the newest commit in Unity, and correct what fails.
2. Measure real minutes to Kamar 2 (target about 30), then decide on the pace.
3. David playtests (T-17).

## Questions for David
1. Paying off the land takes about 1,400 game days with two small rooms, roughly 25 hours of play at the measured 65 seconds a day. Keep that as the long goal, or change the price or the 20% share?
2. Kamar 2 comes on about day 17. Make it Rp700.000 for day 14? (ECONOMY.md)
