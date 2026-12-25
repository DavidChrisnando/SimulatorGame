# Optional Higgsfield trial

[Back to Jelly’s plan](README.md) · [Record results](notes.md)

Make the Blender fan first. If David has not approved the cost, mark this trial skipped. Keep the room moving either way.

**Start with the standing fan.** The test is whether a generated prop saves time after cleanup and looks right next to the wooden bed. Jelly can complete the full room in Blender without a Higgsfield account. Skip any generation that needs unapproved credits, purchases or a subscription. No separate Meshy or Tripo purchase is needed for this comparison.

| What you need | Suggested workflow |
|---|---|
| Original reference picture | Sketch it, use a reference you own or generate a concept in ChatGPT. Show one item in a clear three-quarter view on white. |
| Exact dimensions, swaps and snapping | Claude and Blender for beds, mattresses, doors, walls, floors and reusable building sections. Try either method for wardrobes. |
| Distinctive shapes | Test Higgsfield on the fan, chair and plant. Later candidates include toilets, reception furniture, signs without text, decorations, Indonesian food, motorbikes and cars. |
| People later | Test a single original character in Blender. Rigging and animation can be tried separately after scale and appearance are approved. |
| Final asset | Blender for editing, pivots, colours, low-poly cleanup and FBX export. Unity for in-game checks. GitHub for sharing reviewed work. |

## Connect Blender if Jelly wants to try it

1. Save open artwork first. Check Blender version. The [official Higgsfield add-on](https://higgsfield.ai/plugins/blender) lists Blender 5.1 or newer. If incompatible, continue in Blender without the add-on.
2. Download the ZIP from that page, leave it zipped and drag it onto Blender. Enable it and sign in yourself. Open a fresh test file. Generation uses the cloud, so start with the text below and keep private project files and screenshots local.
3. **Optional Claude connection.** The Higgsfield Bridge connects to the open Blender scene. If compatible and Jelly wants it, check existing connectors first. For Claude Code, run this once in the art project folder, then use `/mcp` to sign in if prompted. Keep credentials and configuration out of the repository.

   ```sh
   claude mcp add --transport http --scope local higgsfield-bridge https://bridge.higgsfield.ai/mcp
   ```

   For clients with a connector menu use **Higgsfield Bridge** and `https://bridge.higgsfield.ai/mcp`. See the [Claude Code MCP guide](https://code.claude.com/docs/en/mcp). Test by reading the active scene or placing a plain local cube in an empty file. Verify it in Blender. If the bridge is unavailable, Jelly can use the add-on directly and Claude can prepare local Blender Python for cleanup.
4. Choose **3D Model** in the floating toolbar, then Meshy 5 if available. Use a prompt or one authorised object reference. Check the credit quote on Generate, choose one variant and confirm the cost is approved before spending. Insert the resulting editable mesh from the Asset tab. Check that it has geometry from the back as well as the front.
5. Use the fan first. Compare with a simple local Blender version before deciding whether the chair and plant merit more credits. If the fan is expensive or messy, stop the trial and use Blender.

## Ready-to-use prop prompts

Use this style line with each item. Generate each as a separate object.

> Original stylised low-poly object for a casual Indonesian hotel game, clear silhouette seen from above, matte flat colours, softly bevelled edges, simple solid geometry for mobile, one isolated centred object, real-world proportions, no room, ground plane, shadows baked into the object, logos or lettering.

**Standing fan** · `Prop_Fan_01`

> Affordable Indonesian kos standing electric fan. Faded turquoise plastic housing, three broad blue blades, simplified round grille with a few thick spokes, adjustable white pole and a stable circular base. Keep the grille readable at small size. Avoid fine wire mesh.

**Plastic chair** · `Furniture_Chair_Plastic_01`

> Stackable blue moulded plastic chair from a small Central Javanese warung. Slightly curved slotted back, four sturdy tapered legs, shallow seat and a broad rounded rim. One solid blue colour, no cushion.

**Potted plant** · `Prop_Plant_01`

> Small tropical broad-leaf plant for a kampung guesthouse terrace. Six to eight chunky green leaves at different angles in a tapered terracotta pot with a rolled rim. Solid leaf shapes, no transparent cards or individual soil grains.

## Compare and prepare for Unity

- [ ] Inspect all sides and the underside. Keep the source editable. On a copy, remove floating geometry, fix visible holes and reversed faces, simplify dense areas, and check the silhouette again. Replace excess materials with the room palette.
- [ ] Check the [mobile art budgets and FBX settings](../../ART_STYLE.md). Aim for 500 triangles per small prop, 1,500 per furniture item and 5,000 per character. Use one material where possible, two at most, and 512 px textures by default or a 1024 px shared sheet. Verify counts after triangulation. If a generated mesh is hard to simplify, rebuild the silhouette with primitives.
- [ ] Match the model to the room. Use metres, a base-centre pivot, applied transforms and a separate object for the fan so AC can replace it. Check against the bed from the gameplay angle. Store editable sources in `ArtSource/`, with no Blender source files under `Assets/`.
- [ ] For each candidate, record the method, model name, prompt or reference source, credits, minutes of cleanup, triangles, materials and appearance at 640 px. Which method made the better asset per minute? Record third-party sources and commercial-use terms for David to check under the [project rules](../../PROJECT_RULES.md) before inclusion. Leave uncertain assets out of the game.
- [ ] Follow the [Unity conditions](README.md#unity-check-and-handoff). Label any untested result clearly. Report whether the trial was run, skipped or blocked.
