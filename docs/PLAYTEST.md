# Playtest guide (T-17)

For David, on the Mac, about 30 minutes. No code needed. Say what you felt, even if you can't explain it.

You have played the first days of the game. New since then: more land, eight rooms on two floors, bathrooms, two more stars, staff, small troubles, decoration and a food stall. A whole game takes 4 to 6 hours, so this route jumps ahead twice.

**Version:** the newest one that passed in Unity, see AUTONOMOUS_PROGRESS.md. This guide describes the version with the start on the family land.

## Before you start
1. Tell Claude on the Mac: **"Get the playtest ready: the newest version of pull request 1, a copy of my saved game, and the two playtest saves."** Your own game is then safe, and you can ask for it back at the end.
2. Open the HotelJuragan project in Unity 6000.3.31f1 and the scene `Assets/_Game/Scenes/Neighbourhood`. `HotelMain` is the old test scene.
3. Press Play.

**Controls:** W A S D or the arrow keys to walk, E for the action button, H for the phone (HP), Esc to go back. Hold the right mouse button to turn the camera, and scroll to zoom. Answers in a conversation need the mouse.

**The jumps:** before parts B and C, stop Play and ask Claude for "playtest save B" or "C". They are kept from a long test game. If one isn't there, ask Claude to make one. Then press Play and choose **Lanjutkan**.

## Part A: a new game, 8 minutes
Choose **Main Baru**, then **Ya, mulai baru**. This replaces the saved game, so do step 1 above first.
1. Name the hotel, tidy the land, build Kamar 1, press **Buka Usaha** and choose a sign. Follow the arrow.
2. Serve the first guests, clean, and buy the first thing you can afford. **Lewati >>** makes the time run fast.
3. Stop after the second wrap-up at midnight.

4. Open the phone (HP) now and then. A new game starts with two apps, and the others come marked "Baru".

5. When a guest asks for a towel or the toilet needs paper, take it from the storage between the rooms first. Old sheets go back there.

**Notice:** is carrying things more real or only more walking? Did you ever not know where to go? Do the small icons above the rooms help? A room that needs nothing only shows its icon from close by.

## Part B: four rooms, 12 minutes
A hotel with four rooms, the first star and a rating of 4,7, before the second floor. It opens at midnight on day 43, and a noisy guest needs you straight away. The second star is close.
1. Walk along the terrace and look into the rooms. At a room's door, look at the choice between an AC, **Kamar mandi** and a **Spring bed**.
2. On the phone, open **Hias** and buy one place. Then change its style.
3. Open **Tim** and hire Dimas or Pak Joko. Watch one day of their work: Dimas also brings towels, and Sari sweeps the leaves once her Kebersihan is level 2.
4. Follow the goal line to the stairs. Pay for both steps, then climb up with **Naik** and walk along the gallery.
5. Look at **Usaha** for the second star.
6. On the phone, open **Uang** and tap **Keuangan**, then open **Ulasan** and tap **Keluhan minggu ini**. In **Belanja**, turn on **Belanja otomatis**.

**Notice:** are four rooms still fun to look after, or too much running? Is a trouble such as electricity or a noisy guest a nice surprise or a nuisance? Do you always see yourself, upstairs and on the terrace below?

## Part C: eight rooms, 10 minutes
Nearly the complete hotel, from an older test game: day 44, about 11.00, Rp5.000.000, two stars and the second level of the food stall. The third star can already be requested.
1. Walk from the street to the food stall behind the terrace, and stay until people eat there, from 18.00.
2. Open **Kamar** on the phone and see what happens in each room.
3. Look at **Usaha** for the third star. If **Minta dinilai** is there, tap it and walk to the reception.
4. Play two or three days as you like.

**Notice:** does it feel like a hotel you built? What do you still want to do, and what is only a chore now? Does the picture stay smooth?

## The questions that decide what comes next
1. In which part did you want to go on, and in which did you want to stop?
2. **Pace:** in simulations a normal player reaches the third star after about 5 hours, and you wrote 8 to 12. I left the prices alone, because you asked not to stretch the game. Is that right?
3. **What comes after the third star?** Nothing is left to buy. More to do in this hotel, a second place, or first a version on your phone?
4. **Staff** cost a little more than they bring in, and save you work. Is that a fair deal? They now also sweep and bring towels. Does it still feel like your own hotel, or is too little left to do?
5. **The weekly tax,** 5% from two weeks after Kamar 2. Keep it, change it or drop it?
6. **Cleaning** takes 6 seconds at level 1. Too long in the first minutes?
7. **The pretend ads:** 50% more profit after a day, and deliveries finished now. Would you tap them, and does the game feel fair without them?

## If you have more time
Everything here is optional. Answer only what you noticed.
- **Sounds:** coins, the bell, the broom, birds and crickets. All of them are calculated and nobody has listened to them yet. Which one annoys you? The pause screen has a volume button.
- **Kamar 2:** the first step now costs Rp800.000, the other two Rp500.000. Is the first one too far away?
- **The start:** you begin with Rp5.000.000, and Kamar 1 costs Rp4.000.000. In simulations Kamar 2 comes after about 34 minutes.
- **Laundry and storage:** nice routine or chore? Are the numbers on the shelf and in the phone clear?
- **Warung Bu Sri:** after 16.00, bring an order to a neighbour. Is it a nice walk in a quiet evening, or a chore? Is the pay worth it?
- **Furniture:** in the app Kamar, buy a plant and move it. Is choosing the place fun? Can you see it in the room?
- **What is locked:** in the app Usaha, tap the reward. Is it clear what to do for the next thing?
- **Small games:** making the bed, Pesanan Sarapan, Pilah Cucian and Sambung Kabel. Which would you play again?
- **Suppliers:** do you ever choose between Kurir, Ekspres and Standar?
- **Bookings:** from day 12 someone books by phone, and after the second star every 4 days. Something to look forward to, or a chore?
- **Reviews:** a rating below 3 costs money, and good service repairs it in about a week. Fair?
- **The bank,** from level 3: 1% for each whole day. Useful, or one task too many?
- **Guests who come back:** do you notice that they remember you?
- **Words:** is any Indonesian sentence stiff, unclear or cut off?

**The test menu** in Unity's top bar, **Hotel Juragan > Test**, adds money or finished stays, passes time, or furnishes every room. It makes later parts quicker to reach, but don't judge the pace in such a game. Its finished stays give 4 stars, too few for the second and third star.

## If something goes wrong
Take a screenshot, note the game day and what you did just before, and send both to Claude. Red lines in Unity's Console help too.

Not tested yet: a real phone, an Android build, and speed on a phone. The Mac says little about those.
