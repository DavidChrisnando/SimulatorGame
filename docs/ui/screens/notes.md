# The last six screens (T-43)

2400 x 1080 pixels, drawn on Blender pictures. The words are the ones the game has now. Not built in Unity.

| Picture | Shows |
|---|---|
| [title](title.svg) | The small hotel in the evening, both owners and two guests. Title and buttons on the right, near the thumb |
| [recap](recap.svg) | The result large, the change since yesterday beside it, then income and costs |
| [game-bed](game-bed.svg) | The bed from above, with the sheet half on |
| [game-breakfast](game-breakfast.svg) | Two trays, each with a name, an order and two places. The pieces use the icons from T-20 |
| [game-laundry](game-laundry.svg) | Two baskets. Every piece has its own shape as well as its colour |
| [game-wires](game-wires.svg) | Three sockets and three plugs. The word is on each of them |

## The same on every screen
- The name stands on the yellow sign, half over the edge of the card. The game behind it is dark, so nothing else asks for attention.
- Buttons are at least 112 pixels high and letters at least 44. Pieces to drag are at least 160 pixels wide and 130 high.
- Coral is the main button, yellow the second, white the quiet one. The quiet button is in the middle at the bottom.

## What moves or changes
- **Title:** without a saved game, only **Main Baru** shows, in coral, in the place of **Lanjutkan**. The question about replacing a saved game keeps its words and needs a small card of its own, which isn't drawn. If there is time later: the string lights glow softly up and down.
- **Recap:** a loss is red and the arrow points down. There is room for the heading and six more lines on each side. Longer days can have up to a few extra lines under the guests, such as Sari's rooms: these need the space of the empty lines, so David decides the order.
- **Bed:** the sheet follows the finger. At the right place the dashed square turns green with a check mark, and the dotted line goes away.
- **Breakfast:** a piece at the right tray lands in its place, food left and drink right, and the name card turns green when both are there. A wrong piece slides back.
- **Laundry:** a piece at the right basket drops in and shows a little above the edge. A wrong one slides back.
- **Wires:** the cable follows the finger from below. In the right socket the plug clicks in and a small light comes on.

## For David
- The amounts are examples. The reward of the advert is one too.
- `ArtSource/Rooms/title_evening.py` builds the picture of the title. The hotel in it is simpler than the one in the game. A picture taken in the game would also work, with the right third left quiet.
