# Jelly’s progress and handoff

[Open the afternoon plan](README.md) · [Optional prop trial](higgsfield.md)

**Next action** — David reviews the room and answers the question under [Handoff to David](#handoff-to-david). The playtest results are under [First play](#first-play).

Claude, read this first on return. Keep prior observations. Update the next action and add a dated entry each time. Only tick what happened. Mark missing tools or saves as pending and continue with an independent task.

## Session checklist

- [ ] Confirm art branch and preserve existing changes. Check available tools.
- [x] Identify the tested game and matching scene. Protect any local save.
- [x] Play the first ten minutes without hints. Record first impressions.
- [ ] Try cleaning, HP and an upgrade. Review later floors if available.
- [x] Frame Kamar 1. Compare a thin and thick mattress at 640 px.
- [x] Add a dirty state. Review the same view again after one change.
- [x] Check dimensions, pivots, triangles and materials in Blender. Save previews here.
- [x] Record whether the optional fan trial was useful, skipped or blocked.
- [x] Write the handoff, review the diff and ask Jelly before pushing.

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

- **Which bed looks more valuable:** Jiliani approved the pictures, but hasn't said yet whether the better bed is easy to spot at 640 px.
- **What changed:** the first version had a vent pattern and a calendar on the back wall. Jiliani asked for a window there instead, and then for a more modern one. It now has a slim dark frame, sliding glass and a white roller blind.
- **Approved version:** the third one, on 24 December 2026.
- **Pictures:** [01-starter.png](01-starter.png), [02-dirty.png](02-dirty.png) and [03-upgraded.png](03-upgraded.png). All three are Blender renders with the same light, from the game's camera: 11 m away, 38° down, field of view 40°. None is a Unity screenshot.

Colours are plain materials without textures, from the T-11 palette plus a few neutral tones. Sizes are width x length x height in metres. "Base centre" is the middle of the bottom.

| Asset | Size and pivot | Triangles | Materials | Game slot | Checked where |
|---|---|---|---|---|---|
| `Furniture_BedFrame_01` | 1.50 x 2.10 x 0.35, base centre | 364 | 2 | Shared | Blender |
| `Furniture_Mattress_Old` | 1.40 x 2.00 x 0.14, base centre | 1,020 | 2 | oldMattress | Blender |
| `Furniture_Pillow_Old`, `Furniture_Blanket_Old` | 0.62 x 0.38 x 0.10 and 0.62 x 0.34 x 0.06, base centre | 140 and 88 | 1 each | oldMattress | Blender |
| `Furniture_Mattress_New` | 1.50 x 2.10 x 0.30 with the green piping, 1.48 x 2.08 without, base centre | 284 | 2 | newMattress | Blender |
| `Furniture_Pillow_New`, `Furniture_Blanket_New` | 1.34 x 0.41 x 0.21 and 1.56 x 0.72 x 0.22, pivot at mattress height | 280 and 216 | 1 and 2 | newMattress | Blender |
| `Prop_Mess_Blanket`, `Prop_Mess_Litter` | 1.59 x 1.56 x 0.46, and spread over the floor. The litter's pivot is the middle of the room | 776 and 184 | 1 and 2 | mess | Blender |
| `Prop_Fan_01`, `Prop_Fan_Blades_01` | 0.75 x 0.48 x 1.48, base centre. The blades are separate, with their pivot in the middle, so they can spin | 460 and 176 | 2 and 1 | fan | Blender |
| `Furniture_Chair_Plastic_01` | 0.48 x 0.50 x 0.89, base centre | 216 | 1 | New, no slot yet | Blender |
| `Room_Window_01`, `Prop_RollerBlind_01` | 1.45 x 0.07 x 0.99 and 1.44 x 0.07 x 0.32 | 72 and 68 | 2 each | New, no slot yet | Blender |
| `Prop_Sandals_01` | 0.37 x 0.30 x 0.05, base centre | 136 | 2 | New, no slot yet | Blender |

The floor, walls, door, vents over the door, roof and terrace are in the file too, as separate objects. The mess fits on top of both mattresses, but is only shown on the old one.

## The modern room, a later upgrade

![The modern room](idea-modern-room.svg)

Jiliani's decision on 24 December 2026: this room is a **later upgrade**, for when the hotel has grown. The three approved pictures above stay the look of Kamar 1 for now.

`ArtSource/Rooms/Kamar_Modern.blend` has every piece as a separate object, and `kamar_modern.py` beside it builds the file again. The room has the same size as Kamar 1, and the bed, mattress, pillows, blanket, sandals and terrace stand in the same places. All pieces together have about 3,700 triangles, and none has more than 2 materials. Checked in Blender only, not in Unity.

| New asset | Size in metres and pivot | Triangles | Materials |
|---|---|---|---|
| `Modern_Floor`, `Modern_Walls` | 3.88 x 3.88 x 0.05 and 3.90 x 3.90 x 2.50, the middle of the room | 168 and 36 | 2 and 1 |
| `Modern_SlatWall`, `Modern_WallLight` | 1.76 x 0.05 x 1.62 and 1.76 x 0.05 x 0.04, base centre | 204 and 12 | 2 and 1 |
| `Modern_Window`, `Modern_Curtains` | 1.34 x 0.06 x 1.00 and 1.60 x 0.04 x 1.68, base centre | 72 and 276 | 2 each |
| `Furniture_BedFrame_Modern`, `Furniture_Headboard_Modern` | 1.60 x 2.16 x 0.35 and 1.60 x 0.10 x 0.66, base centre | 56 and 432 | 2 and 1 |
| `Furniture_Chair_Modern` | 0.63 x 0.59 x 0.84, base centre | 512 | 2 |
| `Furniture_Table_Modern`, `Prop_Lamp_Modern` | 0.36 x 0.35 x 0.44 and 0.21 x 0.20 x 0.36, base centre | 104 and 92 | 2 each |
| `Prop_Fan_Modern` | 0.32 x 0.32 x 0.96, base centre | 180 | 2 |
| `Prop_Plant_Modern` | 0.66 x 0.72 x 0.99, base centre | 368 | 2 |
| `Prop_Rug_Modern` | 1.44 x 1.44 x 0.02, base centre | 216 | 2 |

**For Unity:** the material `Lampu` (the lamp and the wall light) glows in Blender and needs an emission colour there. The curtain rod ends at 1.76 m and the AC starts at 1.75 m, so check that they don't touch. There is no front wall, door or roof for this room yet; it can use the ones of Kamar 1.

## Fan comparison, optional

| Method | Model, prompt or source and rights | Credits | Creation and cleanup minutes | Triangles and materials | Readable at 640 px? |
|---|---|---|---|---|---|
| Blender | Made with the script `kamar_01.py`, no outside source | 0 | Not timed | 636, 2 materials | Yes, in Claude's view |
| Higgsfield | Skipped | 0 | | | |

**Decision:** skipped, because it may cost money and the Blender fan is good enough for now.

## Handoff to David

- **Date and branch:** 24 December 2026, `partner/art-01-kamar-1`.
- **Ready to review:** the three pictures above, `ArtSource/Rooms/Kamar_01.blend`, and `ArtSource/Rooms/kamar_01.py`, which builds the file and the pictures again.
- **Seen in Unity or on a phone:** nothing yet from this room.
- **Still to do:** the FBX export and the Unity check, because `Assets/_Game` isn't on `main` yet. In the game, the hidden roof may still shade the room, so the colours can look darker than in Blender.
- **The pillow:** each mattress here has its own pillow. The game now uses one shared pillow at a fixed height, which would sink into the thick mattress.
- **The window:** it fits under the AC, which starts at 1.75 m, but the wall in the game has no window yet.
- **One decision for David:** the newest build (`af9b88e`) added a spring bed with a green blanket. This thick mattress has one too, so the two upgrades may look alike. Which one should keep the green?
- **First action next session:** read David's answer, then prepare the FBX files.
