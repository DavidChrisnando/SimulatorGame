# Specialist team

Eight Claude Code specialists help with the game. Their settings are in `.claude/agents/`, one file each. This page has the rules they share. The person's own Claude session is the lead agent, the **Game Director**.

| Specialist | Model | Ask it for |
|---|---|---|
| `graphics-lighting` | Opus 5.6 | Light, shadows, shaders, evening and night mood |
| `gameplay-engineer` | Opus 5.6 | Rules, guests, staff, expansion, what the owner can do |
| `ui-ux-designer` | Sonnet 5.6 | Main screen, phone, conversations, icons, feedback |
| `environment-designer` | Sonnet 5.6 | Yard and street, plants, paving, where models go |
| `audio-engineer` | Sonnet 5.6 | Sounds, ambience, volume, what is missing |
| `performance-engineer` | Opus 5.6 | Draw calls, memory, frame rate, battery, measuring |
| `qa-tester` | Sonnet 5.6 | Tests, causes of bugs, older saves, judging pictures |
| `economy-designer` | Sonnet 5.6 | Prices, wages, demand, pace, simulations |

## What only the lead does
- Talks to David or Jiliani, chooses the tasks and decides between opposite advice
- Controls Unity: compiling, Build Neighbourhood, tests, Play mode and pictures
- Changes scenes, prefabs, `Assets/Settings`, `ProjectSettings`, `Packages`, and `.meta` files that Unity wrote
- Changes `Data/Texts.txt`, because every part of the game uses it and Jiliani leads the words
- Joins the work, pushes it and handles pull requests

A small script, `.claude/hooks/specialist-guard.sh`, stops specialists from controlling Unity, pushing and joining branches. It is a safety net and reads only the text of a command. Everything else here is a rule they follow, not a lock.

## When to use a specialist
- **Do it yourself** when it is one small change, or when the parts depend on each other.
- **Use one** when the task fits one area and needs a lot of reading or a fresh look.
- **Use two or three at once** only when their files don't overlap and none needs another's result.
- **Never more than three at once.** Each one uses the same subscription limit, and Opus uses it fastest. Never start the whole team for one task. Specialists don't start helpers of their own.
- Near a usage limit, start no new specialist. Save the finished work first.

## Before starting them
1. Commit everything. Note the commit that all of them start from.
2. Write down which files each one may change. **One file has one writer.** If two need the same file, they work one after the other, or the lead makes the change.
3. Give each one these six things:
```
Task:           what to do, and why
Kind:           review (change nothing) or change
Folder, commit: where to work, and the commit it must see
May change:     the exact files
Done means:     what must be true, on top of its own list
Don't touch:    what others are working on now
```

**Files with the most conflicts:** `NeighbourhoodGenerator.cs`, `ScreenGenerator.cs`, `PhoneScreen.cs`, `GameScreen.cs`, `HotelGame.cs` and `EconomyConfig.asset`. Each has one owner, named in the specialist's file. Check open pull requests and other threads for the same files too.

## Separate copies
- A review works in the normal folder, because it changes nothing. Afterwards the lead checks with `git status` that this is true.
- When two or more specialists change files at the same time, each gets its own worktree: ask for `isolation: worktree` when starting it. `.claude/settings.json` makes these copies start from the commit the lead is on. The usual start would be `main`, which doesn't have the game yet.
- Never open a worktree in Unity. It would build a second Library of several gigabytes, and David's Mac has 8 GB of memory and little free space.
- Models and pictures come through Git LFS. If one is a tiny text file in the worktree, run `git lfs pull` there.

## Bringing the work together
1. The specialist commits in its worktree and reports. It doesn't push.
2. The lead reads the change, then merges one specialist's work at a time.
3. After each merge the lead compiles in Unity and reads the Console. Then come the tests that the report names.
4. For anything visible, follow [VISUAL_CHECKS.md](VISUAL_CHECKS.md).
5. The full test run comes once, at the end of the batch.
6. If something fails, only the owner of that file corrects it.

Without a connection to Unity, stop after step 2 and call the work "written, not tested".

## Protected work
- Jiliani's branches (`partner/*`), `ArtSource`, `.blend` files, exported models, portraits and palettes. Nobody on the team changes, moves or re-exports them. Requests go to her.
- Objects placed by hand in a scene
- Saved games on either laptop
- The Unity version. No purchases, no paid usage, no merging into `main` without David's yes

## The report of a specialist
```
Result:      one or two sentences
Commit seen: the commit, and the worktree branch if there is one
Files:       what changed, or "review, nothing changed"
Findings:    most important first, each with file and line
Checked:     how, and where each number comes from
Not checked: everything that needs Unity, a phone or a person
For the lead: tests to run, pictures to take, settings and words to change
```
Keep it under 700 words unless the task asks for more.
