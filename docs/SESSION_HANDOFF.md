# Session handoff

Rewrite this file at the end of every session. Keep it under one page and describe only the present.

**Updated:** 23 December 2026, evening Melbourne time, by Claude

## Where things stand
- **New, not yet run in Unity:** the approved batch "a clear first hour, ready for the phone" (AUTONOMOUS_PROGRESS.md, CHANGELOG.md). It needs Build Neighbourhood, all tests and checks by hand. Until then 5a514d5 stays the version to play. The points below describe 5a514d5.
- David authorised autonomous development without a deadline, phases 0 to 8. **AUTONOMOUS_PROGRESS.md is the checkpoint: phases, tests and how to continue.**
- Everything is on branch `claude/project-thread-fg436x`, pull request 1, unmerged.
- **5a514d5 with scene 7f6efd7 is the stable version to return to.** In Unity on David's Mac all 341 Edit Mode and 90 Play Mode tests pass, with no Console errors, and so do the checks by hand. It has all phases, 0 to 8: eight rooms, three stars, staff, decoration and the food stall. Known fault: two late reminders in the goal line can lose their last word (AUTONOMOUS_PROGRESS.md).
- **Load on a phone:** with the phone's render settings a complete hotel needs 333 draw batches in the Editor, and it was 636 before parts were joined (ARCHITECTURE.md). Only a phone can say if that is fast enough.
- Ads are only simulated.
- **Known and left alone:** a thin line between Kamar 3 and Kamar 1 while the walls are hidden. The sign of Kamar 4 goes on and off once in a full camera turn, and from the gate the signs of Kamar 3 and 4 stand some way from their doors.
- **A first-time game by simulated touch** in the Editor went well: never stuck, clean Console. Pinch zoom, pause, Main Baru, breakfast orders, refilling paper and delivering a towel work that way too. With the keyboard, answers in a conversation still need the mouse.
- **Limits of the arrow's test:** 20:9, the panels and a new game facing south were checked with its old shape, and the camera was turned in 12 steps. In one direction it overlaps the OK sign of a room but stays readable.
- **Pace** is simulated up to the third star and close to David's targets until Kamar 6, and faster after it (ECONOMY.md). The last game timed in Unity was before phase 1.
- **Helpers cost a little more than they bring in** and save the player work, on purpose (ECONOMY.md).
- **An e-wallet is left out on purpose,** see "Bank account" in ECONOMY.md.
- The project uses Unity 6000.3.31f1. Scene Fusion is on pull request 4 and isn't part of this branch.
- The partner's colours and dialogue are on pull requests 2 and 3, waiting for the updates in PARTNER_TASKS.md.

## Not tested
By hand: the longest goal line, the truck since parts are joined, and curtains in Kamar 8. A real phone, an Android build, performance.

## Risks
- David's Mac had about 11 GB of free disk space at last check. Android Build Support needs at least 7 GB.
- The save grows by about 1.3 KB per game day (ARCHITECTURE.md). Writing it hasn't been timed on a phone.
- The old 6.7 project "Simulator Game" is not the game project. Never open it in 6000.3.31f1.

## Next actions
1. Results of the long natural game on 5a514d5. Then test the new batch in Unity.
2. David plays the new version (T-17). PLAYTEST.md has a route of 30 minutes. It needs two saves from the long game, with four and with eight rooms.
3. A phone build. It needs about 20 GB free on the Mac, David's yes to installing Android support, a package name and a phone. Changing the product or company name moves the folder of the saved game, so copy the save. Performance is unknown until then.
4. After the third star there is nothing left to build. The next stage is David's choice.
5. BRIEF_AUDIT.md lists what remains of the brief.
