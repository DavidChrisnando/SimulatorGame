# Session handoff

Rewrite this file at the end of every session. Keep it under one page and describe only the present.

**Updated:** 23 December 2026, 5:20 PM Melbourne, by Claude

## Where things stand
- Everything is on branch `claude/project-thread-fg436x`, pull request 1, unmerged. PROGRESS.md lists what works and at which commit it was tested.
- **64cded7 is the stable version to return to.** In Unity on David's Mac all 259 Edit Mode and 64 Play Mode tests pass, and so do the checks by hand, with the hajatan booking and the deliveries.
- **Newer and not checked in Unity yet:** vehicles stay 3 seconds at the gate, a booked guest without a room stands beside the gate, and the word Dipesan on a room's sign is larger. No Build Neighbourhood needed.
- **David played and gave new feedback at 1:01 PM.** All of it is built, with the two additions from 2:30 PM (sleeping guests, Pak RT). FEEDBACK_AFTER_PLAYING.md has the list, the choices and what wasn't seen by hand.
- Ads are only simulated.
- **Known and left alone:** a thin line between Kamar 3 and Kamar 1 while the walls are hidden, and the signs of Kamar 2 and 3 that each jump once near the gate.
- **A first-time game by simulated touch** in the Editor went well: never stuck, clean Console. Pinch zoom, pause, Main Baru, breakfast orders, refilling paper and delivering a towel work that way too. With the keyboard, answers in a conversation still need the mouse.
- **Limits of the arrow's test:** 20:9, the panels and a new game facing south were checked with its old shape, and the camera was turned in 12 steps. In one direction it overlaps the OK sign of a room but stays readable.
- **Pace,** measured in Unity on 92a9e1b in the busy street, always using Lewati and no ads: mattress after 3.5 minutes, terrace after 6.2, the money for the last step of Kamar 2 after about 12.8. A slower player in a quiet street finished Kamar 2 after 19.1 (7e17925). David's target was 30. Measured before the new feedback, so it needs measuring again. Details in ECONOMY.md.
- **Sari costs a fast player about 7% of the income** and brings no extra guests (ECONOMY.md).
- **An e-wallet is left out on purpose,** see "Bank account" in ECONOMY.md.
- The project uses Unity 6000.3.31f1. Scene Fusion is on pull request 4 and isn't part of this branch.
- The partner's colours and dialogue are on pull requests 2 and 3, waiting for the updates in PARTNER_TASKS.md.

## Not tested
A real phone, an Android build, performance.

## Risks
- David's Mac had about 11 GB of free disk space at last check. Android Build Support needs at least 7 GB.
- The save grows by about 1.3 KB per game day (ARCHITECTURE.md). Writing it hasn't been timed on a phone.
- The old 6.7 project "Simulator Game" is not the game project. Never open it in 6000.3.31f1.

## Next actions
1. Check the newest commit in Unity and correct what that finds.
2. The next feature waits for David's choice. The [review of the roadmap](https://github.com/DavidChrisnando/SimulatorGame/pull/1#issuecomment-7981996217) on pull request 1 recommends a first batch: booking premium and warning, reception deadline, earlier quick button for beds, then land and Kamar 4. It is simulated and nothing of it is built.
3. David plays the new version (T-17). PLAYTEST.md has the route and the questions.
4. The clearest gap: after Kamar 3 there is almost nothing to buy, and Rp2.400.000 to 2.900.000 lies unused.
5. Small: a guest at the reception waits without limit.
6. BRIEF_AUDIT.md lists what remains of the brief.
