# David · Unity lighting

[Shared concept image and comparison shots](README.md) · [Jiliani’s models](jiliani-art.md)

**First step for David’s Claude** — Capture the current Kamar 1 from the street at noon and 18.00 with the same camera. Then compare a lighting-only pass. Use the current validated scene and a protected copy of the save. Keep development off main. This is a proposal for review, with no implementation or test result implied.

## Use what is already there

Checked against [PR #1 at f20cefc](https://github.com/DavidChrisnando/SimulatorGame/tree/f20cefc62c73ac091266f23cbdecd5e6c75e6890). Confirm the latest branch before editing.

| Where to look | What to try |
|---|---|
| [DayLight.cs](https://github.com/DavidChrisnando/SimulatorGame/blob/f20cefc62c73ac091266f23cbdecd5e6c75e6890/Assets/_Game/Scripts/Gameplay/DayLight.cs) | Keep the existing clock and interpolation. Warm the late-afternoon sun and cool the fill slightly. Let the blue settle by 19.30. Keep the 00.00 and 24.00 keys identical. |
| [NeighbourhoodGenerator.cs](https://github.com/DavidChrisnando/SimulatorGame/blob/f20cefc62c73ac091266f23cbdecd5e6c75e6890/Assets/_Game/Scripts/Editor/NeighbourhoodGenerator.cs) | The sun starts with hard shadows. Compare gentler shadow strength and a low-cost soft setting. Test the existing Sun too, because the creation callback only runs for new objects. Keep hand edits intact. |
| [Mobile rendering profile](https://github.com/DavidChrisnando/SimulatorGame/blob/f20cefc62c73ac091266f23cbdecd5e6c75e6890/Assets/Settings/Mobile_RPAsset.asset) | Soft shadows are disabled here. Test a temporary profile with low-quality soft shadows, the same 1024 shadow map and one cascade. Keep a cheaper fallback with softer contrast if the phone struggles. |
| [NightLamps.cs](https://github.com/DavidChrisnando/SimulatorGame/blob/f20cefc62c73ac091266f23cbdecd5e6c75e6890/Assets/_Game/Scripts/Gameplay/NightLamps.cs) | Reuse the existing 18.00–06.00 hours and power-outage rule. A lit material brightens the bulb. A separate soft patch on the step gives the impression of light reaching the ground. |

## Order of work

1. **Shape the daylight.** Use one directional sun. Try a lower angle from the side in the evening so the roof, pots and chair cast readable shadows. Preserve detail under the eaves. If moving shadows shimmer, keep the sun angle fixed and use colour and strength alone.
2. **Make the doorway inviting.** Test a small warm lantern to the left of the door, clear of the AC and plaque. Use one shared unlit material for the bulb and one restrained, feathered amber patch for the step. Keep the light tight. Avoid a real light per room, full-screen bloom and layers of transparent glow. Attach the fixture to the finished front so the cutaway hides it. Check the patch against every terrace finish, especially upstairs.
3. **Ground the objects.** Compare soft contact shading at the foot of the bed, planters and reception counter. Prefer subtle vertex colour or a shared texture for fixed contact marks. Nothing should stay behind when furniture moves. Keep walls cream and the HUD neutral.
4. **Keep the game legible.** Check occupied, reserved, cleaning and repair states. Preserve the room entrance interaction, guest and staff paths, room number and separate review and star indicators. A power failure must turn electric lights and their pools off. The owner should still be able to walk to a repair.
5. **Compare before scaling.** Review with Jiliani at normal gameplay distance. Reuse the same shared materials for additional rooms only after Kamar 1 passes.

## Checks before adoption

- [ ] Verify sunrise, sunset, fast-forward, pause, midnight, save/reload and power loss/recovery. Look for brightness jumps.
- [ ] Test an unbuilt room, construction, completed room, upstairs gallery and a hidden front. Check for floating lights, flicker, light through walls or misplaced contact shadows.
- [ ] Inspect imported meshes and full Unity-generated .meta files in a fresh checkout. Check the Console, room visibility tests and the existing full-hotel drawing test.
- [ ] Compare the exact same idle and busy eight-room saves before and after on the same device. Record frame time, batches, memory and temperature after a sustained run. The target is stable 30 fps on the intended lower-end Android phone, with 60 optional.
- [ ] The December 24 handoff recorded 429 batches for a three-star save and 543 for a busy eight-room save in the Editor with phone settings. Remeasure on the chosen build. Editor numbers cannot establish Android performance.

If the phone misses budget, remove glow layers first and compare shadow settings. Keep the warm palette and clear silhouettes. No new rendering package, paid assets or replacement camera is required for this experiment.
