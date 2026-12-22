# David's feedback of 23 December, and what was chosen

It comes before the rest of the brief in BRIEF_AUDIT.md. The numbers live in ECONOMY.md. Tested versions are in PROGRESS.md. A smaller round of polish after 43574a9 is written too. "Written" means it has not run in Unity yet.

| David asked for | What was chosen | State |
|---|---|---|
| No joke answers, no needless choices | Ordinary guests say one line, and choosing a room also takes the payment. An answer stays only where it changes money, stars, time or whether the guest stays: bargaining, a missing fan, the returning mother, repairs, Sari | Works at 43574a9 |
| An easier start | The land is paid at once from the starting money, and Rp300.000 is left. No debt, also in older saves | Works at 43574a9 |
| Tax later, maybe | 5% of the room income, every Monday, starting at least two weeks after Kamar 2. Pak RT tells about it a week ahead. It never takes more than there is, and one number in EconomyConfig turns it off | Works at 1846ad4 |
| The player names the hotel | Asked at the start with a suggestion filled in, and shown on the banner. Older saves are asked once | Works at 43574a9 |
| A wrap-up of each day | Its own panel at midnight: the profit in large letters, up or down since yesterday, income on the left, costs on the right, guests, missed guests, the stars of the day and what Sari did. Things bought for the hotel are listed apart, so they never make a good day look bad | Works at 43574a9 |
| Stock with numbers, storage, laundry, suppliers | A shelf, a basket and a washing machine between the two rooms, with the numbers next to them. After every guest the sheet gets dirty and is washed. Ingredients and drinks come from the wholesaler and earn more. Bu Sri explains it after the second guest, and the arrow points to the first laundry | Works at 43574a9 |
| More depth for suppliers later | From level 4 the player is a regular of one supplier: Bu Sri is faster and brings cheaper breakfast, the wholesaler gives 20% off. The choice stays for a week | Works at 1846ad4 |
| A phone that looks real, bank or e-wallet later | An upright phone with a clock, signal, battery and nine app pictures. An open app turns the phone sideways, because upright its lines would be too narrow to read. From level 3 there is a bank account with interest. An e-wallet waits until it can be a real choice, see ECONOMY.md. The hotel's name can be changed in the phone | Works at 43574a9 |
| Rewarded ads | Simulated only: 50% more profit from the wrap-up, and finishing deliveries and laundry from the phone. A real ad service, its account and its costs need David's yes | Works at 43574a9 |
| More small games like the bed sheets | Pilah Cucian: sort white and coloured laundry to start the machine at once. Sambung Kabel: put three wires on their colours to repair a fan or AC at once. Both are optional, give the same experience as the normal way, and can be skipped at the last skill level | Works at 92a9e1b |

## Removed on purpose
- The instalments, the milestones and Pak RT's pots for them. The pots of jasmine now come with the number of guests.
- The joke in bargaining, the three answers to a simple question, Pak RT's questions and the separate **Tagih** step.

The old code is in Git at 1b032dd.
