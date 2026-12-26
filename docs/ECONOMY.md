# Economy

All values are provisional. The start, up to Kamar 3, was timed in Unity, and everything after it is only simulated. David hasn't playtested them yet.

## Values since the batch "a clear first hour"
David approved this batch and asked for a rounder start and more relatable room prices (23 December 2026). **These replace every older price, start and cleaning time further down.** Simulated only, not yet played in Unity.

| Item | Before | Now |
|---|---|---|
| Starting cash | Rp51.150.000, of which Rp50.000.000 for the plot | **Rp5.000.000**. The land belongs to the family |
| Kamar 1, with toilet and reception desk | Rp850.000 | Rp4.000.000 |
| Kamar 2, three steps | Rp1.000.000 | 800.000 + 500.000 + 500.000 = Rp1.800.000 |
| Kamar 3, three steps | Rp1.800.000 | 3 x Rp700.000 = Rp2.100.000 |
| Kamar 4, three steps | Rp1.800.000 | 3 x Rp800.000 = Rp2.400.000 |
| Kamar 5 and 6, each | Rp2.000.000 | 1.200.000 + 1.400.000 = Rp2.600.000 |
| Kamar 7 and 8, each | Rp2.500.000 | 1.400.000 + 1.600.000 = Rp3.000.000 |
| Cleaning at levels 1 to 5 | 8 seconds at level 1 | 6, 5, 4, 3 and 2 seconds |

Small jobs for Bu Sri are new on 24 December: up to three orders a day from 16.00, Rp15.000 each and Rp20.000 after ten orders. Soap costs Rp3.000 and toilet paper Rp5.000 at the warung. In the simulation, with walks that are guesses, a player who takes three a day has Kamar 2 three to four game days earlier, but at most two minutes sooner. They fill the evening more than they speed up the game. Not played yet.

**Far orders,** from 27 December (village round 1): two of the three places are past the gateways and pay Rp5.000 more, so a day brings Rp50.000, or Rp65.000 after ten orders. David's limit for all side jobs together is Rp70.000 a day. The clock runs at half speed on the way there and past the gateways. Simulated from a new game to the first star, 60 games, walking times are guesses:
| Ordinary player | Jobs a day | Rooms a day | First star | Guests who waited too long |
|---|---|---|---|---|
| Before | Rp52.000 | Rp128.000 | day 13,4, 54 minutes | 0% |
| With far orders | Rp61.000 | Rp128.000 | day 12,8, 53 minutes | 0% |

**The garden,** from the first star (village round 2): two portions of food for breakfast every three days, for a mini-game of about 20 seconds. At the warung that food costs Rp15.000, so it is worth at most Rp5.000 a day, and it pays no money, so the limit of Rp70.000 stays. `gardenPortions` and `gardenDays` in EconomyConfig change it. The clinic is free. Not simulated or played.

Furniture is new too, and only calculated, not simulated or played:
| Piece | Price | Added to a night |
|---|---|---|
| Plant | Rp60.000 | Rp2.000 |
| Desk and stool | Rp120.000 | Rp3.000 |
| Wardrobe | Rp250.000 | Rp6.000 |
| TV, from the first star | Rp600.000 | Rp15.000 |
| Small fridge, from the first star | Rp800.000 | Rp18.000 |

That is 30 to 45 nights to earn a piece back, so a mattress, a fan or Kamar 2 stays the better first step.

Rp1.000.000 is left after Kamar 1. The land in the west and the steps of the second floor cost the same as before. A saved game keeps its money, rooms and stars. Only a game that hadn't bought the plot yet starts again with Rp5.000.000.

Middle value of 12 simulated games, in minutes. The walking and reading times are guesses.
| Reached | Follows the goal line | Picks one of the two choices |
|---|---|---|
| Kamar 2 | 34 | 34 |
| First star | 50 | 50 |
| Kamar 3 | 75 | 92 |
| Kamar 4 | 126 | 140 |
| Second star | 153 | 164 |
| Food stall | later | 172 |
| Third star | 375 | 329 |

- With Rp3.000.000 for Kamar 2 it took 45 to 54 minutes, because a night brings only Rp75.000. Prices closer to real building costs would need higher room rates too.
- **A ninth and tenth room do find guests** in a complete hotel. An older remark further down said they wouldn't. An eleventh and twelfth would need 3 to 4 more visitors a day.

### First timing with the new prices
A fast script in Unity on 77fac08: step 1 of Kamar 2 at 0.3 minutes, breakfast 2.5, step 2 at 9.1, and the money for step 3 at about 16.8 (day 12). So Kamar 2 comes at 17 to 18 minutes for the script, as with the old prices, against 34 simulated for an ordinary player. One room earned about Rp116.000 a day after costs.

**The first step is the dearest one** (since 24 December; before that all three cost Rp600.000). Same total for Kamar 2, 40 simulated games each. The longest wait is the longest time between two purchases up to Kamar 2.
| Steps (thousands) | Longest wait, ordinary player | Quick player | Kamar 2 finished |
|---|---|---|---|
| 600, 600, 600 (before) | 12,0 min | 7,2 min | 33,8 / 21,8 min |
| 500, 600, 700 | 12,5 | 7,7 | 33,8 / 21,4 |
| 700, 600, 500 | 10,8 | 6,7 | 33,9 / 21,7 |
| **800, 500, 500 (now)** | **10,3** | **6,4** | 33,2 / 20,8 |
| 900, 450, 450 | 11,3 | 7,1 | 33,3 / 20,9 |

A saved game keeps the steps it already paid for. With 800, 500, 500 the player buys the breakfast display and the terrace before the first step, so something new comes sooner. The gain is small: under 2 minutes less waiting.

### Proposal: Kamar 2 sooner (24 December, prices not changed)
On day 12, David had one room, 12 stays and Rp176.500, and the first step costs Rp800.000. 24 simulated games each, with a player who buys breakfast, mattress, terrace and fan first, doesn't invite or sweep, and also has 12 stays on day 12. "Job" is a small evening job of 20 seconds, once a day.

| Steps (thousands) | Job a day | First step | Kamar 2 finished |
|---|---|---|---|
| 800, 500, 500 (now) | none | day 8, 18 min | day 14, 32 min |
| 800, 500, 500 | Rp20.000 | day 6, 18 min | day 13, 33 min |
| 800, 500, 500 | Rp30.000 | day 6, 17 min | day 13, 32 min |
| 500, 600, 700 | none | day 5, 13 min | day 14, 32 min |
| 500, 600, 700 | Rp20.000 | day 5, 12 min | day 13, 33 min |
| 800, 300, 300 | none | day 8, 18 min | day 12, 27 min |

- **Evening jobs make the evening fuller, not the game faster.** They save about a day, and the player spends the time saved on the jobs. They would need much more than Rp30.000 a day to speed it up.
- **The order of the steps changes when the first walls stand, not when Kamar 2 is finished.** Only a lower total does that: Rp400.000 less saves about 5 minutes.

**David's saved game comes from the older start.** It had Rp50.000 left after Kamar 1, and a new game has Rp1.000.000. On day 12 it had bought the mattress (350.000), a fan (200.000) and the breakfast table (180.000), no step of Kamar 2, and 18 guests had left because the only room was taken.

A new game with today's prices, 24 simulated games each. The minute when Kamar 2 is finished is the same for 800/500/500, 600/600/600 and 500/600/700:

| What the player buys first | First step paid, with 800 / 600 / 500 | Kamar 2 finished |
|---|---|---|
| The room | 1 / 1 / 1 min | day 11, 23 min |
| Comfort, as David did: mattress, breakfast, fan | 10 / 7 / 5 min | day 12, 28 min |
| Comfort, terrace and AC | 24 / 22 / 20 min | day 17, 37 min |

