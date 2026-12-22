# Game design

**Working title:** Hotel Juragan. **Possible subtitle:** Dari Kamar Kos Jadi Hotel Bintang Lima

You are an ordinary person with a little savings. You buy a small plot in a kampung in a fictional Central Javanese town, build one rentable room, and turn it into a hotel. It is a third-person, single-player business game with Indonesian comedy, for Android first and entirely in Bahasa Indonesia.

**The feeling to protect:** "Dulu cuma punya satu kamar, sekarang sudah punya hotel." Every purchase must be visible in the world.

This page is the compact design. [V0_1_SPEC.md](V0_1_SPEC.md) says exactly what to build now, and [DIRECTION.md](DIRECTION.md) has David's full direction of 22 December 2026.

## Loops
**Every few minutes:** a guest arrives → talk and choose → assign a room and get paid → the guest stays → clean from the door → repeat.

**Every session:** save money → choose between a better room, another room or, later, a helper → see the place change → attract guests who pay more.

**Over the whole game:** do everything yourself → hire people for the jobs you're tired of → manage from above → buy land → reach the next hotel stage.

Work that was fun by hand gets automated just before it becomes boring. That moment is the reward.

## Stages
| Stage | Hotel | When |
|---|---|---|
| 1 | Penginapan Sederhana: one or two basic rooms | Version 0.1 |
| 2 | Kos Harian: up to five rooms, laundry corner, first employee | Version 0.2 |
| 3 | Penginapan Melati: six to twelve rooms, private bathrooms, AC, proper reception | Version 0.4 to 1.0 |
| 4 to 8 | Budget hotel up to hotel empire | After release, if players want more |

## Review of the direction
**Strong**
- A clear dream everyone understands, with visible growth from one room.
- Managing rooms from outside removes the hardest camera and navigation work.
- Dialogue choices and neighbours are cheap to make and hard to copy. They are what will make this game different.

**Weak or risky**
- The scope is years of work for two beginners. Stages 1 to 3 alone are a full game.
- It is close to the reference kos game in look and structure. Guests who stay one night, talk and bargain must stand out from the first five minutes. A subtitle without "Kos" would help too, for example "Dari Satu Kamar Jadi Bintang Lima".
- With one room, the player waits while the guest sleeps. Stays must be short, and small jobs should fill the gap.
- Many systems do the same thing: 20 room upgrades, 18 guest types, 12 employee types. Fewer that feel different are better.

**Recommended changes**
| Idea | Recommendation |
|---|---|
| Free building on a grid | Fixed places until 0.4. Nearly the same feeling for far less work |
| Room upgrades | Sell packages (Ekonomis, Nyaman, Modern) plus a few single items. Full decoration is optional |
| Guest types | 3 in 0.2, about 8 at release, each with a real difference in behaviour |
| Employees | 3 at release: cleaner, receptionist, technician |
| Manual tasks | One simple gesture per job. No sorting or folding laundry |
| Neighbours | Bu Sri, Pak RT and Pak Joko first. Add others only when they have something to do |
| Group Chat Warga | Bring forward to 0.3. It gives gossip, events and jokes with only text |
| Kamar Legendaris | Keep. Kamar 1 stays special for the whole game at almost no cost |
| Rival hotels, specialisation, partnerships | After release |
| Offline earnings | Only once staff exist, with a cap |

## Backlog
**Prototype (0.1):** everything in V0_1_SPEC.md, and nothing else.

**Important for release**
- 0.2: up to five rooms, 3 guest types, ratings, day and night, electricity costs, simple laundry and repairs, first employee, basic decoration, daily summary
- 0.3: Bu Sri's warung, Pak RT, Pak Joko, dialogue choices with consequences, Group Chat Warga, reviews, about 10 random events, short missions
- 0.4: more land, room categories up to AC, a second floor, Mode Kelola, staff tasks
- 0.5: tutorial, sound, balancing, optimisation, outside testing, two extra ways to earn

**Optional for release:** transformation album, returning guests with stories, decoration themes, replying to reviews, one supernatural event, a Lebaran event, offline earnings

**Future:** stages 4 to 8, pool, restaurant, spa, weddings, rival hotels, specialisation, partnerships, more towns, iOS

## Dialogue and humour
- Conversations offer two or three answers with different results. The funniest answer is sometimes the best and sometimes a mistake.
- Humour is warm and never mocks a region, religion or income level.
- Conversations are written in advance and work offline.
- Players are called "Kak" until the game lets them choose a character.
- Use invented brands. Write "mi instan", not a real product name.

## Originality
Juragan Kosan Kos Simulator 3D and Warung Life Simulator are references for scope, camera comfort and accessibility only. Never copy their interface, buildings, characters, dialogue, code or branding.

From the screenshots David shared, we keep three ideas: a camera behind and above the character, buildings that are readable from the street, and rooms seen like a doll's house. Our layout, colours, screen design and characters are our own.
