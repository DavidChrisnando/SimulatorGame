# Playtest guide (T-17)

For David, on the Mac. No code needed. Say what you felt, even if you can't explain it.

## Start it
1. Open the HotelJuragan project in Unity 6000.3.31f1. It must be on branch `claude/project-thread-fg436x`. If you aren't sure, ask Claude to check.
2. In the Project window, open `Assets/_Game/Scenes/Neighbourhood`. Don't open `HotelMain`, which is the old test scene.
3. Press Play. If there is an old game, choose **Main Baru**, then **Ya, mulai baru**. This replaces the saved game. To keep an old game, choose **Lanjutkan** instead.

**Controls:** W A S D or the arrow keys to walk, E for the action button, H for the phone (HP), Esc to go back. The other buttons, and the answers in a conversation, need the mouse. Tap E once to clean and stay near the door. Hold E for the toilet. The hotel's name can be typed on the keyboard. Hold the right mouse button to turn the camera, and scroll to zoom.

**Version:** this guide describes the newest version. 64cded7 is the last one checked in Unity. SESSION_HANDOFF.md says what has changed since.

## The three-minute route
1. Choose a name for the hotel or type your own. Follow the arrow to Pak RT, press **Bicara**, then **Beli Tanah**.
2. Follow it to Kamar 1 and press **Bangun**. The button asks "Ketuk lagi" before it spends money. The room is ready after about 4 seconds.
3. Press **Buka Usaha** at the sign by the gate. Then press **Lewati >>** to make the time run fast.
4. When a guest waits at the table, press **Layani** and choose Kamar 1. They pay at once. Lewati disappears for a moment and returns when the guest is in the room. Press it again until they check out.
5. At the door of Kamar 1, press **Bersihkan** once and stay near it for 8 seconds. Then the bed opens: pull the two corners of the fresh sheet into place. **Nanti Saja** leaves it for later.
6. Open the phone (HP). **Saran** compares the first purchases, and **Keahlian** shows what cleaning taught you.
7. After the second guest, Bu Sri explains the storage between the two doors. Clean the room, walk to the washing machine between the doors and press **Cuci**.
8. This can also come before step 7. At midnight the wrap-up of the day opens. Try **Tonton iklan** there. It is a pretend ad.

In a simulation, the first purchase comes on day 1, the mattress on day 4, the terrace on day 7 and Kamar 2 on day 13 to 15. A day takes about a minute with Lewati. If you have time, play until Kamar 2 is finished. To see later parts sooner, use the test menu in Unity's top bar: **Hotel Juragan > Test**. It adds money or finished stays, or passes time. Twelve finished stays and Kamar 2 bring level 4 and Sari, so don't judge the pace in that game.

## If you only have ten minutes
Play the route above, then answer these:
1. Did you ever not know where to go?
2. Did the start feel easy enough, or too easy?
3. At which game day did you get bored?
4. Did the wrap-up at midnight make you want one more day?

