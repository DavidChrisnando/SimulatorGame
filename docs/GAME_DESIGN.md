# Game design

> The first-person prototype described here is replaced by [V0_1_SPEC.md](V0_1_SPEC.md). This page is being updated to the new direction.

**Working title:** Hotel Juragan – Dari Melati Jadi Bintang Lima (provisional)

The player takes over a rundown Indonesian penginapan with little money, old furniture and a poor reputation, and turns it into a five-star hotel. It is a casual, single-player, first-person management game with Indonesian comedy, for Indonesian teenagers and adults.

**The feeling to protect:** every visit leaves the hotel visibly cleaner, busier, nicer or more profitable.

## Core loop
1. A guest arrives, walks to reception and asks for a room.
2. The player checks availability, then accepts or rejects.
3. The player assigns a room and receives payment.
4. The guest walks to the room, stays, and may ask for something.
5. The guest checks out and the room becomes dirty.
6. The player cleans the room.
7. The guest leaves a rating.
8. The player handles income and costs, and buys upgrades.
9. Better facilities bring better guests, and the hotel grows.

## States
**Room:** Ready → Reserved → Occupied → Dirty → Ready

**Guest:** Arriving → Waiting at reception → Walking to room → Staying → Checking out → Gone. A rejected guest goes straight to Gone.

## First playable prototype
**Place:** one simple building with an entrance, a reception desk, and one bedroom with one bed and one working door.

**Player:** first-person movement and one "interact" action, using keyboard and mouse for testing and a joystick and touch on phones.

**Game:** one guest who books, pays, walks to the room, stays and checks out; a dirty room the player can clean; one upgrade to buy; a money display.

Placeholder shapes are fine. Prices are in ECONOMY.md.

**Finished when** a player completes the whole cycle, from arrival to buying the upgrade, without help from a developer.

## Backlog after the prototype
Listed by area, not priority. ROADMAP.md says when each area starts.

- **Hotel:** more rooms and categories, adjustable prices, occupancy, reputation, satisfaction, simulated online booking, daily and weekly reports
- **Housekeeping:** bedsheets, bathrooms, rubbish, supplies, towels, cleaning equipment, repairs
- **Guests:** personalities, budgets, special requests, complaints, reviews, angry guests, VIPs, families and groups
- **Staff:** receptionists, housekeepers, security, maintenance, salaries, shifts, efficiency
- **Expansion:** rooms, floors, AC, TV, Wi-Fi, water heater, furniture, parking, breakfast, laundry, restaurant, luxury facilities

## Humour and events
Comedy comes from situations Indonesian players recognise. It should be warm, never mocking of a region, religion or income level.

- A guest books for one and arrives with five.
- A guest asks for a discount right after getting one.
- The AC breaks in the middle of the night.
- The power goes out because nobody bought token listrik.
- A guest leaves one star because the Wi-Fi is slow.
- A guest wants Indomie at 2 AM.
- The hotel slippers disappear.
- Noises come from an empty room.
- A mysterious guest checks in at midnight.

Folklore-inspired supernatural events are optional and come later.

Indomie is a real brand. Before release, either get permission or use an invented brand.

## Originality
Juragan Kosan Kos Simulator 3D and Warung Life Simulator are references for scope, tone and market only. Don't copy their assets, maps, characters, dialogue, code or branding.