The save as it is on day 12, with a one-time gift of the money the old start didn't give:

| Gift | First step paid after | Kamar 2 finished after |
|---|---|---|
| None | 5 days, 11 min | 14 days, 29 min |
| Rp350.000 | 3 days, 5 min | 10 days, 22 min |
| Rp650.000 | at once | 8 days, 18 min |
| **Rp950.000, the exact difference** | at once | 5 days, 12 min |

**Built on 26 December, after David's yes to good improvements:** Pak RT brings the Rp950.000 when such a game is opened. Only a game with Kamar 1 alone gets it, and only if at most Rp50.000 was left after building it. `familyHelp` in the EconomyConfig changes the amount, and 0 switches it off.

**Recommendation:** keep the prices of new games, because they already bring Kamar 2 after 23 to 28 minutes. Give a save from the older start with only one room Rp950.000 once, as "Bantuan keluarga" in the money history.

### With staff who sweep and bring towels, and automatic orders (24 December)
Simulated with the present prices, 12 games, a casual player who leaves these jobs to the staff:
| | Without the new help | With it |
|---|---|---|
| Kamar 2 / first star | 34 / 50 min | 34 / 50 min |
| Kamar 4 | 126 | 125 |
| Second star | 153 | 150 |
| Kamar 8 | 278 | 262 |
| Third star | 371 | 348 |
| Part of the time spent working | 62% | 52% |

So the first two hours stay the same and the end comes about 6% sooner. Staff still cost more than they bring in, with 4 basic rooms:
| Hired | Income a day | Work a day before | Work a day now |
|---|---|---|---|
| Sari | -Rp19.000 | -41 seconds | -86 seconds |
| Dimas | -Rp30.000 | -82 seconds | -113 seconds |
| All three | -Rp53.000 | -125 seconds | -178 seconds |

They save clearly more work for the same wage, about 3 of the 4,5 minutes a day with all three. **Worth watching in a playtest:** does it still feel like the player's own hotel? If not, a higher level for the towels is the easiest change.

### Measured with the old prices
One natural game in Unity on 5a514d5, played by a script without ads or test money, up to day 47 in 80 minutes. It skips time on most days, so a person is slower. No errors and no wrong sums.

| Rooms | Income a day | Food, drinks, supplies | Tax | Wages | Left each day |
|---|---|---|---|---|---|
| 1 | Rp118.000 | Rp9.000 | | | Rp109.000 |
| 2 | Rp250.000 | Rp34.000 | | Rp15.000 | Rp200.000 |
| 3 | Rp391.000 | Rp53.000 | Rp11.000 | Rp25.000 | Rp302.000 |
| 4 | Rp601.000 | Rp46.000 | Rp25.000 | Rp50.000 | Rp480.000 |

Averages of full days, without purchases. Kamar 2 at 17.7 minutes (day 12), first star 27.3 (20), Kamar 3 35.2 (25), western land 43.3 (30), Kamar 4 52.6 (35), second star 71.6 (43). The longest wait was 8 minutes, from Kamar 3 to the western land.

**A new room lowers the rating for a while.** Without the better mattress a guest gives 3 stars instead of 4. In 80 simulated games the average falls by 0,3 to 0,5 after a new room opens, and rises again once it has a mattress.

**Where to look for the rest:** the newest numbers are at the end, "Pace with phases 2 to 6", "Decoration" and "Kamar 7 and 8", with the whole game last. Older tables stay for comparison and say from which version they are.

## Room prices
| Room | Price per night |
|---|---|
| Kamar Sederhana (version 0.1) | Rp75.000 |
| Kamar Ekonomi | Rp125.000 |
| Kamar Standar | Rp200.000 |
| Kamar AC | Rp300.000 |
| Kamar Superior | Rp450.000 |
| Kamar Deluxe | Rp750.000 |
| Kamar Suite | Rp1.500.000 |
| Presidential Suite | Rp5.000.000 or more |

## Money rules
- Store money as whole rupiah in a 64-bit integer (`long`), never as a decimal number.
- Display it the Indonesian way, with dots: `Rp75.000`. Use one shared formatting function.
- Every change to the balance goes through one place and records a reason, so reports always add up.

## Values that must be configurable
These live in Unity data assets, not in code: room prices, starting cash, upgrade costs and effects, guest demand and budgets, length of stay, electricity, water, supplies, salaries, repairs, and rating effects.

## Formulas
- Occupancy = occupied room-nights ÷ available room-nights
- Daily revenue = sum of (occupied rooms × price) + extra services
- Daily profit = daily revenue − daily operating costs
- Profit margin = daily profit ÷ daily revenue
- Payback days for an upgrade = upgrade cost ÷ extra daily profit it brings
- Days to afford an upgrade = (upgrade cost − cash) ÷ daily profit

## Version 0.1 values
Provisional proposals from Claude, except the Rp75.000 room price, which David set.

| Value | Amount | Reason |
|---|---|---|
| Starting cash | Rp51.150.000 | Pays the whole plot and the first room, and leaves enough for a first purchase |
| First plot | Rp50.000.000 | A guess at a believable village price, not researched. Paid at once, because David found paying it off too hard at the start (23 December) |
| Kamar 1, with bed, fan, table and sign | Rp850.000 | Always affordable after the plot |
| Left when the business opens | Rp300.000 | The breakfast display is affordable straight away, the mattress after one guest |
| Better mattress, per room | Rp350.000 | Affordable after 1 guest |
| Room price with the mattress | Rp100.000 | Rp25.000 more per night, so it pays for itself in 14 nights |
| Kamar 2, with bed and fan | Rp1.000.000 | The first real savings goal |

**Everything a guest pays is the player's.** There is no debt and nothing is held back. A saved game from the time of the instalments loads with the land paid off, and its old instalments stay in the history. Simulated, 30 games of up to 40 days: breakfast on day 1, the mattress on day 3 and Kamar 2 on day 13. With Rp50.000 left instead of Rp300.000 those are days 1, 7 and 17.

**Tax comes later,** see "Weekly tax" below.

**Bargaining,** from the second guest on, 1 in 3 guests:
| Answer | Result |
|---|---|
| Give a discount | Guest stays and pays Rp10.000 less |
| Keep the price | 85% stay at the normal price, 15% leave |

**Check:** the player can't get stuck. The plot and Kamar 1 are the only things to pay for before opening, and together they cost less than the starting cash. After that there are no running costs, and guests keep coming. The land can't be taken back.

**Simulated pace,** assuming 3 minutes of setup and 63 seconds per guest. These times are guesses until measured in Unity.
| Path | Mattress | Kamar 2 |
|---|---|---|
| Mattress first | About minute 9 | About minute 23, after 18 to 19 guests |
| Straight to Kamar 2 | Not bought | About minute 21, after 16 to 17 guests |

Buying the mattress first takes about 2 minutes longer but leaves the player earning more. If a guest really takes 90 seconds, Kamar 2 comes at about minute 27 to 31, around David's 30-minute target. If it feels slow in Unity, lower the price of Kamar 2 first.

## Version 0.1.1 values
Claude's proposals, based on David's document of 22 December 2026.

| Value | Amount |
|---|---|
| Towel request | 6 in 10 guests, never the first. 30 to 150 minutes after paying and before 22.00. On time within 60 game minutes |
| Staff and towels | Dimas brings them from 08.00 to 20.00, Sari from 08.00 to 16.00 once her Kebersihan is level 3. They take 25 game minutes, so it is on time |
| Tip | 5% chance, 15% after a towel on time, none after a forgotten towel. 3 to 8% of the room payment, rounded to Rp500, at most Rp25.000 |
| Review | Starts at 3 stars, or 4 with the better mattress. Towel on time +1, late -1, never -2. More than 75 minutes from arriving to paying -1 |

