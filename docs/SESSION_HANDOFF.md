# Session handoff

Rewrite this file at the end of every session. Keep it under one page and describe only the present.

**Updated:** 22 December 2026, 4:50 PM Melbourne, by Claude

## Autonomous session
David is away. Start 4:30 PM on 22 December, deadline 1:30 AM on 23 December, Melbourne time. Don't restart the count. At the deadline, stop new work and write one report. No merges, purchases, Unity changes or publishing.

## Where things stand
- Version 0.1 (T-13) is complete on branch `claude/project-thread-fg436x`, pull request 1, unmerged. At b2159ba all 29 automatic tests passed in Unity on David's Mac.
- Version 0.1.1 is written on the same branch: clock, transactions and receipts, towel, tip, review, midnight summary, phone. It compiles outside Unity and 41 rule tests pass there. **It has not run in Unity yet.** The scene must be built again first.
- The project uses Unity 6000.3.31f1. Scene Fusion is on pull request 4 and isn't part of this branch.
- The partner's colours and dialogue are on pull requests 2 and 3, waiting for the updates in PARTNER_TASKS.md.

## Not tested
A real phone, an Android build, performance, pinch zoom.

## Risks
- David's Mac had about 11 GB of free disk space at last check. Android Build Support needs at least 7 GB.
- The save file keeps every transaction and gets slower to write after very many guests. Not measured.
- The old 6.7 project "Simulator Game" is not the game project. Never open it in 6000.3.31f1.

## Next actions
1. Run version 0.1.1 in Unity and fix what fails.
2. Then one version 0.2 feature: choosing between the mattress, breakfast and the second room.
3. David playtests (T-17).
