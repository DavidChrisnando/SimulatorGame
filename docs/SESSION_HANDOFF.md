# Session handoff

Rewrite this file at the end of every session. Keep it under one page and describe only the present.

**Updated:** 24 December 2026, night Melbourne time, by Claude

## Where things stand
- **aab65c5 with scene 4bbb34b is the stable version.** In Unity on David's Mac 350 Edit Mode and 93 Play Mode tests pass, with a clean Console. It has phases 0 to 8 and the batch David approved on 23 December: the start on family land, icons above the doors, a calmer screen, a goal line with two choices, rounder prices, faster cleaning and settings for a phone. The remaining hand checks passed too; only the desk of the eight-room hotel wasn't looked at. David played it on 24 December up to day 7, without errors.
- **David asked to continue overnight** (24 December, 1:35 AM). The list and what is finished are in AUTONOMOUS_PROGRESS.md under "Tonight". Every step is one commit that is tested in Unity before it counts as done.
- **Written but not yet stable:** all six steps of that list. In Unity 019a99b with scene 127dbed passes 374 of 374 Edit Mode and 95 of 96 Play Mode tests, with a clean Console. The commit after it corrects the failing test's cause (news about a new app came before the guest's answer), makes new apps easier to see, moves automatic ordering to the first page of Belanja, and moves the volume button off the title. It still has to pass in Unity. The scene has to be rebuilt with Build Neighbourhood, or the phone gives errors.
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
- Android support needs 10.5 GB. The Mac had 9.8 GB free on 23 December.
- Changing the product or company name moves the folder of the saved game, so copy the save.
- The save grows by about 1.3 KB per game day.
- The old 6.7 project "Simulator Game" is not the game project. Never open it in 6000.3.31f1.

## Next actions
1. Run all tests in Unity on the newest commit (374 Edit Mode, 97 Play Mode) and correct what they find. No new features before David has played.
2. David plays the new version (T-17, PLAYTEST.md).
3. A phone build, once David has made space, said yes to Android support, and chosen a package name.
4. The next larger batch needs David's approval. The review has the proposals.
