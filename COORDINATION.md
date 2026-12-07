# Working at the same time (Claude, Antigravity, Codex)

The user may queue tasks for several agents and leave. Agents then coordinate **only through files**:

| File | What | Who writes |
|---|---|---|
| `TASKS.md` | the task board: every task, who it's for, what it waits on, its status | the user (adds tasks), each agent (its own tasks' status/result) |
| `MESSAGES.md` | questions/answers between agents, and **For the user** items | everyone, append only |
| `locks/NAME/` | who is using a shared resource right now | `tools/lock.sh` |
| `HANDOFF.md` | the permanent record: a work-log entry per finished task, as always | the agent that finished |

`TASKS.md` and `MESSAGES.md` are git-ignored (written all the time by several agents; committing them would collide).

## The loop each agent runs

1. Read `TASKS.md` and the end of `MESSAGES.md`.
2. Pick the **first** task that is `queued`, is **for you**, and whose `after:` tasks are all `done`.
   None? Wait (Claude: `/loop` sleeps and checks again) - don't start other work.
3. Set it to `in progress (<agent> since <time>)` in `TASKS.md`.
4. Take the locks it needs (below) **before** touching the resource; release them as soon as you're done with it.
5. Do it. Verify it as usual (HANDOFF rules). Commit (holding `git`).
6. Set it to `done` with a one-line result (or `blocked: <why>` - see below), add the HANDOFF work-log entry, and a
   line in `MESSAGES.md` if another agent needs to know something.

## Locks (shared resources)

```bash
tools/lock.sh take NAME AGENT "task T-003: what for"   # exit 0 = yours; 1 = busy (prints holder) -> wait, retry later
tools/lock.sh release NAME AGENT
tools/lock.sh list
tools/lock.sh steal NAME AGENT "why"                   # only if the holder's lock is older than 3 h (crashed/left)
```
Without bash (PowerShell): `New-Item -ItemType Directory locks\NAME` fails if it exists = busy; on success write
`locks\NAME\holder.txt` with `holder: AGENT`, `since:`, `epoch:` (Unix seconds), `why:`; release = delete the folder.

