# Economy

All values are provisional. Nothing has been simulated or playtested yet.

## Room prices
| Tier | Price per night |
|---|---|
| Basic penginapan (used in the prototype) | Rp75.000 |
| Hotel melati | Rp150.000 |
| Budget | Rp250.000 |
| Standard | Rp400.000 |
| Premium | Rp750.000 |
| Luxury | Rp1.500.000 |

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

## Prototype values
Provisional proposals from Claude. David can change them at any time.

| Value | Proposal | Reason |
|---|---|---|
| Starting cash | Rp100.000 | Feels poor, and cannot buy the upgrade before serving the first guest |
| First upgrade | Kipas angin baru, Rp150.000 | A visible, very Indonesian improvement, affordable right after the first guest pays |
| Upgrade effect | Room price rises from Rp75.000 to Rp90.000 per night | Easy to notice, and pays for itself in 10 paid nights |

Check: Rp100.000 + Rp75.000 = Rp175.000 after the first guest, which leaves Rp25.000 after buying the fan. The prototype has no operating costs, so the player cannot get stuck.

## Still to decide
| Value | Needed by |
|---|---|
| Operating costs per day | Phase 2 |
| Demand and rating model | Phase 2 |
| Target payback days per tier | Phase 2 |

## Balance simulation
Runs without opening a scene, and simulates many in-game days from a fixed random seed. It reports expected daily revenue, margin, occupancy, upgrade affordability and time to each tier.

It should flag these problems:
- Early game: a careful player goes broke, or can afford nothing for a long time
- Mid game: one upgrade is always the best choice
- Late game: cash piles up with nothing worth buying

David sets the target ranges before Phase 2 balancing starts.

## Monetisation
Free to play. Added only after players enjoy the core loop.

- **Candidates:** rewarded ads, remove-ads purchase, cosmetic themes and furniture, decoration packs, extra hotel locations, optional convenience upgrades
- **Limits:** no forced ads during play, and progress never requires payment
- **Track later:** daily active users, retention, session length, tutorial completion, upgrade progress, ad engagement, revenue per player, crash rate