The pace above was simulated before overnight stays. With Lewati a night takes about 16 real seconds, but it needs measuring again in Unity.

## Version 0.2: the first investment
Claude's proposals. The costs of the display and a portion come from David's document of 22 December 2026.

| Value | Amount |
|---|---|
| Guests looking for a room | 1 on weekdays, 2 at weekends, and a 40% chance of one more. The rating changes this (see "what the rating does"). They come between 10.00 and 20.00 |
| The first 2 guests | Come 8 minutes after a room is ready, so the start stays quick |
| Breakfast display | Rp180.000. Sells for Rp15.000 and pays Bu Sri Rp9.000, only for what is sold. At most 10 portions a day |
| Breakfast buyers | 1 to 4 neighbours, 2 more at weekends, plus everyone who slept here. Paying after midnight counts as that same night |

A guest is missed when every room is taken, when a free room is dirty, or when they leave over the price.

**Simulated,** with a careful player who serves and cleans at once. Extra money per week, averaged over 20 games with the same guests for each choice:
| Situation | Mattress | Breakfast | Kamar 2 |
|---|---|---|---|
| Normal numbers | Rp140.000 | Rp169.500 | Rp225.000 |
| Quiet street, one guest a day | **Rp140.000** | Rp61.500 | Rp0 |
| Busy mornings, one guest a day | Rp140.000 | **Rp334.200** | Rp0 |
| Three or more guests a day | Rp140.000 | Rp169.500 | **Rp420.000** |

With normal numbers the display pays for itself in about 1 week, the mattress in 2.5 weeks and Kamar 2 in 4.5 weeks. `InvestmentTests` repeats this simulation.

## Storage, laundry and suppliers
Claude's proposals after David's feedback of 23 December. From the second guest on, each cleaning takes one clean sheet and one soap. The hotel starts with 4 of each. **Sheets are no longer used up:** the old one goes into the basket and is washed.

| Laundry | |
|---|---|
| Loading the machine | One tap, then 6 seconds at Penatu level 1 (2 at level 5), 10 XP. One soap for each load |
| Pilah Cucian | Optional. Sorting four pieces starts the machine at once, also for 10 XP |
| The machine | Runs by itself for 30 game minutes, 15 seconds at normal speed. Lewati goes on meanwhile |
| One load | 4 sheets, or 8 with the big storage |
| Sari | Fills the machine at 16.00 before she goes home, if something is dirty |

| Supplier | Sheet | Soap | Paper | Breakfast ingredients | Drink | One order | Delivery |
|---|---|---|---|---|---|---|---|
| Kurir (Bu Sri) | Rp30.000 | Rp2.000 | Rp4.000 | Rp7.500 | Rp1.800 | 2 | 60 game minutes, motorbike |
| Ekspres (Grosir Ekspres) | Rp26.000 | Rp1.600 | Rp3.200 | Rp6.500 | Rp1.500 | 5, or 3 sheets | 180 game minutes, car |
| Standar (Grosir Pasar) | Rp22.000 | Rp1.200 | Rp2.500 | Rp5.500 | Rp1.200 | 10, or 4 sheets | The next morning at 10.00, truck |

- **At the gate:** the boxes wait until the owner presses **Ambil Barang**, or come in by themselves after 120 game minutes (`minutesToFetchBoxes`). So forgetting them only costs time.
- **Storage:** 15 of each item fit. The big storage costs Rp250.000 and holds 40, so a bulk order fits while some is left.
- **Food and drinks from the storage** make more profit: Rp9.500 instead of Rp6.000 for each cooked breakfast, and Rp3.800 instead of Rp3.000 for each drink. What is missing comes from Bu Sri as before, so running out costs nothing. The breakfast display comes with 5 portions of ingredients, so a first order of 10 still fits.
- **A stay now costs about Rp2.500** in soap, instead of Rp5.200 to Rp8.000. The work of washing takes the place of the money.
- **The player can't get stuck:** without a clean sheet or soap the room can still be cleaned, but it takes 1.5 times as long and the next review loses a star.

**Automatic ordering, from level 4.** A switch in the shop, off at the start. At 20.30 it orders one lot of each item that is below its limit: built rooms + 1 for sheets (with the dirty ones), rooms + 2 for soap, 2 rolls of toilet paper, and 10 portions of breakfast and 10 drinks once the hotel sells them. It takes the lowest price that still fits in the storage and leaves the wages of the next day in the wallet. These limits are chosen by calculation, not measured in play.

**Being a regular (langganan), from level 4.** The player may be a regular customer of one supplier. It is free, but the choice stays for a week. Before level 4 nothing changes, so the first lessons stay simple.

| Regular of | What it brings | Best for |
|---|---|---|
| Bu Sri (Kurir) | Deliveries in 20 minutes instead of 60, and Rp8.000 instead of Rp9.000 for each portion of breakfast she brings | Someone who doesn't cook, or often runs out. About Rp3.000 to Rp4.000 a day |
| Grosir Pasar (Standar) | 20% off everything, still the next morning | Someone who cooks and buys their own drinks. About Rp1.100 for each portion and Rp240 for each drink |

The amounts per day are estimates from 3 to 4 breakfasts a day, not measured. Later: sheets that wear out and prices that change. Not built.

## Pace after the feedback of 23 December
**Simulated** with 16c6f9e: 30 games per row, an attentive player who starts with Rp51.150.000, gives every discount, washes the sheets and orders what is missing. Middle value of the game day, with the range of most games in brackets. In Unity one day took about 62 seconds with Lewati, measured on an older version, so a day is roughly a minute.

| Order of buying | Breakfast | Mattress | Terrace | Kamar 2 | Kamar 2 with every ad |
|---|---|---|---|---|---|
| Breakfast, mattress, Kamar 2 | 1 | 4 (3-4) | | 13 (9-13) | 9 (7-9) |
| Breakfast, mattress, terrace, Kamar 2 | 1 | 4 (3-4) | 7 (5-8) | 15 (12-17) | 11 (8-12) |
| Mattress, Kamar 2 | | 1 | | 11 | 8 (7-8) |

- **Measured in Unity** on 92a9e1b, busy street, an efficient player without ads: mattress 3.5 minutes (day 3), terrace 6.2 (day 5), Kamar 2 steps 1 and 2 at 8.5 and 10.8, and the money for step 3 at about 12.8 (day 11, an estimate because the run stopped there).
- The first purchase now comes on day 1, and there is something new to buy every 3 to 4 days. Before, the mattress came on day 7 and Kamar 2 on day 17.
- Watching every ad brings Kamar 2 about 30% sooner. Cooking breakfast barely matters for the pace.
- **A slower player, measured in Unity** on 7e17925: quiet street, about 2.5 seconds' pause before every action, Lewati, no ads and no breakfast display before Kamar 2. Mattress 1.3 minutes (day 1), terrace 7.6 (day 5), the steps of Kamar 2 at 11.0, 14.7 and 18.9, finished at 19.1 (day 13). Daily profit was Rp84.000 to Rp129.000. The day matches the simulation.
- **Two long games, measured in Unity** on 8b66879, played by a script without ads or test money. Every sum was right:

| Street | Kamar 2 finished | First star | Kamar 3 finished | Played to |
|---|---|---|---|---|
| Quiet | 18.2 minutes (day 15) | 25.6 (day 19) | 37.3 (day 26) | Day 39 |
| Busy | 16.4 (day 12) | 22.6 (day 16) | about 32 (day 22) | Day 30 |

