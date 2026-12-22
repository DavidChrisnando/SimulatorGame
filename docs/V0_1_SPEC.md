# Version 0.1 specification

The first playable version of the new direction David set on 22 December 2026: third person, starting from an empty plot. If an older document disagrees, this one wins. Prices and chances are in [ECONOMY.md](ECONOMY.md).

Sizes, speeds and times here are starting values to tune in Unity. Keep them in data assets, not in code.

## The first 20 minutes
1. **Main Baru.** The player stands on the street. Pak RT waits beside a "TANAH DIJUAL" sign.
2. **Talk to Pak RT.** One short exchange with three answers. All lead to the offer.
3. **Buy the plot in instalments.** A panel shows the price, the down payment, the instalments, the size and what fits on it. The player pays only the down payment. Rubbish clears away as the plot becomes the player's.
4. **Build Kamar 1.** About 4 seconds of scaffolding and dust. The bed, fan, reception table and sign are included.
5. **Buka Usaha.** The player uses the sign. The first guest comes a few seconds later.
6. **Serve the guest** at the table: choose an answer, choose a room, tap **Tagih**.
7. The guest walks to the room, stays about 25 seconds, comes out, says goodbye and leaves. The room is now dirty.
8. **Clean from outside the door.** The next guest comes once a room is ready.
9. Save for the better mattress, then for Kamar 2.

A goal line on screen always names the next step.

## Paying for the land
- The offer shows **Harga Tanah**, **Uang Muka** and **Cicilan** ("20% dari tiap pembayaran, tanpa bunga"). The button is **Bayar Uang Muka**. Amounts are in ECONOMY.md.
- After that, 20% of every room payment goes to the seller automatically. The guest still pays the full price. The screen shows it in full, such as `+Rp75.000`, then `Cicilan tanah -Rp15.000`.
- Talking to Pak RT after buying shows **Sisa Cicilan** and how much is already paid. The debt isn't always on screen.
- There are no due dates, penalties or extra payments in 0.1, and the land can't be lost. When the debt reaches zero, the instalments stop.

## Camera
| Setting | Start value |
|---|---|
| Type | Perspective, 40° field of view |
| Distance | 11 m, zoom from 7 to 22 m |
| Angle | Follows the zoom: 28° downwards at 7 m, 38° at 11 m, 55° at 22 m. Close up shows the building fronts, and far away reads like a map |
| Target | 1.2 m above the player's feet, 0.15 s smoothing |
| Direction | Starts looking north, so doors and signs face the screen |
| Rotation | Optional: drag on the right half of the screen. A small button turns it back north |

- **Obstruction:** hide the roof or wall that blocks the player, and keep its shadow. Don't push the camera closer, because that makes it jump.
- Use one small follow script. No extra camera package.
- **Mode Kelola waits for version 0.4.** With two rooms, zooming out shows everything.

## Player
- A visible owner, walking at 4 m/s, moving relative to the camera. A capsule with a head is fine until the partner's model exists.
- **Phone:** joystick on the left, action button on the right, two fingers to zoom. Tapping a room or person also works when the player is near.
- **Computer:** WASD, E to act, mouse wheel to zoom, right-drag to rotate.

## Rooms are managed from outside
- Each room has an action spot 1.5 m in front of its door. Standing there opens a small panel with the room's name, state, price and **only the actions possible now**.
- The player never goes inside. A blocker keeps them at the door.
- While the player stands on the terrace in front of the rooms, the roofs and front walls of the whole row hide, like a doll's house. The beds, fans and dirt become visible. This is also how a new mattress is shown off.
- Keep dividing walls thin and furniture low, so the view into each room stays clear.
- **Bersihkan:** hold for 3 seconds while a ring fills. **Ganti Kasur:** one tap, with the price shown.
- A marker floats above each door, with an icon as well as a colour:

| State | Colour | Text |
|---|---|---|
| Ready | Green | Tersedia |
| Reserved or occupied | Blue | Terisi |
| Dirty | Orange | Perlu Dibersihkan |
| Being built | Grey | Sedang Dibangun |

## Layout
In metres. X runs along the street, Z goes north. The camera looks north.

```
 z 15 ┌─────────┬─────────┬─────────┐
      │ Kamar 1 │ Kamar 2 │ (v0.2)  │      rooms 4 × 4, doors face south
 z 11 └──door───┴──door───┴─────────┘
  Warung        courtyard      table        Rumah
  Bu Sri                      (4.5, 6.5)    Pak RT
 z 4  ───────────── gate (0, 4) ─────────
 gapura ═══════════ street ═══════════ gapura
 x -20               x 0                 x 20
```

