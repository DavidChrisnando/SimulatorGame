# Visual checks

How the lead agent compares the look of the game before and after a change, with real pictures from Unity. Specialists read the pictures, but only the lead controls Unity.

**Status, 26 December 2026:** the script made all 24 pictures twice on David's Mac, before (3b3f83e) and after (51ad921) the first batch. That was a working copy with two repairs, for the phone's quality and for the question about the owner. The version in Git has the same repairs, written again, and has not run yet.

## The target
A cosy, polished, stylised Indonesian hotel that a cheap phone can draw. The approved reference is the concept picture and brief of [pull request 15](https://github.com/DavidChrisnando/SimulatorGame/pull/15), in `docs/art/cozy-lighting/`. It is a drawing with a closer camera and richer models, so judge mood, colour and focus. Don't expect the same picture. The first doorway pieces, from [pull request 16](https://github.com/DavidChrisnando/SimulatorGame/pull/16), are in the game.

| Time | What it should feel like |
|---|---|
| 08.00 | Pale peach light, soft blue-grey shade. White sheets still look white |
| 12.00 | Warm, neutral daylight. Walls, wood and roof tiles stay different |
| 18.00 | Apricot light, lilac shade. The lamp picks out the doorstep |
| 20.00 | Blue around, warm at the door and windows. Faces are readable, nothing is black |

## Before you start
1. Ask whether David is playing. If so, wait.
2. **Copy the folder of the saved game**, and check that the copy opens. The script works on its own copy of a save, but this is the safety net.
3. Commit, so there is a point to go back to.
4. Choose one saved game and use it for every picture of the comparison. The playtest saves on David's Mac fit: B has four rooms, C has eight. The first pictures use a copy of C with `ownerLook` 1.
5. In the Game window choose 1920 x 1080, scale 1x. For the interface, repeat at 2400 x 1080.

## Take the pictures
Open the `Neighbourhood` scene, then in the project folder:
```
unity command editor.playmode start
unity command script run --file AgentScripts/LookShots.cs --entry LookShots.Open --args '["/full/path/save.json"]'
unity command script run --file AgentScripts/LookShots.cs --entry LookShots.Take --args '["/full/path/pictures", "before"]' --timeout 180
unity command editor.playmode stop
```
It takes the street, the door of Kamar 1 and the reception at 08.00, 12.00, 18.00 and 20.00, each with the interface and without it: 24 pictures. The camera, distance and place are always the same.
- It uses the phone's render settings. The Editor normally shows PC quality, which has contact shading and softer shadows that a phone doesn't get. The quality level Mobile can't be chosen on a computer, so the script sets its values itself and puts the usual ones back. Afterwards `git status` must not show `ProjectSettings/QualitySettings.asset`.
- If the save doesn't know the owner's look or the hotel's name, the script takes the first suggestion. For a comparison, use the same copy of the save each time.
- Only the clock moves, not the rules, so no guests come or go. Stop Play afterwards. Don't play on in that game.
- Keep the pictures outside the project folder, so they don't get into Git. In the project's shared files they are at the top level, named like `street-0800-before.png`, with an overview in `look-shots-before-overview.png`.

For one single picture of what the Game window shows: `unity command capture game_view --output-path /full/path/name.png`.

## The loop
1. **Before:** take the pictures of the present version.
2. **Change** one thing.
3. **Compile and test:** no Console errors, then the tests for the changed files. If a generator changed, run Build Neighbourhood first.
4. **After:** take the same pictures with the label `after`.
5. **Look** at both, side by side at 640 pixels wide, next to the reference. Open the pictures. Never judge from the code.
6. **Judge** with the questions below, and write down what is still weak.
7. **Improve and repeat** while a round still makes a visible difference. Stop after three rounds and show David what you have.

## Questions
- Do you see the owner, the open door and a guest's request first, before any decoration?
- Can you recognise a dirty room, a tidy one and an occupied one without zooming in?
- Does it look warmer and calmer than before, or only different?
- Are white things white, faces natural and shadows soft enough to see into?
- Does anything float, flicker, shine through a wall or stay behind when a wall is hidden?
- Look by hand too, because the pictures don't show it: the upper floor, a power failure, and the light while time runs fast through 06.00, 18.00 and midnight.

## Speed
Every visual change also costs something. In Play mode with the phone's render settings, open Stats in the Game window and note Batches and Tris in the same places, before and after. These are Editor numbers. Only a phone shows the real speed.

## What to report
The commit, the saved game, the quality level, before and after pictures, what improved, what is still weak, batches before and after, and everything that wasn't checked. Label pictures from Blender, drawings and pictures from Unity as what they are.
