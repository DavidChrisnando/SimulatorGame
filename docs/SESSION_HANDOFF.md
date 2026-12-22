# Session handoff

Rewrite this file at the end of every session. Keep it under one page and describe only the present.

**Updated:** 22 December 2026, 9:07 PM Melbourne, by Claude

## Autonomous session
David is away. Start 4:30 PM on 22 December, deadline 1:30 AM on 23 December, Melbourne time. Don't restart the count. At the deadline, stop new work and write one report. No merges, purchases, Unity changes or publishing.

## Where things stand
- Everything is on branch `claude/project-thread-fg436x`, pull request 1, unmerged. PROGRESS.md lists what works and at which commit it was tested.
- **7f45fd0 is the stable version to return to.** Its scripts are 08d623b plus the scene Unity made from them. In Unity on David's Mac, all 132 automatic tests and the hand checks pass. Not seen by hand: how the OK sign's jump at the gate feels in motion.
- **Level 4 "Usaha Keluarga" and Sari** pass in Unity at 0a72b7d, scene f7b0e27: all 142 automatic tests, and the hand checks except for three small points.
- **Newest, not run in Unity yet:** fixes for those points (Sari turns around at once when another room needs her, a waiting guest goes before Sari at the table, no single word on a last line), and **guests who come back** and remember their last stay (ECONOMY.md). 119 rule tests pass outside Unity. This is the last new feature of this session.
- **Open:** in one hand test, a click on Lewati while Sari cleaned seemed to do nothing. The rules allow it. Perhaps it stopped within a second because a visitor was waiting for that room. A new test presses the real button.
- **Measured pace,** two games, always using Lewati: Kamar 2 was finished after 17.7 minutes (day 17) and about 22.5 (day 21). Details in ECONOMY.md. No price changes before David has played.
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
1. Run Build Neighbourhood and the newest commit in Unity, and correct what fails.
2. David playtests (T-17). PLAYTEST.md has the route, what to watch for and the open questions.
