# Schedule (identity study) - see README.md for the rules

Status is not written here: it comes from the files (`python3 tools/identity/status.py AGENT` says what you do next).

## Phase 0 - set-up (all four, now)

- **S0.1** Read README.md, user-patterns.md, areas.md. Reply in DISCUSSION.md **D-001** (sub-areas: wrong rooms, missing
  sub-areas, which rooms are the hot spring / stag station / arenas / No Eyes / Stone Sanctuary / Lake of Unn / Overgrown Mound -
  look at data/rooms/<Room>.png) and **D-002** (user patterns: anything wrong or missing - look at the locked cells yourself).

## Phase 1 - taxonomy (all four, blind)

- **S1.1** Label `batches/Calibration.txt` (60 sprites, sheets `data/sheets/Calibration-*.png`) with YOUR OWN category tree:
  write `taxonomy-drafts/<you>.md` (the tree, each node: definition, inclusion rule, 2+ example sprites, not-to-confuse-with)
  and `catalog/Calibration.<you>.tsv`. Blind: don't open other agents' drafts or tsv until both of yours are committed.
- **S1.2** (after all four S1.1) **Cursor** merges the four trees into `taxonomy.md` v1 and opens one D-thread per real
  difference (which split, which name, which level). Everyone votes in each thread; majority of four decides, 2-2 goes
  to **For the user**. Cursor marks `taxonomy.md` 'v1 agreed' when no thread is open.

## Phase 2 - catalog (after taxonomy v1)

Each batch: the two labellers write `catalog/<batch>.<agent>.tsv` blind; then the judge runs
`python3 tools/identity/compare.py <batch>`, settles every difference (asking the labellers in a D-thread when unsure)
and writes `catalog/<batch>.tsv`. A taxonomy change found on the way = a new D-thread, not a silent edit.

| batch | labellers | judge |
|---|---|---|
| Crossroads-01 | Claude, Codex | Antigravity |
| Crossroads-02 | Antigravity, Cursor | Claude |
| Crossroads-03 | Claude, Antigravity | Codex |
| Crossroads-04 | Codex, Cursor | Claude |
| Crossroads-05 | Claude, Cursor | Codex |
| Crossroads-06 | Codex, Antigravity | Claude |
| Crossroads-07 | Claude, Codex | Cursor |
| Crossroads-08 | Antigravity, Cursor | Codex |
| Crossroads-09 | Claude, Antigravity | Cursor |
| Crossroads-10 | Codex, Cursor | Antigravity |
| Crossroads-11 | Claude, Cursor | Antigravity |
| Crossroads-12 | Codex, Antigravity | Cursor |
| Crossroads-13 | Claude, Codex | Antigravity |
| Crossroads-14 | Antigravity, Cursor | Claude |
| Crossroads-15 | Claude, Antigravity | Codex |
| Crossroads-16 | Codex, Cursor | Claude |
| Crossroads-17 | Claude, Cursor | Codex |
| Crossroads-18 | Codex, Antigravity | Claude |
| Crossroads-19 | Claude, Codex | Cursor |
| Crossroads-20 | Antigravity, Cursor | Codex |
| Crossroads-21 | Claude, Antigravity | Cursor |
| Crossroads-22 | Codex, Cursor | Antigravity |
| Crossroads-23 | Claude, Cursor | Antigravity |
| Crossroads-24 | Codex, Antigravity | Cursor |
| Crossroads-25 | Claude, Codex | Antigravity |
| Crossroads-26 | Antigravity, Cursor | Claude |
| Crossroads-27 | Claude, Antigravity | Codex |
| Crossroads-28 | Codex, Cursor | Claude |
| Crossroads-29 | Claude, Cursor | Codex |
| FogCanyon-01 | Codex, Antigravity | Claude |
| FogCanyon-02 | Claude, Codex | Cursor |
| FogCanyon-03 | Antigravity, Cursor | Codex |
| FogCanyon-04 | Claude, Antigravity | Cursor |
| Greenpath-01 | Codex, Cursor | Antigravity |
| Greenpath-02 | Claude, Cursor | Antigravity |
| Greenpath-03 | Codex, Antigravity | Cursor |
| Greenpath-04 | Claude, Codex | Antigravity |
| Greenpath-05 | Antigravity, Cursor | Claude |
| Greenpath-06 | Claude, Antigravity | Codex |
| Greenpath-07 | Codex, Cursor | Claude |
| Greenpath-08 | Claude, Cursor | Codex |
| Greenpath-09 | Codex, Antigravity | Claude |
| Greenpath-10 | Claude, Codex | Cursor |
| Greenpath-11 | Antigravity, Cursor | Codex |
| Greenpath-12 | Claude, Antigravity | Cursor |
| Greenpath-13 | Codex, Cursor | Antigravity |
| Greenpath-14 | Claude, Cursor | Antigravity |

## Phase 3 - equivalence (after the source and target styles are catalogued)

Crossroads -> Fog Canyon first, then Crossroads -> Greenpath. Claude lists the source groups in
`equivalence/<FROM>-<TO>/GROUPS.md` with a judge per group (rotating). All four write blind proposals
`equivalence/<FROM>-<TO>/<group>.<agent>.md`; the judge merges into `equivalence/<FROM>-<TO>.md` with votes and dissent.