| Thing | Position |
|---|---|
| Street | X -20 to 20, Z -2.5 to 2.5, with a gapura and an invisible wall at each end |
| Plot | X -7 to 7, Z 4 to 15 |
| Kamar 1, Kamar 2 | X -6 to -2, and X -2 to 2. Z 11 to 15 |
| Space for a third room | X 2 to 6, left empty |
| Reception table | (4.5, 6.5). The guest stands south of it |
| Sign and gate | (0, 4) |
| Warung | X -16 to -10, Z 4 to 8. Scenery only |
| Pak RT's house | X 10 to 16, Z 4 to 10. Pak RT stands at (2, 3) |
| Player start | (0, 0) |
| Guests | Arrive from X 19 and leave the same way, walking at 2 m/s |

Keep everything taller than 2 m out of the area south of the street, from Z -14 to -3. It would block the camera.

Rooms have fixed places in 0.1. Free placement on a grid comes with version 0.4.

## Guest and dialogue
- One guest type, one guest at the table at a time, one per room. A new guest comes only when a room is ready, so nobody is turned away for lack of rooms.
- The first guest asks a simple question. Every answer leads to the normal price.
- Later, about 1 guest in 3 bargains. The player can **give a discount**, **keep the price** or **joke**. The results are in ECONOMY.md.
- Lines come from the partner's `docs/dialogue/prototype.md` once it is merged. Skip lines marked as fancy or unfinished hotel. Bargaining and Pak RT lines are new, and she writes the final versions. Until then use David's examples.
- Keep text in data assets with IDs.

## Screen
Landscape, inside the phone's safe area. Use our own colours, shapes and arrangement, not those of the reference game.

| Place | Content |
|---|---|
| Top left | Money |
| Top centre | Current goal |
| Top right | Rooms in use, such as `Kamar 1/2`, and a pause button |
| Bottom left | Joystick |
| Bottom right | One action button. Its word changes: Bicara, Beli, Bangun, Tagih, Bersihkan |

Panels cover at most a third of the screen. Money floats up from the table when a guest pays. Rating and clock come with 0.2, when they do something.

## Saving
- Versioned JSON on the device. Save after every payment, purchase, building, cleaning and checkout, and when the app goes to the background.
- Write to a temporary file first, then replace the old one, and keep one backup.
- Save: version, money, plot owned, remaining land debt, business open, each room's state and mattress, and which goals are done.
- On loading: a building in progress is finished. A guest who hasn't paid is gone, and a new one comes. A guest who has paid is placed in their room, and the stay starts again **without a second payment**. A guest who was leaving is gone and the room is dirty.
- The title screen has **Lanjutkan** and **Main Baru**. Main Baru asks before replacing a save.

## Reusing the first-person prototype
- **Keep:** money, Rupiah format, economy data, generator tools, guest walking and the test setup.
- **Change:** `HotelGame` needs a list of rooms, and steps for buying the plot with a down payment, building and opening. Each room payment also pays off part of the land. Checkout becomes automatic. The generator needs the new layout.
- **Replace:** the first-person camera and player control, and walking into the bedroom to clean.

## Accepted when
A person plays this on David's Mac without touching the Inspector:

1. Start a new game and walk along the street
2. Pay the down payment, build Kamar 1 and open
3. Receive a guest, choose an answer, assign the room. The guest pays Rp75.000, Rp15.000 of it goes to the land, and Pak RT shows Rp44.985.000 left
4. The guest stays and leaves, and the room is cleaned from outside
5. A second guest arrives
6. Buy the mattress, and the next guest pays the higher price
7. Build Kamar 2, and both rooms can be occupied together
8. Close the game and reopen it at each of these points: before opening, with a guest at the table, during a stay, with a dirty room. Nothing is lost or paid twice, and the land debt is the same as before

Then the same on an Android phone, when builds work (T-09).

**Not in 0.1:** due dates for the land, ratings, day and night, running costs, staff, supplies, laundry, repairs, decoration, Mode Kelola, free building, a working warung.

## Version 0.1.1: one stay that feels complete
From David's document of 22 December 2026. Where it differs from the text above, this section wins.

- **Clock.** The top left shows `Senin, Hari 1 · 08.00`. It starts at Buka Usaha. 1 real second is 2 game minutes. It stands still during conversations, the phone and pause.
- **Lewati.** Runs the time fast, and stops at a check-out, a new guest, a towel request or midnight.
- **Stays.** The first guest rests for 50 game minutes. Later guests stay until 07.00 to 10.00 the next morning. New guests arrive from 08.00 to 21.00.
- **Receipts.** Every stay gets a number such as HJ-00042. A receipt never changes afterwards, and a stay can't be charged twice.
- **Towel.** Some guests ask for one. The player brings it to the door. After the deadline it counts as late.
- **Review.** Exactly one per stay, from what really happened: the mattress, the towel and how long the guest waited to pay. The top right shows the average of the last 20.
- **Tip.** Rare, decided once at check-out and saved.
- **Midnight.** A short summary: change in money, income, instalments and purchases.
- **Phone (HP).** Only the history of money with receipts, and the reviews.

Accepted when a second guest stays overnight, asks for a towel, checks out and leaves a review, midnight shows the right sums, and closing the game at any point changes nothing.
