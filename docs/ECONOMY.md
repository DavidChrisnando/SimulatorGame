# Economy

All values are provisional. Nothing has been simulated or playtested yet.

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
| Starting cash | Rp2.500.000 | Pays for the plot and first room, with almost nothing left |
| First plot | Rp1.600.000 | The biggest purchase, so owning land feels important |
| Kamar 1, with bed, fan, table and sign | Rp850.000 | Always affordable after the plot |
| Left when the business opens | Rp50.000 | Humble start, no way to waste it |
| Better mattress, per room | Rp350.000 | Affordable after 4 guests |
| Room price with the mattress | Rp100.000 | Pays for itself in 14 nights |
| Kamar 2, with bed and fan | Rp1.200.000 | The first real savings goal |

**Bargaining,** from the second guest on, 1 in 3 guests:
| Answer | Result |
|---|---|
| Give a discount | Guest stays and pays Rp10.000 less |
| Keep the price | 85% stay at the normal price, 15% leave |
| Joke | 75% stay and pay Rp5.000 extra, 25% leave |

**Check:** the player can't get stuck. The plot and Kamar 1 are the only things for sale before opening, and together they cost less than the starting cash. After that there are no running costs, and guests keep coming.

**Simulated pace,** assuming 3 minutes of setup and 63 seconds per guest. These times are guesses until measured in Unity.
| Path | Mattress | Kamar 2 |
|---|---|---|
| Mattress first | About minute 7 | About minute 20, after 16 to 17 guests |
| Straight to Kamar 2 | Not bought | About minute 20, after 16 guests |

Both paths take about equally long, but buying the mattress first leaves the player earning more. If a guest really takes 90 seconds, Kamar 2 comes at about minute 29, still within David's 30-minute target.

## Still to decide
| Value | Needed by |
|---|---|
| Operating costs per day | Version 0.2 |
| Demand and rating model | Version 0.2 |
| Target payback days per tier | Version 0.2 |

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
