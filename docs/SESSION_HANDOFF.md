# Session handoff

Rewrite this file at the end of every session. Keep it under one page and describe only the present.

**Updated:** 23 December 2026, evening Melbourne time, by Claude

## Where things stand
- David authorised autonomous development without a deadline, phases 0 to 8. **AUTONOMOUS_PROGRESS.md is the checkpoint: phases, tests and how to continue.**
- Everything is on branch `claude/project-thread-fg436x`, pull request 1, unmerged.
- **d023133 with scene 2ecf96f is the stable version to return to.** In Unity on David's Mac all 341 Edit Mode and 78 Play Mode tests pass, and so do the main checks by hand. It has all phases, 0 to 8. Its known faults are small: signs of rooms that cover each other in some places, and the sign at the future stairs loses letters.
- **Newer:** corrections of those signs, fewer shadows, parts that are joined when the game starts, and calmer room signs. AUTONOMOUS_PROGRESS.md says what of it has run in Unity.
- **Load on a phone:** with the phone's render settings a complete hotel needs 333 draw batches in the Editor, and it was 636 before parts were joined (ARCHITECTURE.md). Only a phone can say if that is fast enough.
- Ads are only simulated.
- **Known and left alone:** a thin line between Kamar 3 and Kamar 1 while the walls are hidden.
- **A first-time game by simulated touch** in the Editor went well: never stuck, clean Console. Pinch zoom, pause, Main Baru, breakfast orders, refilling paper and delivering a towel work that way too. With the keyboard, answers in a conversation still need the mouse.
- **Limits of the arrow's test:** 20:9, the panels and a new game facing south were checked with its old shape, and the camera was turned in 12 steps. In one direction it overlaps the OK sign of a room but stays readable.
- **Pace** is simulated up to the third star and close to David's targets until Kamar 6, and faster after it (ECONOMY.md). The last game timed in Unity was before phase 1.
- **Helpers cost a little more than they bring in** and save the player work, on purpose (ECONOMY.md).
- **An e-wallet is left out on purpose,** see "Bank account" in ECONOMY.md.
- The project uses Unity 6000.3.31f1. Scene Fusion is on pull request 4 and isn't part of this branch.
- The partner's colours and dialogue are on pull requests 2 and 3, waiting for the updates in PARTNER_TASKS.md.

## Not tested
The goal line with the main complaint and paint and curtains in Kamar 7 and 8, by hand. A real phone, an Android build, performance.

## Risks
- David's Mac had about 11 GB of free disk space at last check. Android Build Support needs at least 7 GB.
- The save grows by about 1.3 KB per game day (ARCHITECTURE.md). Writing it hasn't been timed on a phone.
- The old 6.7 project "Simulator Game" is not the game project. Never open it in 6000.3.31f1.

## Next actions
1. Finish the checks by hand of the joined parts and the room signs.
2. David plays the new version (T-17). PLAYTEST.md has the route and the questions.
3. A phone build, after David says yes to installing Android support. Performance is unknown until then.
4. After the third star there is nothing left to build. The next stage is David's choice.
5. BRIEF_AUDIT.md lists what remains of the brief.
