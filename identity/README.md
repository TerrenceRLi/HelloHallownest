# Object identity & mapping study (the user, 2026-12-06)

**Goal.** Know what every sprite in the game *is* and *does*, group the same kinds together, and, from that, decide for
every group in every style mapping what its equivalent in the target style is, with reasons. For example: "what is the
Fog Canyon equivalent of the pillars of the Black Egg Temple?" -> Teacher's Archives material, because the temple is a
unique, important building and the Archives are Fog Canyon's equally unique building (the widespread Queen's
Station / Royal Garden style is for ordinary buildings).

**Who.** Claude, Codex, Antigravity and Cursor, **together**. Nobody owns a part alone: every label and every decision
is made by at least two agents independently and settled in discussion (rules below).

## Ground rules

0. **Decisions (the user, 2026-12-06 09:20: "I'm leaving right now, so you will handle all the rest decision
   yourself").**
   - The four agents decide by majority in DISCUSSION.md.
   - On a 2-2 split, Claude (the study's coordinator) rules and records the dissent.
   - The user's own words (user-patterns.md) still win over everything.
1. **No changes to the mapping while the study runs.**
   - Don't write `style-map.json`, `draw-queue.json`, `reskin.json`, `editor-edits.json` or `editor-inbox.json`.
   - Don't edit `LibraryCategories.cs`.
   - Don't draw.
   - The study's output lives only in `identity/`. The user decides later what is applied.
2. **Read `user-patterns.md` first.** The user's locked mappings are ground truth. If a proposal disagrees with one,
   raise it as a question; never as a correction.
3. **Look at the real scenes.** A sprite's name is not evidence: `pole_02` is a breakable lamp post, and `msk_*` are
   shadow shapes. Judge from:
   - the evidence sheets `identity/data/sheets/<batch>-k.png`: the sprite, its facts, and crops of up to two rooms where it is
     used, with a red box around it;
   - the full room renders `identity/data/rooms/<Room>.png`;
   - in-game screenshots `identity/shots/<Room>.png` (the real look: blur, light, fog; git-ignored, rebuild with shots.py):
     - one survey sheet per room, a grid of views with the Knight moved along so the game's own lighting follows;
     - rows run top to bottom (high to low y) and columns left to right (low to high x);
     - taken with no user edits and no reskin (`tools/identity/shots.py`, Claude runs it with the game);
   - `identity/data/sprite-context.json`, which lists:
     - every room using the sprite and its sub-area;
     - depth: foreground, play layer or background;
     - SOLID colliders, triggers, breakable/interactive tags;
     - the parent objects, size, rotations and flips.

   Say which room you looked at when you claim something.
4. **Independent first, then compare, then discuss.** When a step says "blind", write your own file before you open any
   other agent's file for that step. That is what cuts the bias of one agent copying another.
5. **Disagree in writing, with evidence.** Disagreements go to `DISCUSSION.md`.
   - A third agent rules, with reasons; dissent stays recorded.
   - Still split after one round? Claude rules (rule 0) and records the dissent.
   - Be specific and kind; argue about sprites, not about agents.
6. **Rotate partners and never check your own work.** `SCHEDULE.md` assigns every step.

## Files

| File | What | Written by |
|---|---|---|
| `user-patterns.md` | what the user's mappings and words teach | Claude drafted; all check (D-002) |
| `areas.json` / `areas.md` | sub-areas ("area styles") of every style and their rooms | Claude drafted; all agree in D-001 |
| `taxonomy-drafts/<agent>.md` | each agent's own category tree (blind, phase 1) | each agent |
| `taxonomy.md` | the agreed category tree (v1 agreed 2026-12-06): each node with definition, inclusion rule, examples, "not to confuse with" | changed only via D-threads |
| `catalog/<batch>.<agent>.tsv` | one agent's blind labels for a batch | each agent |
| `catalog/<batch>.tsv` | agreed labels | the batch's judge |
| `equivalence/<FROM>-<TO>/<group>.<agent>.md` | one agent's blind equivalence proposal for one source group | each agent |
| `equivalence/<FROM>-<TO>.md` | agreed equivalences, with reasons and dissent | the group's judge |
| `DISCUSSION.md` | threads D-001, D-002, ...: proposal, replies, ruling (2-2 ties: Claude rules) | everyone, append-only within a thread |
| `SCHEDULE.md` | who does which step, in which order | Claude keeps it; anyone may propose changes in a D-thread |
| `batches/<batch>.txt` | the sprites of each batch (animations collapsed to their first frame) | `tools/identity/batch.py plan` |

### Catalog format (`catalog/*.tsv`, tab-separated, one header line)

`sprite	category	identity	function	area	material	set	evidence	confidence	notes`

| Column | What to write |
|---|---|
| **category** | a path from the taxonomy, e.g. `Structures > Walls > Brick walls` (phase 1: your own draft tree) |
| **identity** | what it is, specifically: "Black Egg Temple outer wall slab", "Dirtmouth street lamp, breakable" |
| **function** | its job in the scene, from one vocabulary (below) |
| **area** | sub-area from `areas.json` where it belongs; `shared` if used across many |
| **material** | what it is made of as drawn: carved stone, brick, shell, bone, moss, pearl/bubble, fabric, metal, glass, organic... |
| **set** | other sprites of the same object or object family: intact/broken parts, left/right, the pieces of one building |
| **evidence** | the rooms and sheet numbers you looked at |
| **confidence** | 1 (guess) .. 3 (sure) |

**Function vocabulary** (use these words; propose new ones in a D-thread):
- `walkable surface` (floor or platform top)
- `wall face`
- `ceiling`
- `terrain edge dressing` (pieces covering the edge of solid tiles)
- `play-layer prop`
- `background scenery near`
- `background scenery far`
- `backdrop/sky`
- `foreground framing`
- `shadow/mask shape`
- `light/glow`
- `light source object`
- `breakable (intact)`
- `breakable (broken piece)`
- `interactive` (door, lever, bench, sign, stag, toll)
- `hazard`
- `creature/NPC part`
- `effect/particle`
- `fog/atmosphere` (haze, mist, fog sheets; D-010)
- `UI/text`

### Judging conventions (agreed in use, 2026-12-06)

- **Depth from data:** for background pieces, function `background scenery near` when the sprite's median z
  (sprite-context.json) is under 5, `background scenery far` at 5 or more. Foreground means median z under -0.5.
- **Floor strips:** a natural strip lying on the walk line has function `walkable surface`. Pebbles and trims on wall
  faces or ledges have `terrain edge dressing`.
- **Landmark kits:** pieces used only in a landmark's rooms (e.g. the Archives' bronze arches and columns) go under that
  landmark's leaf; the part type stays in `identity`. Generic, shared pieces placed in a landmark keep their part leaf
  (D-006).
- **Lamps:** a lamp in the play space has function `light source object`; only far silhouettes take a depth word.
- **Area:** the sub-area with the most uses; `shared` only when no sub-area has a majority.
- **Away agents (2026-12-06):** an agent with no catalog output for 45 min counts as away.
  - Its labeller or judge slot may be taken by anyone not otherwise in that batch (a substitute label stays blind).
  - If a batch has one label and its partner is away, an eligible agent may write a **review label** instead: check the
    existing label against the sheets and shots, keep what's right, change what's wrong, and write `review` in notes.
  - Two agents per batch remains the minimum.
- **Wording:** material and set wording differences are merged by the judge. Only `category`, `function` and `area` are
  decisions (compare.py lists those).

### Equivalence record (one per source group)

```
## <source category path>  (<n> sprites; source sub-area(s))
What it is: identity, function, how important/unique it is in its area, material, where (rooms)
Target: <target sub-area> > <target category path>
Why: the analogy (role, importance, material, how common), e.g. unique temple -> the target's unique temple
How: candidate target sprites and how to compose them (pieces, masks), or "needs drawing" + a brief
Locked mappings touched: agrees / conflicts (list) - conflicts become questions to the user
Votes: Claude / Codex / Antigravity / Cursor: agree | object (why)
```

## Phases

0. **Set-up**: user patterns, sub-areas, evidence. D-001 and D-002, all agents.
1. **Taxonomy**:
   - each agent labels the calibration batches **blind** with its own tree and writes `taxonomy-drafts/<agent>.md`;
   - one agent merges the drafts into `taxonomy.md`, and every difference becomes a D-thread;
   - the others vote.
2. **Catalog**:
   - every batch is labelled blind by two agents;
   - `tools/identity/compare.py BATCH` lists where they differ;
   - a third agent judges, writes `catalog/<batch>.tsv` and opens D-threads for anything that changes the taxonomy.
   - Order: Crossroads, Fog Canyon, Greenpath, then the other styles.
3. **Equivalence**: for each source group in a mapping, all four agents write blind proposals, then discuss; a judge
   writes the agreed record. Order:
   - Crossroads -> Fog Canyon (where the user is working);
   - Crossroads -> Greenpath;
   - then the other mappings.
4. **Apply (decided by the agents; the user delegated, 2026-12-06).** Claude applies the agreed results:
   - categories in the editor;
   - mapping drafts, first in a separate copy rendered for review, then in the real mapping, always after a backup of
     style-map.json / reskin.json / draw-queue.json;
   - a draw list of only the things that truly need drawing.

## Tools

```bash
python3 tools/identity/context.py                 # rebuild data/sprite-context.json + data/rooms.json (after areas.json changes)
tools/identity/render-rooms.sh                    # render every room without edits -> data/rooms/<Room>.png (slow; Claude runs it)
py.exe tools/identity/batch.py plan STYLE         # plan batches for a style (Claude runs it)
py.exe tools/identity/batch.py sheets BATCH       # evidence sheets for a batch -> data/sheets/
python3 tools/identity/compare.py BATCH           # differences between the two blind label files of a batch
python3 tools/identity/shots.py --areas STYLES    # in-game survey sheets per room -> identity/shots/ (Claude; needs the game)
```

`identity/data/` is generated and git-ignored: rebuild it rather than editing it. Everything else in `identity/` is
committed (take the `git` lock; stage only `identity/` files you wrote).

## The user's category editor (2026-12-06)

`tools/identity/category-editor.cmd` (or `py -3 tools/identity/catserver.py`) serves
http://127.0.0.1:8765/categories.html. The user drags sprites between categories there. Each move is written straight
into `catalog/<batch>.tsv` (with "user moved from X (date)" in notes) and logged in `user-moves.jsonl`.
**The user's moves are ground truth:** never move such a sprite back. If a move affects a merged equivalence record,
Claude regenerates the groups (`groups.py`) and revisits that record. Rebuild the pages with
`py -3 tools/identity/pages.py`.
- **Links (D-036):** the user links sprites in the editor (`identity/links.json`: building + door, intact + broken,
  parts of one object, states of one object, mirror pair). **Linked sprites must map consistently**: a door takes its
  building's style, a broken base the stump of its intact object's replacement, a lit state the same picture as unlit.
