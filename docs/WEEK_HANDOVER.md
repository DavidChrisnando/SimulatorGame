# This week: Jiliani and her Claude continue

**From 27 December 2026 until about Saturday 2 January 2027.** David's Claude has reached its weekly limit. Until David's side is back, this page goes before other documents where they differ. The tasks themselves are in [PARTNER_TASKS.md](PARTNER_TASKS.md).

**Start with:** "I'm David's partner. Switch to main, get today's version and help me play it." Later, "what's next?" is enough.

## Order for the week
1. **T-41** Play the newest version (`main`, game 8cdbe73). Write down faults and impressions.
2. **T-45** The full test in Unity, if the laptop manages it.
3. **T-42** Hotel sign and reception desk.
4. **T-43** Drawings of the last screens.
5. **T-44** Lighter sitting guests.
6. **T-40** Read the new words, also `warung.customer.2` and `.3`, the neighbours' stories (`quest.`) and `clinic.`.
7. **T-46** Only if time is left: Bu Tini and Mas Ujang.

## Rules for the week
- **One branch and one pull request for each task,** named `partner/<task>`. Claude asks before uploading.
- **Nothing is merged into `main`** until David's side is back, unless David says otherwise. Don't wait for it: the next task may start from one of her own open branches. Say so in the pull request.
- **Small, clear faults may be repaired** by her Claude this week, also in `Assets/_Game/Scripts`, `Assets/_Game/Tests` and `Texts.txt`. One fault for each branch (`partner/fix-<fault>`) and pull request, with a test where it makes sense. Let Unity compile and run the matching tests first, and say what was tested.
- **Only write it down** if the cause isn't clear, or the repair is large or needs the `Neighbourhood` scene, Build Neighbourhood, `Packages` or `ProjectSettings`.
- **These wait for David:** prices, stars, hotel size, new areas, buying anything and publishing. Pull request 37 (longer cleaning) also waits for David's answer.

## If the game doesn't start
Copy the red lines from the Console first. Close Unity, commit any unsaved work, then run `git switch -c partner/way-back 7c3e0bd` and open the project again. That version passed every test. `main` stays as it is. Before playing the older version, copy the saved game as in step 6 of T-41.

**Already known:** puddles are almost invisible at night. David's side repairs that.

## For David's side on return
- [ ] The full test, if T-45 has no result yet. Expected: Edit 535, Play 254.
- [ ] Jiliani's pull requests and the faults in `docs/playtests/`. Put the models of T-42, T-44 and T-46 in the scene.
- [ ] David's answer on pull request 37.
- [ ] Night puddles.
- [ ] A test on a real phone.
- [ ] Remove this page and its links in CLAUDE.md, SESSION_HANDOFF.md, TASKS.md and PARTNER_TASKS.md.
