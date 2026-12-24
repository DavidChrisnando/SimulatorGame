# T-34: the player's phone (HP)

- [home.svg](home.svg): the home screen, upright, with the nine apps
- [tim.svg](tim.svg): the Tim app, sideways, where the player hires people
- `icons/`: nine icons, 256 x 256 px PNG with a transparent background. The SVG of the same name is the drawing each PNG was made from, and [icons.py](icons/icons.py) writes those SVG files.

These are drawings. Nothing here has been built or tested in Unity.

The style follows the phone screens in PR 7 and the colours in PR 2. The phone stands upright for the home screen and turns sideways for an open app, as in the game on PR 1. The drawings are 2400 x 1080 px. The smallest text is 44 px and the smallest button is 112 px high.

## Icons
| File | App | Shape |
|---|---|---|
| `uang.png` | Uang | Banknotes and a coin |
| `ulasan.png` | Ulasan | Speech bubble with a star |
| `terlewat.png` | Terlewat | Suitcase with an arrow leaving |
| `saran.png` | Saran | Light bulb |
| `usaha.png` | Usaha | Rising bars, an arrow and a star |
| `tim.png` | Tim | Three people |
| `kamar.png` | Kamar | Bed from the side |
| `belanja.png` | Belanja | Full shopping basket |
| `bank.png` | Bank | Building with columns |

In the drawing they are 148 px wide, with the name below.

## Words
**Home screen:** `14.30` · `Senin, Hari 8` · `Uang` · `Ulasan` · `Terlewat` · `Saran` · `Usaha` · `Tim` · `Kamar` · `Belanja` · `Bank` · `Baru` · `Cucian: 45 dtk lagi` · `Tutup`

`Baru` marks an app with something new. The red `!` on Belanja means that stock is low. The line at the bottom shows work that is still running.

**Tim:** `Kembali` · `Tim` · `Senin, Hari 8 · 14.30` · `Tutup`

| Name | Green line | Grey line | Pay | Button |
|---|---|---|---|---|
| `Juragan` | `Pemilik` | `Kamu yang atur semuanya` | | `Keahlian` |
| `Sari` | `Kerja di sini` | `Bersihkan kamar · 08.00–16.00` | `Rp15.000 per hari` | `Keahlian` |
| `Pak Joko` | `Teknisi` | `Perbaikan gratis · 08.00–20.00` | `Rp10.000 per hari` | `Ajak kerja` |
| `Dimas` | `Resepsionis` | `Tamu dan handuk · 08.00–20.00` | `Rp25.000 per hari` | `Butuh 4 kamar` |

The names, hours, pay and buttons come from the game on PR 1. `Juragan` and `Kamu yang atur semuanya` are new, and the longer lines are split into short ones. The first card shows whichever owner the player chose. After hiring, use the game's `Berhenti` and `Yakin?`.

## Colours
| Use | Colour |
|---|---|
| Text, outlines, phone frame | `#2B2F36` |
| Home screen background | `#EBDCB5` |
| App page background | `#FBF6EA` |
| Cards and quiet buttons | `#FFFFFF` |
| Main button, `Baru` | `#F2705B` |
| Top bar, circle behind faces | `#F0C64A` |
| Green line | `#2F6B4F` |
| Grey line | `#5A5F66` |
| Locked button | `#D8D2C4`, text `#4D4A43`, outline `#8B867A` |
| Low stock mark | `#C23A3F`, text `#FFFFFF` |

A locked button also has a padlock, so it does not depend on colour alone.

## Fonts
| Font | Used for | Licence |
|---|---|---|
| Baloo 2 Bold | Names, titles, buttons, app names | SIL Open Font License 1.1 |
| Nunito Bold | Descriptions | SIL Open Font License 1.1 |

Both may be used in a game that is sold. Keep the licence text with the font files. They are recorded in [ASSETS.md](../../ASSETS.md). The font files are not in this folder.

## For David
- One of the guests in the game is called Mas Dimas, the same name as the receptionist. Should the guest get another name?
- The Hias button, which appears after the first star, is not drawn here.
