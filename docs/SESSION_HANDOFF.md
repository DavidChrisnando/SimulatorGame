# Session handoff

Rewrite this file at the end of every session. Keep it under one page and describe only the present.

**Updated:** 22 December 2026, 5:05 PM Melbourne, by Claude

## Autonomous session
David is away. Start 4:30 PM on 22 December, deadline 1:30 AM on 23 December, Melbourne time. Don't restart the count. At the deadline, stop new work and write one report. No merges, purchases, Unity changes or publishing.

## Where things stand
- Version 0.1 (T-13) is complete on branch `claude/project-thread-fg436x`, pull request 1, unmerged. At b2159ba all 29 automatic tests passed in Unity on David's Mac.
- At b8850f6, version 0.1 also passed a simulated play-through on the Mac. The screen problems it found are fixed in c0e4f62.
- **Version 0.1.1 is tested at 69ea072:** 50 automatic tests and a play-through on the Mac pass, starting from an old save, with a clean Console. It has the clock, transactions and receipts, towel, tip, review, midnight summary and phone. Text fits at 1920x1080 and 2400x1080.
- The commit after it fixes what the play-through noticed: money text over the phone, a safer Main Baru, room markers below the money strip, and light that follows the clock. Not run in Unity yet.
- Version 0.2 part 1 comes after that: breakfast display, missed guests and comparing the first investments. 55 rule tests pass outside Unity. Not run in Unity yet.
- The project uses Unity 6000.3.31f1. Scene Fusion is on pull request 4 and isn't part of this branch.
- The partner's colours and dialogue are on pull requests 2 and 3, waiting for the updates in PARTNER_TASKS.md.

## Not tested
A real phone, an Android build, performance, pinch zoom.

## Risks
- David's Mac had about 11 GB of free disk space at last check. Android Build Support needs at least 7 GB.
- The save file keeps every transaction and gets slower to write after very many guests. Not measured.
- The old 6.7 project "Simulator Game" is not the game project. Never open it in 6000.3.31f1.

## Next actions
1. Run the fixes and version 0.2 part 1 in Unity, and correct what fails.
2. Still to see in Unity: a tip, a late towel's review, two overnight guests at once, five or more days.
3. David playtests (T-17).