- **After Kamar 3 there was almost nothing to buy** in that version. Phases 2 to 8 filled that gap. At the end Rp2.400.000 to 2.900.000 lay unused.
- **Kamar 2 may now come too early** for David's target of 30 minutes. Its price is the simplest thing to change, after David has played. The tables further down are from before this change.

## Prices, stays and wishes
From the feedback after playing. None of it happens before the first guest has paid.

| Item | Value |
|---|---|
| Price of a room | Rp20.000 below to Rp50.000 above its usual price, in steps of Rp5.000 |
| What a guest accepts | A random amount from nothing to Rp30.000 above the usual price |
| Up to Rp10.000 above that | The guest asks for less. The usual price always works, keeping the price works 35% of the time |
| More than that | The guest leaves at once |
| Rp15.000 above or below the usual price | One star less or more |
| Average of all rooms Rp10.000 below or Rp20.000 above | 25 points more or less chance of an extra visitor each day |
| Rest of 3 hours | 35% of new guests before 18.00, for 60% of a night |
| Two or three nights | 15% of new guests, for 90% of the price of each night. Prices are rounded down to Rp5.000 |
| A wish | 20% of new guests from the fifth stay on: mattress, breakfast, or AC once a room has a fan |
| Insisting | 35% of those with a wish. They leave without it, and with a discount half of the time |
| Visitors | 2 on weekdays and 3 at weekends, before the other effects (was 1 and 2). Rests empty a room on the same day |
| Asking people in the street | 3 a day, from 08.00 to 20.00, while a room is ready. 50% say yes, and 85% once the yard is swept |

Asking people doesn't make a perfect player faster in the simulation (Kamar 2 stays around day 13), because the rooms fill anyway. It shortens the wait.

Simulated over 30 games of a perfect player at the usual prices: Kamar 2 on day 13, and on day 15 with the old number of visitors. More guests mostly give more to do, because a room is often full.

## The first star
The goal after Kamar 2, from the star checklist in David's brief. Numbers by Claude.
- **Needs:** a soft mattress and a fan or AC in both rooms, the breakfast table and the terrace, and an average of at least 4 in the latest reviews, counted from 5 reviews. The inspection is free and can't fail once all of that is there.
- **Reward:** a star before the name on the sign, and Rp10.000 more for every night (`starPriceExtra`). It stays, also when the rating drops later.
- **Simulated,** 30 games with an attentive player: 5 to 6 days after Kamar 2, on about day 19 or 20, or day 13 or 14 with every ad. The rating never held that player up, so it only matters for someone who neglects the guests.
- **Why this one:** the purchases, reviews and the sign already exist, so it gives them a purpose without new systems. Building upstairs is the bigger step after it, but that is a large change to discuss with David first.
- **It also opens the land for Kamar 3,** see below.
- **Left out:** the staff part of the brief's checklist. Sari costs a fast player money without bringing guests, so nobody should be forced to hire her. A missing requirement says where to buy it but doesn't open it.

## Kamar 3
The goal after the first star, on the empty land west of Kamar 1. Numbers by Claude.
- **Price:** three steps of Rp500.000, Rp600.000 and Rp700.000 (`thirdRoomStages`), together Rp1.800.000 against Rp1.000.000 for Kamar 2. The land itself is part of the star.
- **Simulated,** 30 games with an attentive player: finished about 6 days after the star, around day 26, or day 18 with every ad. A mattress and a fan follow a day later.
- **Worth it:** between day 40 and 60 the money grew by about Rp374.000 a day with Kamar 3 and Rp259.000 without, so the room with its mattress and fan pays itself back in about three weeks.
- It is also near the toilet, so a guest's mother likes it as much as Kamar 1. Sari needs 4 game minutes longer to walk there.
- **The star checklist still asks for two rooms,** because Kamar 3 only comes with that star.

## Land and Kamar 4
Approved by David on 23 December 2026. With three rooms open, a sign appears behind the fence west of Kamar 3.

| | |
|---|---|
| Land | Rp1.200.000, bought at that fence (`westLandCost`). Unlike the land for Kamar 3 it costs money, because that land was the reward of the first star |
| Kamar 4 | Rp1.800.000 in the steps 500.000, 600.000 and 700.000 (`moreRooms`) |
| Place | Far from the shared toilet, like Kamar 2, so a guest with their mother prefers Kamar 1 or 3 |
| Pace | Simulated: open after 71 minutes for a fast player and 113 for an unhurried one |

## The second star
Asked for in Buka Usaha on the phone, for free, like the first one. The list shows from Kamar 3 on.

