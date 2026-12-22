# Session handoff

Rewrite this file at the end of every session. Keep it under one page and describe only the present.

**Updated:** 23 December 2026, 12:27 AM Melbourne, by Claude

## Autonomous session
David is away. Start 4:30 PM on 22 December, deadline 3:00 AM on 23 December, Melbourne time (David moved it from 1:30 AM). Don't restart the count. No new work after 2:15 AM. No merges, purchases, Unity installation changes or publishing.

## Where things stand
- Everything is on branch `claude/project-thread-fg436x`, pull request 1, unmerged. PROGRESS.md lists what works and at which commit it was tested.
- **5df5c43 is the stable version to return to.** In Unity on David's Mac all 191 automatic tests pass, and so do the hand checks. It adds the first two parts of David's new brief to 8e0c3de: cleaning with one tap, skills (Keahlian), a fan with guests who ask for it, a fault and a technician. 8e0c3de is the version from before the brief. BRIEF_AUDIT.md explains the choices.
- **After 5df5c43, not run in Unity yet:** the right word on the button while Sari walks, the progress of a half-done repair at the door, a check for damaged saves, and less memory use in every frame.
- **Not seen by hand in it:** the reviews after "Maaf, belum ada" and after the discount, Lewati stopping when a fan breaks, and a visitor waiting while Sari walks. The rule tests cover the reviews.
- **Known and harmless:** after loading while Sari walks, she already stands at the door while the text says she is coming.
- **Not seen in 8e0c3de:** whether guests come back as often as the 35% setting says (7 of 16 in normal play, too few to tell), the touch hint at 20:9, Pak RT's hints for the other two streets in their newest form, and how the OK sign's jump at the gate feels in motion.
- **A first-time game by simulated touch** in the Editor went well: never stuck, clean Console. Pinch zoom, pause, Main Baru, breakfast orders, refilling paper and delivering a towel work that way too. With the keyboard, answers in a conversation still need the mouse.
- **Limits of the arrow's test:** 20:9, the panels and a new game facing south were checked with its old shape, and the camera was turned in 12 steps. In one direction it overlaps the OK sign of a room but stays readable.
- **Measured pace,** three games on earlier versions, always using Lewati: Kamar 2 was finished after 17.7, about 22.5 and 24.5 minutes. Cleaning now takes 8 seconds instead of 3, which adds about 5 seconds to a day with one room. Details in ECONOMY.md. No price changes before David has played.
- **Sari costs a fast player about 7% of the income** and brings no extra guests (ECONOMY.md). The wage stays until David has played.
- **Cash or wallet payment is left out on purpose.** With free instant transfers and one number, "Bisa dipakai", it only adds a tap. It becomes a real choice when a wallet has a cost or a benefit, such as a fee, a delay or guests who only pay by QR. The direction document unlocks it at level 3, together with a bank account and deposits.
- The project uses Unity 6000.3.31f1. Scene Fusion is on pull request 4 and isn't part of this branch.
- The partner's colours and dialogue are on pull requests 2 and 3, waiting for the updates in PARTNER_TASKS.md.

## Not tested
A real phone, an Android build, performance.

## Risks
- David's Mac had about 11 GB of free disk space at last check. Android Build Support needs at least 7 GB.
- The save grows by about 1.3 KB per game day (ARCHITECTURE.md). Writing it hasn't been timed on a phone.
- The old 6.7 project "Simulator Game" is not the game project. Never open it in 6000.3.31f1.

## Next actions
1. David playtests (T-17). PLAYTEST.md has the route, what to watch for and the open questions.
2. The feedback decides what comes next. T-24 is a small idea that waits for it, and T-28 has the next parts of the brief.
