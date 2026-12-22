# Audit of the brief "Simplify chores and expand the gameplay"

22 December 2026, by Claude. It compares David's brief and pictures with the game at 8e0c3de, and says what was chosen. The numbers live in ECONOMY.md and `Data/EconomyConfig`.

Since then its first two steps were built and tested in Unity: PROGRESS.md says at which version.

## Conclusion
Most of the brief fits on top of what works. Only one thing really changes: **work becomes a job with a time**, started with one tap, instead of a button to hold. Everything else can follow in small steps on that base. Nothing has to be thrown away, and old saved games keep working.

| The brief asks for | Already there | What happens |
|---|---|---|
| One tap, then wait next to it | Hold for 3 seconds | Built for rooms. The toilet still uses holding, and changes later |
| Any worker can finish the work | Sari, with her own fixed 30 minutes | Built: one table of times for her and the owner, and they can take over from each other |
| Four skills, 5 levels | Nothing | Built: "Keahlian" on the phone. Only Kebersihan is used, the others say "Belum dipakai" |
| Stock that limits work | Sheets, soap, toilet paper, two suppliers | Reused. One job takes one set, at its start |
| Simple optional mini-games | Seprai Rapi, breakfast orders | Both stay optional |
| Reviews, levels, reasons for missed guests | Yes | Reused |
| Fans, AC, faults, guests who ask for them | Better mattress. A fan stood in every room as decoration | The fan is now something to buy, some guests ask for it, and it can break. The fault is on the fan, because there is no AC yet |
| Cooking and laundry with a timer | Breakfast sells by itself, laundry doesn't exist | Later, one at a time |
| Bookings for later days, floors, stars, bank interest, sound | No | Later. Bookings and floors are large changes and need a talk with David first |

## Choices made, easy to change
1. **The seconds are at normal speed and move with the game clock,** so 8 seconds are 16 game minutes. Lewati waits while the owner works. Otherwise it would make the skills worthless.
2. **The phone may stay open.** The owner goes on working while the player looks at it. Walking away or pausing the game stops the work, and what is done stays done.
3. **Without a sheet and soap** cleaning takes 1.5 times as long, and the next review still loses a star. Before, it was 6 seconds instead of 3.
4. **Sari uses the same table,** so she starts at 16 game minutes for a room instead of 30, and she learns too. Her work starts at the door, after a walk of 5 to 16 game minutes. Her wage is unchanged.
5. **Shared work shares the experience.** Points that can't be divided go to the one who finishes. A room that isn't finished gives nothing yet.
6. **Seprai Rapi** finishes the room at once and teaches as much as normal cleaning. That is its benefit: a quick hand saves the waiting. "Selesai cepat" now needs Kebersihan level 5. Before, it came after three beds.
7. **8 seconds instead of 3** feels longer only next to the door. Simulated with one and two rooms, it costs no guest and no money. Over the first 17 rooms it adds about a minute, or 6% of the time to Kamar 2. That is a calculation, not a timed game.

## What the pictures ask for
Dark green panels, a coral action button, badges with icons above the doors, floor buttons, white cards with green progress bars, and icons next to words. That is art direction, so it is for David and the partner: T-25 and T-26 in TASKS.md. The pictures themselves stay out of the repository.