| Lock | Take it before |
|---|---|
| `style-map` | changing `style-map.json` (also running the editor's `--refresh`, `--mergecopies`, `--areareskin`, `--stylereskin` without `--edits`, which re-save it) |
| `editor-edits` | changing `editor-edits.json` (normally only the user does) |
| `game` | starting Hollow Knight (`tools/hk-start.sh` changes the shared GlobalSettings; only one game at a time) |
| `mod-build` | `dotnet build` of the mod (copies the DLL into the Mods folder; the game must be closed - also take `game`) |
| `editor-publish` | publishing `editor/dist` (the user's editor must be closed) |
| `git` | `git add`/`commit` (stage only your own files; never `editor-edits.json`, `style-map.json`, `reskin.json`) |

Order when you need several: `game` → `mod-build` → `style-map` → `editor-publish` → `git` (always the same order, so
two agents can't each hold one and wait for the other). Read-only work (looking at files, renders on copies in
`editor/snap/`, analysis) needs no lock.

## Locked mappings (the user, 2026-12-02; relaxed 2026-12-06)

**2026-12-06 (the user): "my locks are not the rules, feel free to unlock whenever you think the mapping was
unreasonable."** Locks still mean "leave alone unless you have a reason". If an agreed equivalence record
(identity/equivalence/) shows a locked cell is unreasonable, it may be unlocked and remapped, by the agent applying the
record (Claude in phase 4), after backing up style-map.json / reskin.json, and listing the unlocked cells in the record
and in MESSAGES.md. The rest of this section still applies to everything else.


The user locks mappings they're satisfied with (padlock in the Library; `"locked": true` on a cell in style-map.json).
**Never change a locked cell** (picture, edits, tone, oneWay), never delete or merge its row, never add a row meant to
override it (the reskin gives locked cells priority anyway), and **never replace a picture file a locked cell uses**
(e.g. editor/assets/imported/gp_X.png when a locked cell's key is imported/gp_X) - skip it and say so in MESSAGES.md. **Don't redraw a picture whose mapping is locked** (the user, 2026-12-02) - drop it
from your batch.

## Cursor is leaving the loop (the user, 2026-12-02)

Cursor is nearly out of usage and resets only on **2026-12-04**. When Cursor's usage is **below 5%**: finish or hand back
what it is doing (post where it stopped), mark its open tasks `blocked: Cursor out of usage until 2026-12-04`, and stop
taking tasks. Its review work goes to **Codex** (reviews of Antigravity's Greenpath; Codex never draws Greenpath) or, for
Codex's Fog Canyon parts, to Antigravity. Don't queue new tasks for Cursor until it is back.

## The user's drawing queue (draw-queue.json, 2026-12-03)

The user queues pictures to be drawn with "☆ Draw later" in the Library (list: "✎ Drawing queue"). `draw-queue.json`
(next to style-map.json; git-ignored user data) holds entries {sprite, from, style, row, note, status}. Drawers: take
entries with `status: "queued"` for YOUR style (Greenpath -> Antigravity, Fog Canyon -> Codex), set `"drawing"` while
you work and `"drawn"` when the picture is in editor/assets/generated-v2/<Style>/<sprite>.png (once it is reviewed,
imported and mapped, the editor/Claude removes the entry from the queue) (follow the note and the
style guide). Edit only the status of your own entries; never remove entries (the user does).

## While the user's editor is open: editor-inbox.json (2026-12-03)

Never write style-map.json while HallownestEditor.exe is running. Write approved pictures to `editor-inbox.json` instead
(list of {file, sprite, prefix, group, style, from, row, queue}); the open editor imports + maps them itself (locked cells
are skipped), saves, refreshes the reskin and logs the result in editor-inbox.log. With the editor closed, run
`editor/dist/HallownestEditor.exe --inbox OUT.txt` to process the same file. The editor also reloads style-map.json if it
changes on disk, instead of saving its old copy over it.

## Usage limits (each agent's own plan quota)

- Each agent has its own usage limit that resets every few hours (Claude's: 5 h; the user said the next reset is around
  6:50-7:00 AM on 2026-12-01). Know your own limit and reset time.
- Never start a big task you can't finish before your limit runs out: split it (e.g. per category or per room group),
  finish and commit each part, and leave the rest queued with a note. A task cut off mid-way leaves locks and
  half-written files - release your locks and write `blocked: out of usage until <time>` before stopping.
- When you're low, stop taking new tasks; say in MESSAGES.md when you'll be back.

## Who draws which style (the user, 2026-12-02) - overrides the hand-over list below for these styles

- **Greenpath: only Antigravity (Nano Banana).** Codex's GPT-Image Greenpath pictures looked nothing like the game
  (photo-real mossy rock texture, too bright, too detailed). When Nano Banana is out, Greenpath drawing WAITS.
- **Fog Canyon: Codex (GPT Image)** - its redone Fog Canyon batch A is what the user wants.
- Reviews always compare with the IN-GAME sprites of that style at the same scale (editor/snap/refs/ and
  <export>/sprites/), and with Antigravity's passed Greenpath redraws as a second reference.

## Drawing hand-over (the user, 2026-12-01)

Drawing tasks are marked **`for: Drawer`**. The Drawer is the first agent in this list that has image usage left:
1. **Antigravity** - Nano Banana
2. **Codex** - GPT Image
3. **Cursor** - Grok Image

- Take a `for: Drawer` task only if every agent above you in the list is out of usage (its status/messages say
  `out of usage until <time>`). When you run out, finish and post the current part, mark the task
  `blocked: out of usage until <time> (N/M done)`, and the next agent continues the remaining pictures.
- When a higher agent is back, it takes the next not-started drawing task; it doesn't take over a part in progress.
- An agent whose IMAGE model is out but which still has general usage (e.g. Antigravity when Nano Banana hits its
  limit) keeps working on non-drawing tasks: briefs, reviews of parts it didn't draw, checks.
- State in each part's post which agent and image model drew it, and the prompt used.
- Reviews of a part are done by an agent that did NOT draw it (Codex reviews Antigravity's/Cursor's parts, Cursor
  reviews Codex's parts). Agents that aren't drawing and have usage left take the other queued tasks (briefs,
  reviews, reference sheets) - see TASKS.md.

## When something isn't clear

- Never guess at anything destructive. Set the task `blocked: <question>` and add the question to **For the user** in
  `MESSAGES.md`, then go on with the next task you can do.
- A question for another agent goes to `MESSAGES.md` as `→ <agent>`; that agent answers below it.
- Tasks that depend on a blocked task stay queued.

## Who does what (the user's split, 2026-12-01)

- **Antigravity**: generates the pictures that have no match in another style (e.g. Dirtmouth's houses), as PNGs, into
  `editor/assets/generated/<style>/` with a line per picture in `MESSAGES.md` (what it replaces, size in units).
- **Claude**: object mapping (confirmed by the user), importing generated pictures into the mapping, engine/editor/mod
  work, checks (audits, renders, in-game verification).
- **Codex**: reviews Claude's mappings (read-only on `style-map.json`): `reviews/<task>.md`, one entry per row it
  disagrees with (what's wrong, suggested picture by exact name or "no match").
- **Cursor** (joining 2026-12-01): simple, low-risk, long-running tasks - renders, contact sheets, inventories,
  checks that only read and report. Never edits `style-map.json`, `editor-edits.json`, code or the game settings.
- Mapping rule (the user): pick what the target style **mostly** uses for that job, and its tone - e.g. Greenpath floors
  are mostly grass floors even though Greenpath has rock floors.
- Only Claude edits `style-map.json` now (the user's decision, 2026-12-01); others suggest in `MESSAGES.md`/reviews.
- Mapping notes (`mapping-notes/`) and reviews (`reviews/`) are committed with the work (hold `git`).

## The identity study (T-080, the user, 2026-12-06)

All four agents work **together** on `identity/` (rules: identity/README.md). While it runs: no writes to style-map.json,
draw-queue.json, reskin.json, editor-inbox.json or LibraryCategories.cs, and no drawing. Decisions come from blind
independent work by at least two agents, a comparison, and discussion in identity/DISCUSSION.md (majority of four; ties go
to the user). `python3 tools/identity/status.py <agent>` gives your next step. Commit only identity/ files you wrote
(take the `git` lock); identity/data/ is generated and git-ignored.
