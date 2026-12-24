# Jelly’s progress and handoff

[Open the afternoon plan](README.md) · [Optional prop trial](higgsfield.md)

**Next action** — Start the first Blender preview with the thin and thick mattress. The playtest results are under [First play](#first-play).

Claude, read this first on return. Keep prior observations. Update the next action and add a dated entry each time. Only tick what happened. Mark missing tools or saves as pending and continue with an independent task.

## Session checklist

- [ ] Confirm art branch and preserve existing changes. Check available tools.
- [x] Identify the tested game and matching scene. Protect any local save.
- [x] Play the first ten minutes without hints. Record first impressions.
- [ ] Try cleaning, HP and an upgrade. Review later floors if available.
- [ ] Frame Kamar 1. Compare a thin and thick mattress at 640 px.
- [ ] Add a dirty state. Review the same view again after one change.
- [ ] Check dimensions, pivots, triangles and materials. Save previews here.
- [ ] Record whether the optional fan trial was useful, skipped or blocked.
- [ ] Write the handoff, review the diff and ask Jelly before pushing.

## First play

**Save:** there was no saved game on this Mac before the session, so nothing had to be restored.

**Tested:** 24 December 2026, a real play session on Jiliani's Mac, in the copy set up for it (version `6be5c07`, scene `Neighbourhood`, Unity 6000.3.31f1).

**Best moment:** cleaning takes only a few seconds.

**Most wanted upgrade:** another room, and making the room *superior*. DIRECTION.md already lists a Kamar Superior.

"In the code" is what Claude read in `6be5c07`. Nothing there was changed or reproduced in Unity. "Idea" is a suggestion for David to decide on, and every number in an idea is a guess.

### Bug: Sari's offer

**What happened:** the conversation started before Sari had arrived. After a tap on **Nanti dulu, ya**, the window stayed open.

**In the code:**
- **Talking to nobody:** from level 4, `CleanerSpot` lets the player talk at the broom and bucket at any hour. Sari's body is only there from 08.00 to 16.00 (`CleanerView`). At other times, the conversation opens without her. A comment says the "any hour" part is on purpose.
- **The window that stays, cause not confirmed:** the button should close the panel with the answers (`ChoicePanel.Choose`), and Claude found no reason in the code why it wouldn't. But a second box, titled **Sari** with the same offer, appears at the bottom of the screen as soon as the first one closes. It stays while the player stands near the broom corner (`CleanerSpot.InfoBody`), so it can look as if the window never closed.
- **The answer isn't remembered:** the talk button stays, and Sari comes back to wait every day.

**To check in Unity:** press **Nanti dulu, ya** with the mouse, before 08.00 and again while Sari is there. See which of the two boxes stays, and whether it goes away when the player walks off. The Play Mode test for Sari calls `panel.Choose` directly and only hires, so it never clicks this button.

**Idea:** open the conversation only when Sari is standing there. After a no, let Sari say goodbye and go home, and keep the offer in the phone app **Tim**.

### What Jiliani asked for

| # | Request | In the code | Idea |
|---|---|---|---|
| 1 | **Lewati** should be 2x speed instead of skipping everything | Normal time is 2 game minutes a second and Lewati is 60, so 30 times as fast | A 1x / 2x button. Keep the quick nights. Days would take longer than with Lewati, so the prices need a new check |
| 2 | Preview each name sign before choosing, such as a white board for the white option | The first tap on a colour places the sign and opens the business. Newer commit `d97f9e5` keeps the sign in view, but adds no preview | First tap shows that sign at the gate, and a **Pasang** button confirms. This also works on a phone, which has no pointer |
| 3 | The toilet is too close to the guest rooms | It stands in front of the terrace, between Kamar 1 and Kamar 3 | Move it to the side or back of the plot, with a short path |
| 4 | A separate room for laundry | The shelf, washing machine and basket stand outside, between Kamar 1 and 2 | A small **Ruang Cuci** with the machine, shelves and a drying line. It could start as a simple roof and become a room later |
| 5 | More to do for money at the start | About Rp1.000.000 is left after Kamar 1. Early extras are breakfast, the terrace, tips, and inviting up to 3 people a day. Sweeping pays nothing itself | See "Earning at the start" |
| 6 | More people on the street, and more who want a room, as days pass | Only one person walks past at a time, on day 1 and on day 50. Visitors grow with the rating and the stars, not with the days | More walkers with each new room and star, and more at weekends. Let interested people stop and look at the sign. Raise the number of guests only as rooms are added, or most are turned away |
| 7 | More rooms besides bedrooms, inspired by Kairosoft's *Hot Springs Story* | Only the food stall and reception so far. A karaoke room and souvenir shop are already in DIRECTION.md, section 15 | See "New rooms" |

### Earning at the start

Small jobs for the quiet minutes. They should be short, limited each day, and worth less than a guest, so the hotel stays the main income. In the simulation, one room earns about Rp118.000 a day (ECONOMY.md).

| Job | What the player does | Guess |
|---|---|---|
| **Es teh dan gorengan** | Sell from a small table at the gate to people walking past | Rp3.000 to Rp5.000 each |
| **Titip cuci** | Wash a neighbour's laundry with the sorting game that already exists | Rp10.000, once a day |
| **Bantu Bu Sri** | Carry an order from the warung to a neighbour | Rp5.000, twice a day |
| **Bank sampah** | Collect bottles in the yard and street, then sell them together | Rp5.000 a day |
| **Titip motor** | Look after a motorbike for a visitor | Rp3.000 each |

**Try first:** Es teh dan gorengan, because it also gives the extra people on the street a purpose.

### New rooms

*Hot Springs Story* mixes guest rooms with baths, shops and games, and [things placed close together can help each other](https://kairosoft.wiki.gg/wiki/Hot_Springs_Story). Its sequel has a [karaoke room, ping pong table, souvenir stand and massage chairs](https://kairosoft.fandom.com/wiki/Facilities_(Hot_Spring_Story_2)). We would borrow the idea of a lively mix, with our own layout, art and Indonesian details.

| Room | Indonesian touch | What it could do | When |
|---|---|---|---|
| **Shared bath and shower** | Kamar mandi with a bak and gayung, later a warm shower | Happier guests in rooms without a bathroom | Early |
| **Ping pong corner** | A table under a simple roof, where neighbours join in | Guests are less bored and give better reviews | Early |
| **Toko oleh-oleh** | Batik, keripik and key rings | Guests buy something when they leave | After the first star |
| **Living room** | TV, sofa, board games and free tea | Guests wait longer without complaining | After the first star |
| **Karaoke room** | Dangdut nights, and neighbours can rent it | Evening income, but noisy near bedrooms | After the second star |
| **Pijat and lulur** | A calm room with a massage bed | Higher spending from tired guests | After the second star |
| **Musala** | A small, clean prayer room | Comfort for guests, not income | Any time |
| **Warm pool with a garden** | Stones, frangipani and lamps | The big attraction of the modern hotel | Late game |

**Layout idea:** rooms that fit together help each other, such as the bath beside the massage room, or the souvenir shop beside the reception. Noisy rooms such as karaoke should stand away from bedrooms.

**Try first:** the ping pong corner. It is small and visible from the street.

### Decisions for David

1. Should 2x replace Lewati completely, or stand beside it?
2. Which early job and which new room should be tried first?
3. Is there space on the plot to move the toilet and add a laundry room now, or does that wait for more land?

## Room review

- Which bed looked more valuable without captions? Could I identify the mess? —
- One detail I changed and why, before and after —
- Jelly’s preferred version and what she would simplify —
- Preview filenames and source for each image (concept, Blender or Unity) —

| Asset | Dimensions in m and pivot | Triangles | Materials and texture size | Game slot or visibility | Checked where |
|---|---|---|---|---|---|
| Frame | | | | Shared | |
| Thin mattress | | | | oldMattress | |
| Thick mattress | | | | newMattress | |
| Mess | | | | mess | |
| Fan | | | | fan | |

## Fan comparison, optional

| Method | Model, prompt or source and rights | Credits | Creation and cleanup minutes | Triangles and materials | Readable at 640 px? |
|---|---|---|---|---|---|
| Blender | | | | | |
| Higgsfield if approved | | | | | |

Decision and reason, including any skipped trial —

## Handoff to David

- Date and branch —
- Files ready to review —
- Observed in Unity or on a real phone —
- Still unverified or blocked —
- One decision for David —
- First action next session —
