# The hotel yard (T-36)

**Approved by Jiliani on 26 December 2026.** Looked at in a test game on Jiliani's Mac, by day and in the evening. Solid plants (colliders) and the yard with three-star decoration are not tested.

## Choices
1. **Paving: grey stone in Semen `#BDB7AB`,** the way it is in the game now. The orange leaves that Sari sweeps, the red roofs and the red carpet stand out better on grey than on red brick.
2. **Pots: all eight places stay,** with the same clay pot everywhere, so the yard looks calm. The two new plants bring the variety.

## The plants
![The banana plant, the terrace pot for scale, and the flower bed](yard-plants.png)

| File | Size (metres) | Triangles | Materials |
|---|---|---|---|
| Prop_BroadLeafPlant_01, a young banana plant with a small one beside it | 1.32 x 1.35 x 0.98 high | 492 | Hijau Botol, Kayu Tua |
| Prop_GroundCover_01, a low bed with yellow flowers | 1.01 x 0.49 x 0.17 high | 375 | Hijau Botol, Kuning Papan |

- No new colours: all three are already in the shared colour picture.
- The pivot is at the middle of the base. The leaves of the banana plant reach about 0.7 m to each side, so it needs a corner or a place along the fence, away from where people walk.
- Places that looked good in the test game (world x, z and turn in degrees):
  - Banana plant: (-2.7, 4.75, 0) beside the breakfast display and (6.28, 4.75, 0) in the corner near the reception.
  - Flower bed beside Kamar 2: (2.3, 10.3, 90) and (2.3, 11.35, 270). Move both about 0.4 m back, because the first one sticks out past the front wall there. That move is a suggestion and not tried yet.
- Places that don't work: flower beds behind the front fence can't be seen from the normal camera, and on the west fence they stand on the way to door 3.
- `yard_plants.py` builds both plants and the picture.
