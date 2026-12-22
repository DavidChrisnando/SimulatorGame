# Session handoff

Rewrite this file at the end of every session. Keep it under one page and describe only the present.

**Updated:** 23 December 2026, 2:00 AM Melbourne, by Claude

## Autonomous session
David is away. Start 4:30 PM on 22 December, deadline 3:00 AM on 23 December, Melbourne time (David moved it from 1:30 AM). Don't restart the count. No new work after 2:15 AM. No merges, purchases, Unity installation changes or publishing.

## Where things stand
- Everything is on branch `claude/project-thread-fg436x`, pull request 1, unmerged. PROGRESS.md lists what works and at which commit it was tested.
- **f51713f is the stable version to return to.** In Unity on David's Mac all 198 automatic tests pass, and so do the hand checks. Later commits only change documents. It has these parts of David's new brief: cleaning with one tap, skills (Keahlian), a fan with guests who ask for it, a fault and a technician, and cooking breakfast. 8e0c3de is the version from before the brief.
- **Not seen by hand:** level 2 being reached on its own, the action button changing from touch back to keys, Lewati running through the 09.00 breakfast sale (it stopped at 08.10, probably for a visitor, not checked), and Pesanan Sarapan in f51713f.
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
1. **David playtests (T-17).** PLAYTEST.md has the route, what to watch for and the open questions.
2. **Then one step: "Otomatis" and "Prioritaskan" for Sari.** It is the next part in the brief's order that needs no new kind of equipment. Change this if the playtest shows something more urgent.

What remains of the brief after that is listed in BRIEF_AUDIT.md.