| Needed | Reward |
|---|---|
| Four rooms, each open room with a fan or AC, two bathrooms, an average of 4,3 over the latest 10 reviews (David's conditions) | Rp10.000 more a night (`starPriceExtra`), one more traveller a day while the average is 4,0 or more, a red carpet and palms at the gate, and guests paid by their office |

About 30% of the guests then come from an office (`officeGuestChance`). They want an AC and a bathroom, and the office pays Rp30.000 extra for a stay in such a room (`officeExtra`). They only come while the average is 4,3 or more, so good care keeps paying. The numbers of the reward are Claude's.

## The second floor
Offered once four rooms are open. The average of the reviews has to be 4,0 or more until the work starts; after that it can always be finished.

| What | Price |
|---|---|
| Stronger building | Rp1.500.000 (`upstairsStages`) |
| Stairs and floor | Rp2.500.000 (`upstairsStages`) |
| Kamar 5 and Kamar 6, each | Rp2.000.000 in the steps 900.000 and 1.100.000 (`moreRooms`) |

These are David's prices. Sari needs 6 game minutes more for the stairs, and a mother with a child still wants a room near the toilet downstairs.

## Weekly tax
David wrote "maybe add tax at later game", so it is small and easy to turn off: set `taxPercent` in EconomyConfig to 0. Claude's proposal:
- 5% of what guests paid for rooms in the seven days before, rounded down to whole thousands. Food, drinks, tips and interest are free of it.
- The first one comes on a Monday, at least 14 days after Kamar 2 was finished. In the simulated pace that is around day 29 to 36. Pak RT tells about it a week before and again the day before. Older saves hear about it first too.
- It is paid every Monday at 10.00 and is a cost in that day's wrap-up.
- Someone with too little money pays only what is there and owes nothing afterwards. Money in the bank doesn't count, which is a small way around it.
- **Estimate:** two rooms that are nearly always full earn about Rp1.300.000 a week, so the tax is about Rp65.000, or Rp9.000 a day. That is about the wage of Sari for half a day.

## Rewarded ads
**Only simulated.** There is no ad service, account or internet use, and nothing is earned. `UI/AdScreen.cs` shows a page marked "IKLAN SIMULASI" for 5 seconds. Real ads need David's yes.

| Offer | Reward | Limit |
|---|---|---|
| In the wrap-up of the day | 50% of that day's profit, at most Rp100.000 | Once a day, only after a day with profit |
| In "Belanja" on the phone, while something is on the way | Every delivery and the laundry are finished now | 3 times a day |

- Closing the ad early gives nothing. The game never needs an ad, and never shows one without a tap.
- The bonus isn't counted as profit, so it can't grow from day to day.
- Left out: speeding up cleaning. It takes 8 seconds, less than most ads.
- `offersAds` in EconomyConfig turns all offers off, for example to compare the pace.
- For David: 50% makes a player who watches every ad about 1.5 times as fast until the limit. Is that the difference you want?

## Bank account
Opens at level 3, in the phone. Claude's proposal, not tested by David yet.
- One tap moves Rp100.000 in or out. The bank takes at most Rp2.000.000.
- At midnight it pays 1% on the money that stayed there the whole day, so at most Rp20.000. Money that was taken out during the day earns nothing for that day.
- The choice: save up for the next room and earn a little, or spend now and earn more. The limit keeps saving weaker than a good investment.
- Moving money isn't profit or cost. Interest is income in the wrap-up of the day.
- **E-wallet, not built:** QRIS would bring guests who only pay by phone, for a fee of about 1% and with the money arriving the next morning. Without such a benefit and cost it would only add a tap.

Bu Sri also sells toilet paper: 2 rolls for Rp8.000.

## Version 0.2: the shared toilet
Every hotel has one, free with Kamar 1. Sometimes the paper runs out or it gets dirty. The player holds the button at its door for 1 to 5 seconds. Without paper in stock they borrow some from the warung, which costs only time.

Nothing goes wrong before 6 paid stays. Then a problem comes 3 to 6 days after the last repair, only between 08.00 and 20.00 and only while a guest is staying. After 2 game hours it costs each guest who is there one star, once.

Simulated over 30 days, 60 games per row, on the three streets of new games:
| Days between problems | Problems in 30 days | First one | Rating if always fixed | Rating if never fixed | Income lost if never fixed |
|---|---|---|---|---|---|
| 1 to 3 | 11 | Day 7 | 4.3 | 3.3 | 4% |
| 2 to 4 | 7.5 | Day 8 | 4.3 | 3.3 | 4% |
| **3 to 6 (chosen)** | 5 | Day 10 | 4.2 | 3.3 | 3% |
| 4 to 8 | 4 | Day 11 | 4.3 | 3.3 | 3% |

An attentive player already does about 3.4 jobs a day: serving, cleaning and towels. The toilet adds about one job every 6 days, or 5% more work. More often would mostly be a chore. The income figures are from before the rating changed income more (next section). With it, never fixing the toilet but doing everything else well costs 4% in 30 days and 8% in 60.

## Version 0.2: what the rating does
The rating is the average of the last 10 reviews. Until there are 5 reviews it changes nothing.

| Rating | Effect |
|---|---|
| Below 3 | Only 1 visitor a day, plus celebrations. Every guest asks for Rp20.000 off instead of a third of them asking for Rp10.000. Without it, 30% leave |
| 3 to 3.4 | The usual visitors |
| 3.5 to 3.9 | One more visitor a day |
| 4 or more | Two more visitors a day |

The game says it once when the rating passes a limit, the reviews page always shows it, and a guest who bargains because of it says why.

Simulated, 90 games per row, on the three streets of new games. The player always gives the discount:
| Service | Rating | Income in 30 days | In 60 days |
|---|---|---|---|
| Good | 4.1 | Rp3.55 million | Rp8.61 million |
| Everything except the toilet | 3.2 | 4% less | 8% less |
| Never brings towels | 2.6 | 22% less | 27% less |
| No towels, toilet, sheets or soap | 1.4 | 18% less | 24% less |

The last row saves the cost of supplies, so it earns a little more than the one above it.

**Always repairable:** someone comes every day, and with the discount they always stay. After 20 days of neglect, good service brings the rating back to 3 in 7 days (at worst 8) and to 3.5 in 9. Even without a mattress, plain clean service gives 3 stars and ends the penalty. An average over 20 reviews needed 11 and 14 days, which felt too slow.

## Version 0.2: breakfast orders
From level 2, the player can match two orders on trays at the display. It is offered once a day, from midnight until 09.00, while someone who slept here is still in. It adds 10 percentage points to the chance of a tip from those guests, so the highest chance is 25%. Breakfast sells the same without it. Lewati never stops for it.

Simulated, 90 games: doing it every day adds about Rp16.000 of tips in 30 days, or 0.5% of the income. So nobody has to do it.

## Version 0.2: pace and land progress
**The garden:** after every 5 guests there is one more pot of jasmine at the front fence, up to 10 pots. It changes no prices.

**Guests who come back:** about a third of the people who come for a room are earlier guests, if someone gave 4 or 5 stars 5 to 30 days ago. They take the place of a new guest, never bargain, and remember one true thing. In the simulation this adds about 1% to the income. An unhappy guest simply doesn't return. With two rooms, about once every 8 days one of them brings their mother, who needs Kamar 1, next to the toilet:
| What the player does | Effect |
|---|---|
| Gives Kamar 1 | One star more |
| Cleans Kamar 1 first, if it is dirty | Takes time, then one star more |
| Gives Kamar 2 for Rp10.000 less | Nothing else changes |
| Gives Kamar 2 for the normal price | One star less |

**Business levels** count what already happened, never go down. The review score doesn't affect them.
| Level | Needs | Visible reward |
|---|---|---|
| 1 Kamar Pertama | Open the business | The business sign |
| 2 Mulai Dikenal | 3 finished stays | Gold frame on the sign |
| 3 Punya Langganan | 8 finished stays and 1 towel brought | Lamps on the sign |
| 4 Usaha Keluarga | 12 finished stays, and Kamar 2 or 20 breakfasts sold | Sari in the yard, who may be hired |

**What Sari takes over:** from level 2 of Kebersihan (3 rooms) she sweeps the yard when no room needs her, one pile every 10 game minutes from 08.20. From level 3 (10 rooms) she also brings towels. Her wage stays the same.

**Sari the cleaner** costs Rp15.000 for each day she works, taken once at 08.00. She works until 16.00 and follows the table of times under "Skills", plus one sheet and one soap as usual. Before that she walks: 16 game minutes from the gate, 11 from her corner and 5 from one room to the next. Without enough money she stays home, and nothing is owed. Hiring is optional, and the work can end on any day.

Simulated over 28 days from day 20, 12 games for each case. "Kept" is what is left each day after the land share, food and supplies:
| Rooms | The owner cleans | Sari cleans | Rooms she cleans each day |
|---|---|---|---|
| 1 | Rp94.000 | Rp80.000 | 1 |
| 2 | Rp153.000 | Rp138.000 | 2 |

She loses no guests, so she costs only her wage: 15% of the money with one room and 10% with two. In return the player doesn't walk to the rooms, and Lewati runs on after a check-out. One cleaning with the walk from the table and back took 7.4 to 7.7 seconds, measured in Unity when cleaning still took 3 seconds. The table above was measured with her earlier 30 game minutes. With 16 the result with two rooms is the same, simulated again.

**Simulated pace** with the 0.2 rules: 30 games of 30 days, with an attentive player who always gives the discount. Days are the middle value.
| Order of buying | Breakfast | Mattress | Kamar 2 |
|---|---|---|---|
| Breakfast, mattress, Kamar 2 | Day 2 | Day 7 | Day 17 |
| Breakfast, Kamar 2 | Day 2 | | Day 16 |
| Mattress, Kamar 2 | | Day 7 | Day 19 |

The tables above and below are from before 23 December, when 20% of each payment went to the land and only Rp50.000 was left at the opening. The game is faster now.

**Measured in Unity,** always using Lewati: about 62 seconds per game day. So Kamar 2 stays at Rp1.000.000. The latest game ran on 277db38, in the street with busy mornings, without test money:

| Bought | Minutes since Play | Game day |
|---|---|---|
| Breakfast display | 2.6 | 2 |
| Mattress | 7.3 | 7 |
| Terrace | 10.3 | 10 |
| Kamar 2: foundation, walls, finished | 12.5, 14.5, 17.7 | 12, 14, 17 |

It ended with a rating of 4,4, 2 jasmine pots and 37 missed guests, 2 to 6 a day before Kamar 2. This is one game on one street, without the toilet and the rating rules.

A second game ran on 7f45fd0, in the street with quiet mornings, also with Lewati and without test money. It bought the mattress first and never the breakfast display:
| Purchase | Minutes | Game day |
|---|---|---|
| Mattress | 5.0 | 5 |
| Terrace | 11.5 | 11 |
| Foundation of Kamar 2 | about 13.7 | 13 |
| Walls | about 18.4 | 17 |
| Kamar 2 finished | about 22.5 | 21 |

The last three are estimates, because the test player got stuck on a panel and about 165 seconds were taken off. It ended with a rating of 4,6 and 44 missed guests. It took about 5 minutes longer than the first game, but the street and the purchases both differed, so this doesn't show which one caused it. The longest wait was 6.5 minutes, from the mattress to the terrace. The street with many travellers was timed later, see below.

A third game ran on 8e0c3de, in the street with many travellers, always with Lewati and mattress first:
| Purchase | Minutes | Game day |
|---|---|---|
| Mattress | 7.4 | 7 |
| Terrace | 12.9 | 12 |
| Foundation of Kamar 2 | 15.9 | 15 |
| Walls | 20.1 | 19 |
| Roof | 24.3 | 23 |
| Kamar 2 finished | 24.5 | |

Most days had one guest, and 2 or 3 were missed. It is the slowest of the three, but each is one run, on another version and with another order of buying.

**Time spent cleaning** in that game, days 9 to 23 with one room: 3 seconds of holding for each cleaning, and 6 seconds on the three days that also had the toilet. So the new 8 seconds at level 1 add about 5 seconds to a game day at first.

**Measured in Unity** at c99556a, one run each from the same save: days 22 to 25, the street with quiet mornings, two rooms, the terrace, no breakfast display. The player was automatic, always used Lewati and cleaned at once.
| Four days | Without Sari | With Sari |
|---|---|---|
| Income | Rp830.000 | Rp813.500 |
| Wages | 0 | Rp60.000 |
| Change in money | +Rp586.000 | +Rp513.500 |
| Rooms Sari cleaned | 0 | 7 of about 8 |
| Missed guests | 5 | 5 |
| Real time | 362 s | 333 s |

Two guests happened to bargain in the run with Sari, which explains the lower income. So for a fast player her wage is about 7% of the income. She saves about 7 seconds in each game day and brings no extra guests. Per minute of real time, the money grew about 5% slower with her (Rp92.500 against Rp97.100), so an earlier calculation that she would be worth 20% more with two rooms was wrong for this player. A slow or busy player wasn't measured. In the same tests, 7 of 16 guests had stayed before. That is too few to check the 35% setting.

## Skills (Keahlian)
From David's brief of 22 December. Seconds are at normal speed, and one second is 2 game minutes. Every worker has these skills and starts at level 1.

| Level | Experience | Clean a room | Small repair | Normal repair | Large repair | Breakfast | Laundry |
|---|---|---|---|---|---|---|---|
| 1 | 0 | 8 | 10 | 20 | 30 | 8 | 6 |
| 2 | 30 | 7 | 9 | 17 | 26 | 7 | 5 |
| 3 | 100 | 6 | 7 | 14 | 21 | 6 | 4 |
| 4 | 250 | 4 | 6 | 11 | 17 | 4 | 3 |
| 5 | 500 | 3 | 4 | 8 | 12 | 3 | 2 |
| Experience for one | | 10 | 10 | 20 | 30 | 10 | 10 |

Cleaning, the normal repair (a broken fan) and breakfast exist in the game so far. The reasons for each choice are in [BRIEF_AUDIT.md](BRIEF_AUDIT.md).

## Fans
From the same brief. The numbers are Claude's proposals.

| | |
|---|---|
| Price | Rp200.000 for each room, once it has the better mattress |
| Effect | Rp10.000 more for every night. A guest who asked for a fan also gives one star more |
| Guests who ask | Half of the new guests who don't bargain, once a room has the better mattress. With the others that is about one in 3 days with one room, and two in 3 days with two |
| Without a fan | "Maaf, belum ada" costs one star, a discount of Rp10.000 costs none |
| A fan breaks | 4 to 9 days after the last repair, by day, while a guest is in the room. Never two at once |
| Repair | 20 seconds by the owner, or Rp25.000 for a technician who needs 60 game minutes |
| Too late | After 2 game hours the guest gives one star less |
| Broken and empty | The room can still be let, for the price without a fan |

Simulated over 28 days from day 20, 20 games for each case, both rooms with the better mattress. "Kept" is per day after all daily costs, without the price of the fan:
| | One room | Two rooms | Stars with two |
|---|---|---|---|
| No fan, "maaf" | Rp72.400 | Rp145.800 | 4,2 |
| No fan, discount | Rp70.000 | Rp140.600 | 4,6 |
| Fan, own repair | Rp80.400 | Rp161.800 | 4,7 |
| Fan, technician | Rp76.600 | Rp158.200 | 4,7 |

So a fan pays for itself in about 25 days, more slowly than Kamar 2. Until then it mostly buys better reviews. The electricity bill from the brief is left out, because nothing else costs electricity yet.

## AC
Claude's proposal. The AC takes the place of the fan and uses the same fault, never two at once in the hotel.

| | |
|---|---|
| Price | Rp600.000 for each room that has a fan that works |
| Effect | Rp30.000 more for every night, instead of the fan's Rp10.000. A guest who asked for a fan is just as happy |
| Repair | 30 seconds by the owner for 30 XP, or Rp50.000 for a technician who needs 90 game minutes |

In the same simulation, one room keeps Rp96.500 a day (fan: 80.400) and two keep Rp194.300 (161.800), with own repairs. So an AC pays for itself in about 37 days.

## Kamar mandi dalam
Approved by David on 23 December 2026.

| | |
|---|---|
| Price | Rp900.000 for each room that has a mattress and a fan or AC, from the first star (`roomExtras`) |
| Effect | Rp25.000 more for every night, one more star, and the room suits a guest with their mother |
| Shared toilet | A guest with their own bathroom never uses it, so its problems don't touch them |
| Wishes | From the first star, some guests ask for it like they ask for an AC. Without it: a discount, or a complaint |

It pays for itself in about 36 nights. A room that can get an AC or a bathroom opens a choice at its door, with the price and what each brings.

## Better beds
Part of the three hours of 24 December 2026. The prices are Claude's, simulated and not yet played.

| | Spring bed | Kamar modern (was Kasur VIP) |
|---|---|---|
| Price | Rp750.000 | Rp1.500.000, in place of the spring bed |
| Needs | The first star, a mattress and a fan or AC | The second star and a spring bed |
| Effect | Rp20.000 more a night, and 2 stars from the guest instead of 1 for the soft mattress | Rp35.000 more on top of that, the same 2 stars, and a tip 10 percentage points more often (`extraTipChanceForPremiumBed`) |

No star asks for them. The goal line names them only after everything else, so a player finds them at the door.

12 simulated games each, in minutes:
| | Without beds | With beds |
|---|---|---|
| Follows the goal line: Kamar 2 / first star / Kamar 4 / second star / Kamar 8 | 33 / 47 / 122 / 153 / 277 | the same |
| Third star | 370 | 389 |
| Everything bought | 380 | 427 |
| Always buys beds first: Kamar 4 / Kamar 8 / third star | 122 / 277 / 370 | 139 / 303 / 412 |
| Improves the rooms before building more: Kamar 8 / third star | 286 / 309 | 332 / 351 |

So the first five hours stay as they were, there are about 45 more minutes of things to save for near the end, and buying beds early is a real choice: more money later, but the next rooms come later.

## Carrying by hand
Asked for by David on 24 December 2026. `carriesByHand` in EconomyConfig turns it off. A towel costs nothing and isn't counted in the stock. A roll of paper leaves the stock when the owner takes it. The owner can hold three towels and rolls together, and any number of old sheets.

12 simulated games each, in minutes. The player follows the goal line:

| | By hand off | By hand on |
|---|---|---|
| Kamar 2 | 33 | 33 |
| First star | 47 | 51 |
| Kamar 4 | 122 | 129 |
| Second star | 150 | 156 |
| Kamar 8 | 263 | 271 |
| Third star | 372 | 381 |

With staff the third star moves from 359 to 362. A day with one room still takes about 2.5 minutes. The way to the storage is estimated, not measured in Unity.

## Cooking breakfast
Claude's proposal. The food in the display comes from Bu Sri at Rp9.000 a portion. Once a day, from midnight until the sale at 09.00, the owner can cook instead: one tap, 8 seconds at level 1, with ingredients from the storage. So a portion earns Rp9.500 instead of Rp6.000. With 3 to 4 buyers that is about Rp12.000 a day. Not cooking, or not being ready at 09.00, costs nothing. Lewati doesn't stop for it.

## Version 0.2: more to decide before Kamar 2
Between the mattress (day 7) and Kamar 2 (day 17) there was nothing to buy or decide. Claude's proposals:

| Value | Amount |
|---|---|
| Terrace canopy | Rp450.000, offered from level 2. Each day 5 to 9 neighbours drink there while waiting for their travel bus. A drink sells for Rp5.000 and costs Rp2.000. The money comes at 17.00 |
| Bench | One guest at a time waits up to 2 game hours for a dirty room, instead of leaving. This helps players who clean late, not careful ones |
| Booking for a hajatan | Every third celebration, so days 13 and 55. The usual price of the room plus 20%, rounded to Rp5.000, for one night (`bookingExtraPercent`). In a cheaper room the guest pays that room's price and the same extra, in a better one no more than promised. With only Kamar 1 it takes the place of someone who might have come before 14.00. Simulated, it brings Rp13.000 to 22.000 more than an ordinary day at normal demand; without the 20% it brought nothing |
| Celebration | Day 13, then every 14 days. Pak RT announces it 3 days before. 2 more visitors and 12 more drinks |
| Street | Each new game gets one of three. Pak RT hints at it, and the phone's comparison shows it. Older saves keep the ordinary street |

**Simulated:** 30 games per row with an attentive player. "Earned" is the money made by day 45, before buying any of these. B is breakfast, M mattress, C canopy and 2 Kamar 2.
| Street | B M 2 | M B 2 | B M C 2 | B M 2 C |
|---|---|---|---|---|
| Ordinary | 5.94 million, Kamar 2 on day 17 | 5.74 | **6.63**, canopy day 11, Kamar 2 day 20 | 6.55 |
| Quiet mornings | 4.88 | **4.92** | 5.45 | 5.41 |
| Busy mornings | **6.83** | 6.48 | **7.60** | 7.50 |
| Many travellers | 4.89 | **4.93** | 4.88 | **5.10** |

- Breakfast first is best on busy and ordinary streets. The mattress first is slightly better where few people want breakfast, but the difference is only about 1%.
- The canopy comes before Kamar 2 on three streets. With many travellers, Kamar 2 comes first.
- Kamar 2 as the very first purchase never wins, because saving Rp1.000.000 without anything else takes until day 18.
- With the canopy, Kamar 2 comes about 3 days later. More visitors now also show why Kamar 2 is needed: almost every day in days 8 to 15 has a missed guest, where 3 to 4 of those 8 days had none.

**Kamar 2 in three paid steps,** still Rp1.000.000 in all: foundation Rp300.000, walls Rp350.000, roof and furniture Rp350.000. Each one leaves something on the plot, and the player can wait as long as they like in between. Guests come after the last one. Simulated on the ordinary street, in the best order, there is now something to buy on days 2, 8, 11, 13, 17 and 20. Before, it was days 2, 8 and 17. Paying in steps doesn't delay the finished room.

## Still to decide
| Value | Needed by |
|---|---|
| Price of Kamar 2, if it comes too early | After David's playtest |
| Keep the weekly tax | After David's playtest |
| What the money is for after the third star | The next stage |

## Balance simulation
Runs without opening a scene, and simulates many in-game days from a fixed random seed. It reports expected daily revenue, margin, occupancy, upgrade affordability and time to each tier.

It should flag these problems:
- Early game: a careful player goes broke, or can afford nothing for a long time
- Mid game: one upgrade is always the best choice
- Late game: cash piles up with nothing worth buying

David sets the target ranges before version 0.2 balancing starts.

## Monetisation
Free to play. Added only after players enjoy the core loop.

- **Candidates:** rewarded ads, remove-ads purchase, cosmetic themes and furniture, decoration packs, extra hotel locations, optional convenience upgrades
- **Limits:** no forced ads during play, and progress never requires payment
- **Track later:** daily active users, retention, session length, tutorial completion, upgrade progress, ad engagement, revenue per player, crash rate

## Helpers and troubles (phase 6)
The wages were checked in "Pace with phases 2 to 6" below. The numbers are `helpers` and `troubles` in EconomyConfig.

| What | Cost | What it does |
|---|---|---|
| Dimas, receptionist, from 4 rooms | Rp25.000 a day | Serves whoever still waits after 35 minutes, 08.00 to 20.00. Always gives the friendly answer, so a player who serves guests earns a little more. Also buys electricity and asks noisy guests for quiet |
| Pak Joko, technician, from 3 rooms | Rp10.000 a day | Repairs fans, ACs, the water pump and the WiFi without a fee for each visit |
| Token listrik | Rp30.000 | Every 3 to 6 days there is one trouble, chosen from four |
| Tangki air | Rp25.000 | Not needed with Pak Joko |
| Ganti rugi for noise | Rp15.000 | Instead of asking for quiet (works 65% of the time, always after a chat) or another room (free, but the old one has to be cleaned) |

Guests mind a trouble after 90 minutes, for one star. It passes by itself after 10 hours, so it can't end the game.

## Pace with phases 2 to 6 (simulated)
Simulated on 6ebfe14 with the real rules, 24 games for the pace and 12 for the other tables, without ads. The seconds for walking, talking and making a bed are guesses, so timing a real game matters more. "Quick" always skips waiting at once, "casual" reads and walks slower. Minutes of play, the middle game:

| Reached | Quick | Casual | David's casual target |
|---|---|---|---|
| Mattress | 5 | 8 | 8 |
| Kamar 2 | 21 | 32 | 35 |
| First star | 31 | 48 | 50 |
| Kamar 3 | 43 | 69 | 71 |
| First private bathroom | 58 | 92 | 133 |
| Kamar 4 | 75 | 121 | 113 |
| Second star | 88 | 141 | 180 to 300 |
| Second floor | 107 | 175 | 174 |
| Kamar 5 | 117 | 193 | 192 |
| Kamar 6 | 131 | 218 | 216 |
| AC and bathroom in all six rooms | 168 | 278 | |

The pace is close to the targets, so no price changed. After about 4 hours 40 minutes a casual player has bought everything, and a hotel with six complete rooms earns about Rp1.100.000 a day. Decoration and phase 8 have to give that money a use.

| Rooms, all complete | Income a day | Stays a day | Turned away because full |
|---|---|---|---|
| 3 | Rp540.000 | 3,1 | 4,5 |
| 4 | Rp760.000 | 4,1 | 4,7 |
| 5 | Rp945.000 | 5,2 | 3,6 |
| 6 | Rp1.115.000 | 6,1 | 2,7 |

So two more rooms still find guests, but not many more than that without extra demand.

What the helpers do with 4 basic rooms (28 days, quick player; the income without them is Rp604.000 a day and 126 seconds of work):

| Hired | Income a day | Work a day |
|---|---|---|
| Sari | -Rp17.000 | -22 seconds |
| Dimas | -Rp26.000 | -33 seconds |
| Pak Joko | -Rp6.000 | no difference |
| All three | -Rp50.000 | -57 seconds |

Nobody earns back the wage in money, and that is on purpose: they buy time. With six rooms all three cost about 7% of the income, halve the work and shorten a day by 16%, so the hotel earns more for each minute of play. Pak Joko is mostly convenience, because repairs are rare. His wage is about what he saves on visits.

## Decoration (phase 7)
Seven fixed places, bought in the phone's page Hias from the first star on, the curtains from the second. Each has three styles that do the same, so the choice is only about taste. Another style later costs 25% of the price. The numbers are `decor` in EconomyConfig. The gain a day is simulated with 4 basic rooms (income Rp600.000 a day, 24 games, casual player), or calculated where it says so.

| Place | Cost | What it does | Gain a day |
|---|---|---|---|
| Taman depan | Rp300.000 | Every room Rp5.000 a night more | Rp21.000 |
| Bangku tunggu | Rp150.000 | Guests wait 30 minutes longer before the service is slow | Nothing for a quick player, a star now and then for others |
| Lampu halaman | Rp250.000 | Tip chance +30% | about Rp6.500 (calculated from Rp3.200 at +15%) |
| Cat tembok | Rp800.000 | Every room Rp10.000 a night more | Rp40.000 |
| Lantai teras | Rp400.000 | 4 more drinks a day | Rp12.000 |
| Papan di jalan | Rp350.000 | 3 more drinks a day, and a 30% chance of one more visitor | Rp9.000 (calculated) |
| Tirai tebal | Rp600.000 | No trouble with noise any more | No money, but fewer interruptions |
| Tempat parkir (phase 8, from the second star) | Rp1.200.000 | Every room Rp10.000 a night more | Rp58.000 with 6 complete rooms, Rp75.000 with 8 |

- More visitors alone are worth nothing while the hotel is full, so the roadside sign sells drinks as well.
- Garden and paint pay back in about 14 and 20 days with 4 rooms. Buying them right after the first star moves Kamar 3 from minute 69 to about 81 for a casual player, but Kamar 6 stays at about minute 216.
- The first seven cost Rp2.850.000 and add about 10 to 20 minutes to a complete hotel.

**Free looks:** seven more places in Hias cost nothing, earn nothing and can be taken away again. They came by themselves until 26 December 2026. No goal asks for them. The list is in OPTIONAL_UPGRADES.md.

## Kamar 7 and 8, the food stall and the third star (phase 8)
| What | Cost | Needs |
|---|---|---|
| Longer second floor | Rp3.000.000 | 6 rooms, second star |
| Kamar 7, Kamar 8 | Rp2.500.000 each, in two steps | The longer floor |
| Gerobak Makan, Warung Tenda, Rumah Makan | Rp1.500.000, Rp2.200.000, Rp3.200.000 | Second star, second star, third star, and the breakfast table and the terrace before them |

- **Food stall:** opens each evening by itself. A guest of the hotel eats there with a chance of 50, 70 or 90%, and 4, 8 or 14 others come (1 more or less, more on a celebration). A meal costs Rp25.000, of which Rp12.000 is for the food.
- **Third star:** 8 rooms, an AC and a bathroom in all of them, the Warung Tenda, parking, and 4,5 from the latest 10 reviews. It brings one more visitor a day, the usual Rp10.000 a night more, and opens the Rumah Makan.
- **Bookings:** from the second star on also every 4 days for a trip, not only before a wedding. `daysBetweenBookings` changes it.

Simulated with 12 games of 56 days, a casual player and complete rooms, without decoration:

| Rooms | Income a day | Turned away because full | Gerobak | Warung Tenda | Rumah Makan | Third star |
|---|---|---|---|---|---|---|
| 6 | Rp1.117.000 | 2,7 | +Rp106.000 | +Rp175.000 | +Rp268.000 | |
| 7 | Rp1.283.000 | 1,8 | +Rp109.000 | +Rp178.000 | +Rp274.000 | |
| 8 | Rp1.432.000 | 1,1 | +Rp116.000 | +Rp188.000 | +Rp286.000 | +Rp99.000 |

The columns of the food stall count from no stall at all. A room more pays back in about 37 days with its part of the floor, the Gerobak in 14, and the next two levels in about 33 each.

Pace of 8 games with Sari and Dimas from Kamar 4 on, in minutes of play:

| Reached | Quick | Casual | David's casual target |
|---|---|---|---|
| Gerobak Makan | 141 | 214 | 300 to 420 |
| Warung Tenda | 178 | 263 | 300 to 420 |
| Kamar 7 | 193 | 282 | |
| Kamar 8 | 202 | 296 | |
| Third star | 216 | 312 | 480 to 720 |
| Everything | 225 | 328 | |

The end is faster than the targets, because income grows with every room. Prices stay as they are: David asked not to raise them or add waiting only to stretch the game. More to build after the third star is the better answer.

**No more rooms for now.** This stood on the number of guests turned away, which was too simple: see the top of this file.

### The whole game, from the plot to three stars
Eight simulated games for each kind of player, without ads. "Goal" buys only what the goal line says, "quick" does the same faster, and "spender" buys anything affordable straight away until the money is gone.

| | Goal | Quick | Spender |
|---|---|---|---|
| Everything reached (8 of 8 games each) | 372 min | 254 min | 308 min |
| Longest wait between two purchases | 22 min | 14 min | 11 min |
| What came after the longest waits | stairs, longer floor, land | the same | stairs, food stall |
| Longest time without a paying guest | 4,5 min | 2,6 min | 4,1 min |

- **Money can't run out for good.** The balance can touch zero, but guests keep paying, cleaning works without soap and a day later there is money again. This also held for players who never bought supplies, never brought towels and never repaired the toilet.
- **A bad rating can stop progress, and money doesn't fix it.** Players who ignored every towel and the toilet stayed at 2 rooms and no star, with nothing left to buy. Once they looked after the guests, the first star came after about 19 minutes. The goal line now names the most common complaint, so the player knows what to change.
- **Buying supplies matters less than towels:** without any orders the first star came at 70 minutes instead of 56.

## Evenings (26 December, nothing costs more)
Simulated at 95a2239 with an ordinary player: from 19.00 to 22.00 the player was busy 1% of the time, and Bu Sri's three orders were gone by about 18.00. What was added keeps the prices and the pace:

| What | Money |
|---|---|
| The last of Bu Sri's three orders comes at 19.00 | The same pay |
| Pak RT asks for one soap or paper, three evenings a week | One item. The next day one invited person surely comes, instead of 50 or 85% of the time |
| A guest asks for tea on the other evenings | Free. The chance of a tip is 10% higher for that guest (`extraTipChanceForTea`) |
| Rain on 35% of the days (`rainChance`). Whoever shelters takes a free room 70% of the time (`inviteChanceInRain`) | One possible extra guest. In 200 simulated games per kind of player, Kamar 2 (day 9.6) and the first star (day 13.2) came on the same day as without rain |

More paid work in the evening would change the pace: Rp10.000 a day more brings Kamar 2 about 4 to 6% sooner. In the same simulation Rp8.000 a day stayed under 5% for every player.
