# Phone screens (T-15) and characters

For David's newest build on pull request 1 as of 24 December 2026 (`a64461f`), drawn on Blender pictures. The trees and yard are only there to show the layout. 2400 x 1080 pixels. The pictures are SVG files so that they open directly on GitHub.

| Picture | Shows | Words on the buttons |
|---|---|---|
| [play](play.svg) | Walking around | **1x**, **2x**, **Lewati**, **HP**, **Layani** |
| [guest](guest.svg) | A guest bargains, and the player picks an answer | **Boleh, kasih diskon**, **Harganya tetap**, **Maaf, nggak bisa** |
| [guest-room](guest-room.svg) | The player picks a room | **Kamar 1**, **Kamar 2** (grey, taken) |
| [room](room.svg) | The panel at a dirty room's door | **Bersihkan**, **Ganti Kasur** |
| [buy](buy.svg) | The land for Kamar 4 | **Beli Tanah**, **Nanti dulu** |

**Other words:** Tersedia, Terisi, Perlu Dibersihkan, Sedang Dibangun, Jawabanmu, Pilih kamar, Harga per malam, Luas, Cukup buat, Harga, Sisa uangmu, Sabun tinggal 1.

## Rules it follows
- Panels stay on the right, near the thumb. The largest covers 24% of the screen.
- Buttons are at least 112 pixels high, and letters at least 44 pixels.
- Every room state has an icon, a word and a colour. Coral marks the main button.
- Colours come from the T-11 palette, with a darker green and blue for white letters. The goal looks like a hand-painted sign.

## Different from the task text
- [buy](buy.svg) has no down payment (uang muka) or instalments (cicilan), because David's newer version pays for land at once.
- The first plot belongs to the family now, so the picture shows the next piece of land, for Kamar 4.

## Characters
All are drawings in one style, set in `ArtSource/Characters/people.py` with one line per person, so features are easy to swap. The speaker's face appears large in the speech bubble.

| Picture | Shows |
|---|---|
| [characters](characters.svg) | Both owners, Pak RT, Bu Sri, Sari (hijab) and three guests |
| [special-guests](special-guests.svg) | Mas Budi, a backpacker, a family of four, an office worker, a travel vlogger and an overseas tourist |
| [everyday-guests](everyday-guests.svg) | 16 examples from the mix-and-match set |

**The owner** can be a girl or a boy, chosen at the start of a new game. The phone screens show the girl. Both come from T-16 (`ArtSource/Characters/character_owner.py`), which replaces the older owner in `people.py`.

**Mas Bagus** has no beard any more (Jiliani). The pictures show the 3D model from T-19 (`ArtSource/Characters/character_guest.py`).

**Mix and match:** 16 heads (hair, hijab or hat), 6 skin tones, 4 kinds of eyes, 10 tops and 6 trouser colours give more than 20,000 combinations. Noses, mouths, brows, glasses, beards, build and height vary too. A number always gives the same guest, so a returning guest can keep their look.

**Mas Budi** is a friendly neighbour who also rents out rooms (Jiliani). The dialogue mentions him when a guest leaves.

## Questions for David
- Is anything missing from the four screens?
- How many characters can a phone show at once, in the hotel and on the street?
- Except for the two owners and Mas Bagus, the drawings have about 5,700 to 12,400 triangles each. The limit in ART_STYLE.md is 5,000, so they need simplifying before Unity. Is 5,000 still right with more people on the street?
- When does each special guest type start to arrive, and what budget do they have?