## Watch for
- **The storage and laundry:** is washing after each guest a nice routine or a chore? Are the numbers on the shelf and in the phone clear? Is 30 game minutes for the machine right?
- **The small games:** making the bed after cleaning, Pesanan Sarapan, Pilah Cucian at the washing machine and Sambung Kabel at a broken fan. All but the bed are optional. Which would you play again, and which feel like work?
- **Ordering:** Kurir is quick, Standar is cheaper but comes the next morning, and Ekspres is in between. Do you ever choose, or always take the same one? From level 4 you can become a regular of Bu Sri (Kurir) or Grosir Pasar (Standar). Is that a real choice?
- **The booking on day 12:** did you see the message, and was it clear what you promised? Did you look forward to day 13? To see it quickly in an open hotel, use **Hotel Juragan > Test > Pass until midnight** until day 12, then wait until 09.00.
- **The wrap-up of the day:** does it make you want to play one more day? It opens every midnight, also while you skip. Too often?
- **The phone:** is it clear what each picture opens? Does it feel right that an open app turns the phone sideways?
- **The first star, after Kamar 2:** the goal line and **Usaha** on the phone show what it needs. Does it make you want to go on playing? What should a second star ask for?
- **Kamar 3, after the first star:** the fence beside Kamar 1 moves and the land can be built on in three steps. To see it quickly, use **Hotel Juragan > Test > Buy everything for the first star** once Kamar 2 is finished, then ask for the inspection in **Usaha**. It also needs a rating of at least 4 from 5 reviews, and **Add 12 finished stays** in the same menu gives those. Does more land make you want the next room, and are three rooms still fun to look after?
- **Land and Kamar 4, after Kamar 3:** walk to the fence west of Kamar 3 and buy the land there. Does more land feel like a big step? Can you still keep four rooms clean, with and without Sari?
- **Kamar mandi dalam, from the first star:** a room with a mattress and a fan offers an AC or a bathroom at its door. Is that a real choice? Do you see the shower while the front is open, and the orange tank from the street?
- **The second star:** is the list in Buka Usaha clear, and do guests from an office make you want to keep the reviews high?
- **Helpers and troubles:** do Dimas and Pak Joko feel worth their wage, and is a trouble every few days fun or a nuisance?
- **After the second star:** is the food stall behind the terrace easy to find? Is it clear that the end of the gallery upstairs sells the floor for Kamar 7 and 8? Do bookings every 4 days feel nice or like a chore?
- **Decoration, from the first star:** press **Hias** on the phone's first screen. Is it clear what each place does? Do you buy it for the effect or for the look, and do you see the difference in the hotel?
- **The second floor, from four rooms on:** pay for the two steps at the sign between Kamar 2 and the reception. Is it clear where to go? Try the stairs with the joystick and with "Naik". Do you always see yourself, upstairs and on the terrace below?
- **The bank, from level 3:** 1% for each whole day, at most Rp2.000.000. Would you use it, or is it one task too many?
- **The pretend ads:** 50% more profit after a day, and deliveries or laundry finished now. Would you tap them as a player, and does the game feel fair without them?
- **First five minutes:** did you ever not know where to go? Were the arrow and hints helpful, or too much?
- **Boring moments:** note the game day at the top left whenever you only press Lewati.
- **First purchase:** breakfast or mattress? In the simulation, the order changes your income by only about 1% on two of the three streets. Did it feel like a real choice?
- **Cleaning:** one tap starts it, and it takes 8 seconds at first. Is that a rest or a delay? Try opening the phone meanwhile, and look at **Keahlian** there. To try another time, select `Assets/_Game/Data/EconomyConfig` in Unity before pressing Play, open **Skills (Keahlian) > Jobs > Element 0 > Seconds** and change Element 0, the time at level 1. It counts for old games too. Before, cleaning was 3 seconds of holding.
- **The fan:** it is offered at a room's door after the better mattress. Before that nobody asks for one. Is "Maaf, belum ada" or a discount a real choice? And when a fan breaks, is it fun to choose between 20 seconds of your own time and Rp25.000? To see it sooner, use **Hotel Juragan > Test** for money, then buy the mattress and the fan. A fan breaks 4 to 9 days after that.
- **Cooking breakfast:** once you own the breakfast display, press **Masak** there before 09.00. It takes 8 seconds and is optional. In the check, 3 portions earned Rp27.000 instead of Rp18.000. Is that worth the walk each morning?
- **The street:** a new game gets one of three. Did Pak RT's hint about it change what you did?
- **Kamar 2 in steps:** does each step feel like progress, or like waiting for the real thing?
- **The yellow arrow at the edge of the screen:** it points to a waiting guest, or to your first goals, when they are out of view. Does it help, or is it in the way?
- **The joystick:** from the table, it covers part of the sign with your hotel's name. Does that bother you (T-24)?
- **The sign "2: OK" of Kamar 2:** walk from the street through the gate. It jumps from below the hotel's name to above it. Does that look odd?
- **Guests who come back:** do you notice that they remember you? Is the mother who needs Kamar 1 an interesting choice?
- **Words:** is any Indonesian sentence stiff, unclear or cut off?

## Questions only you can answer
1. You now start with Rp51.150.000, enough for the land, Kamar 1 and a first purchase. Is the start easy enough, or too easy?
2. Kamar 2 came after about 18 to 25 minutes with Lewati. With the easier start it came after about 13 minutes for a fast player (partly estimated) and 19 for a slower one, both measured in Unity without ads. Someone who watches every ad gets there around day 9 to 11 instead of 13 to 15 (simulated). Your earlier target was 30 minutes. Is it too fast now?
3. A rating below 3 stars now costs money: one visitor a day, and every guest asks for Rp20.000 off. Constant neglect costs about 18% of the income in 30 days, and a week of good service repairs it. Is that fair, too harsh or too mild?
4. From level 4 you can hire Sari to clean, for Rp15.000 a day. Is she worth it to you with one room, and with two? In a test with two rooms, she cost a fast player about 7% of the income, saved about 7 seconds in each game day and brought no extra guests. Should she become worth more as the hotel grows, with more rooms or more tasks?
5. Two weeks after Kamar 2 a weekly tax starts, 5% of what guests paid for rooms. You wrote "maybe". Keep it, change it or drop it? One number turns it off.
6. Cleaning takes 8 seconds at level 1, the number in your brief. That is most noticeable in the first minutes. Keep it, or start with 6 seconds, or make only the very first cleaning shorter, such as 4?

## If something goes wrong
Take a screenshot, note the game day and what you did just before, and send both to Claude. Red lines in Unity's Console help too.

Not tested yet: a real phone, an Android build and performance. Please don't judge the speed or touch controls from the Mac.
