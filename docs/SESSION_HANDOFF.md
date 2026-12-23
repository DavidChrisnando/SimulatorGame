# Session handoff

Rewrite this file at the end of every session. Keep it under one page and describe only the present.

**Updated:** 24 December 2026, night Melbourne time, by Claude

## Where things stand
- **6be5c07 is the stable version** (code eaab815 with its scene). In Unity on David's Mac a full run passed 374 Edit Mode and 97 Play Mode tests, with a clean Console, and the checks by hand passed. It holds phases 0 to 8, the batch David approved on 23 December, and the six steps of the night of 24 December: sounds, staff who bring towels and sweep, the finance page, "Keluhan minggu ini", phone apps that open step by step, and automatic ordering. The list is in AUTONOMOUS_PROGRESS.md. The stable version before it is aab65c5 with scene 4bbb34b, which David played on 24 December up to day 7, without errors.
- **Newer, not run in Unity: one commit that changes only tests,** plus documents. The food stall test failed once in two full runs of 6be5c07 and then passed three times alone. The guess is that the Mac stuttered during the quick double tap in `Buy()`, so the test now gives those frames a fixed time. The Mac didn't pull or test it, because it is low on disk space. It needs no Build Neighbourhood.
- Everything is on branch `claude/project-thread-fg436x`, pull request 1, unmerged. Merging, installing Android support, buying and publishing still need David's yes.
- Old saves keep their money, rooms and stars (five were checked).
- **Pace:** ECONOMY.md starts with the present prices, the simulation and what was measured.
- **Load on a phone:** 333 draw batches in the Editor for a complete hotel, measured on 5a514d5. Only a phone can say if that is fast enough.
- Ads are only simulated. An e-wallet is left out on purpose, see "Bank account" in ECONOMY.md.
- The project uses Unity 6000.3.31f1. Scene Fusion is on pull request 4 and isn't part of this branch. The partner's colours and dialogue are on pull requests 2 and 3.

## Known and left alone
- While the player chooses a sign, the panel covers the owner (everything but the cap at 20:9). The sign itself is fully visible, which matters more there.
- From the far side of the street a goal of three lines can still touch the hotel's name.
- Two icons above doors can touch for a moment while the owner walks (about 1% of the pictures).
- A thin line between Kamar 3 and Kamar 1 while the walls are hidden.
- With the keyboard, answers in a conversation still need the mouse.

## Not tested
A real phone, an Android build, performance. How the sounds really sound to a person: they are calculated and only checked by numbers.

## Risks
- Android support needs 10.5 GB. The Mac had 4.3 GB free in the night of 24 December, so it needs space before more tests too.
- Changing the product or company name moves the folder of the saved game, so copy the save.
- The save grows by about 1.3 KB per game day.
- The old 6.7 project "Simulator Game" is not the game project. Never open it in 6000.3.31f1.

## Next actions
1. Free disk space on the Mac, then pull the newest commit and run the Play Mode tests once (97). No new features before David has played.
2. David plays the new version (T-17, PLAYTEST.md).
3. A phone build, once David has made space, said yes to Android support, and chosen a package name.
4. The next larger batch needs David's approval. The review has the proposals.
