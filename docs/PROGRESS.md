# Progress

Lists only what has been completed and verified. For what comes next, see TASKS.md.

**Current stage:** version 0.1, the first part of 0.2 and the partner's art are in `main`, and David can playtest them. The stable version is in SESSION_HANDOFF.md

## Completed
Reported by David on 22 December 2026:
- Unity Hub and Unity 6.7 LTS (6000.7.1f1) installed
- Unity project "Simulator Game" created, with the scene HotelMain
- Unity organisation created, and David's partner is a member
- KinematicSoup accounts and a Scene Fusion project created, and the partner accepted the invitation
- Scene Fusion 2.0.5 installed
- Basic cube and sphere test objects created

Verified by Claude on 22 December 2026:
- Claude Code controls Unity on David's Mac. In the 6.7 project it created, renamed, moved, scaled and removed a test cube.
- Unity 6000.3.31f1 is installed on David's Mac, with a clean project that opens and responds to Claude.
- The private GitHub repository `SimulatorGame` holds that project, these documents and the Git settings.
- Claude Code compiles C#, reads the Console, runs the automatic tests and plays the game in Unity on that Mac.

Live collaboration works for two people according to David, tested on 22 December 2026 with a workaround (B-01 in BUGS.md). It isn't in `main` yet, see T-02 and T-04 in TASKS.md.

## Playable features
Tested in Unity on David's Mac, with automatic tests and by playing. All of it is in `main`. Nothing has run on a phone yet.
| Feature | First tested at |
|---|---|
| Buying the plot with instalments, building Kamar 1, guests, bargaining, payment, cleaning, a better mattress, Kamar 2, saving and the title screen | b2159ba |
| Clock with Lewati, transactions and receipts, towels, tips, reviews, the summary at midnight and the phone | 69ea072 |
| Breakfast display, missed guests, comparing the first investments, day and night light | a27c5ff |
| Sheets and soap from two suppliers, jasmine pots for land progress, safer saving | ccdaf9d |
| Seprai Rapi, and a second press before spending money | 5e4ba7c |
| Business levels 1 to 3 | 846dab6 |
| Terrace canopy, celebrations, three kinds of streets, Kamar 2 in three paid steps, an arrow and hints for a new player | bfee30b |
| Shared toilet, and a rating that changes visitors and prices | d502d25 |
| Level 4 and Sari the cleaner | 0a72b7d, scene f7b0e27 |
| Guests who come back and remember their last stay, and a mother who needs Kamar 1. Tried on edited saves where every guest came back. In normal play 7 of 16 guests had stayed before, too few to check the 35% setting | 71d4873 |
| Simulated touch in the Editor: joystick, camera, pinch zoom, phone, pause menu, Main Baru, Seprai Rapi, breakfast orders, refilling paper and delivering a towel | 71d4873 and c99556a |
| An arrow at the edge of the screen while a waiting guest or a new player's goal is out of view | 1e7e5f2, final shape at 8e0c3de |
| Cleaning with one tap as a job that takes time, skills (Keahlian) on the phone, and work shared between the owner and Sari | 6c326ad |
| Sari walks to a room before she cleans it | 540d344, scene 5df5c43 |
| A fan to buy, guests who ask for one, a fan that breaks, repairing it or calling a technician | 5bc57fc, scene 5df5c43, final texts at c0cce9a |
| David's feedback of 23 December: land bought outright, short conversations, the hotel's name, the wrap-up of the day, storage with laundry and suppliers, the new phone, the bank, simulated ads. Also Sari's priorities and the AC. FEEDBACK_23_DEC.md says what was chosen. Tapping behind the ad and the words without ingredients are only covered by automatic tests | 43574a9 |
| Pilah Cucian, Sambung Kabel, a solid wrap-up, the goal on the left | 7e17925 |
| Being a regular customer of a supplier, and the weekly tax | 6173f22, scene 1846ad4 |
| The first star as the goal after Kamar 2, important news that always shows, clearer goals and longer reading time in the first ten minutes | a20ebd8 |
| Kamar 3 in three steps on land that opens with the first star, with Sari cleaning it and old saves. Lewati stopping for the tax news. The mother choosing between Kamar 1 and 3, and furnishing Kamar 3, are not tried by hand | a553e2f, scene 539ed98 |
| Room numbers on the door signs, which stay out from under the goal and off each other at 16:9 | 8b66879, scene 18f1ca6 |
| The words about a paid tax always show. Two long games without mistakes in the money | 25aad29. The games ran on 8b66879 |
| David's feedback after playing: room prices, choosy guests, lengths of stay, reviews that open, livelier guests who mostly sleep, sweeping and inviting, the bed after cleaning, deliveries by vehicle, Pak RT going home. FEEDBACK_AFTER_PLAYING.md says what was chosen and what wasn't seen by hand | d0d6780, scene 0c7c0bd |
| One room booked by phone for the hajatan: accepting, declining, saving, a ready room and a dirty one. Vehicles that stop at the gate where the player sees them | 64cded7, scene 9e9583e |
| Bookings with 20% extra and their risk, deadlines in the goal line, quick beds, the land in the west with Kamar 4, and private bathrooms. Not seen by hand: a guest leaving Kamar 4 and coming back, the bathroom's price on a receipt | 3c18c65, scene ed9c5ed |
| Second floor with stairs, Kamar 5 and 6, second star, Dimas and Pak Joko, and troubles. Not seen by hand: Pak Joko repairing a fan, asking for quiet, a refund, and the water and WiFi troubles | 4b682e6, scene cf7c8eb |
| Decoration, Kamar 7 and 8, food stall, parking and third star. Not seen by hand: curtains in Kamar 8 | d023133, and again in 5a514d5 |
| Parts joined at the start for fewer drawings, and room signs that glide and follow the floor | 5a514d5, scene 7f6efd7 |
| Cooking breakfast before 09.00 with the Memasak skill. Not seen by hand: Lewati running through the 09.00 sale | f51713f |
| Pesanan Sarapan, and words and buttons sized for a phone | 08d623b |
| Sounds (played, but nobody has listened to them), staff who bring towels and sweep, the finance page, complaints of the week, phone apps that open step by step, automatic ordering | 6be5c07 |
| Carrying things by hand, the storage list in words, 1x and 2x, sign preview, Warung Bu Sri, the list of what is locked, furniture, the choice of owner, and the partner's rooms, people, phone, bathroom, breakfast displays and doorway. Also the modern room and Dimas' uniform from the second star, "Bantuan keluarga", and warmer light. Seen by hand in this version: the family's money, the modern room, seated guests, the lantern and the thanks for a towel | 9cad1f8. Its full test run was on 51ad921 |
