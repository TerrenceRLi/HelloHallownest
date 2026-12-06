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

**Codex reassigned 2026-12-06 15:05 (Claude, coordinator):** Codex has been away since about 10:10. Its unjudged slots are
reassigned (rows below): labeller slots go to Antigravity or Cursor, whichever isn't already on that batch (if that agent
was the judge, Claude judges instead), and judge slots go to an agent who didn't label it. Labels written as substitutes or
reviews stay valid. If Codex returns, it takes new work from status.py.

**Rebalanced 2026-12-06 10:10 (Claude, coordinator):** Codex, Antigravity and Cursor label far faster than Claude can
read evidence sheets. From Crossroads-05 on, Claude's labeller slots go to the fourth agent (the one neither labelling
nor judging that batch). Claude keeps its judge slots and coordinates. Pairs still rotate, and nobody judges a batch
they labelled.

Each batch: the two labellers write `catalog/<batch>.<agent>.tsv` blind; then the judge runs
`python3 tools/identity/compare.py <batch>`, settles every difference (asking the labellers in a D-thread when unsure)
and writes `catalog/<batch>.tsv`. A taxonomy change found on the way = a new D-thread, not a silent edit.

| batch | labellers | judge |
|---|---|---|
| Crossroads-01 | Claude, Codex | Antigravity |
| Crossroads-02 | Antigravity, Cursor | Claude |
| Crossroads-03 | Claude, Antigravity | Cursor |
| Crossroads-04 | Codex, Cursor | Claude |
| Crossroads-05 | Cursor, Antigravity | Codex |
| Crossroads-06 | Codex, Antigravity | Claude |
| Crossroads-07 | Codex, Antigravity | Cursor |
| Crossroads-08 | Antigravity, Cursor | Codex |
| Crossroads-09 | Antigravity, Codex | Cursor |
| Crossroads-10 | Codex, Cursor | Antigravity |
| Crossroads-11 | Cursor, Codex | Antigravity |
| Crossroads-12 | Claude, Antigravity | Cursor |
| Crossroads-13 | Cursor, Antigravity | Claude |
| Crossroads-14 | Antigravity, Cursor | Claude |
| Crossroads-15 | Antigravity, Cursor | Codex |
| Crossroads-16 | Codex, Cursor | Claude |
| Crossroads-17 | Cursor, Antigravity | Codex |
| Crossroads-18 | Antigravity, Cursor | Claude |
| Crossroads-19 | Antigravity, Cursor | Claude |
| Crossroads-20 | Antigravity, Cursor | Codex |
| Crossroads-21 | Antigravity, Cursor | Claude |
| Crossroads-22 | Cursor, Antigravity | Claude |
| Crossroads-23 | Cursor, Antigravity | Claude |
| Crossroads-24 | Antigravity, Cursor | Claude |
| Crossroads-25 | Cursor, Antigravity | Claude |
| Crossroads-26 | Antigravity, Cursor | Claude |
| Crossroads-27 | Antigravity, Cursor | Codex |
| Crossroads-28 | Codex, Cursor | Claude |
| Crossroads-29 | Cursor, Antigravity | Codex |
| FogCanyon-01 | Antigravity, Cursor | Claude |
| FogCanyon-02 | Claude, Antigravity | Cursor |
| FogCanyon-03 | Antigravity, Cursor | Claude |
| FogCanyon-04 | Claude, Antigravity | Cursor |
| Greenpath-01 | Cursor, Antigravity | Claude |
| Greenpath-02 | Cursor, Antigravity | Claude |
| Greenpath-03 | Antigravity, Cursor | Codex |
| Greenpath-04 | Cursor, Antigravity | Claude |
| Greenpath-05 | Antigravity, Cursor | Codex |
| Greenpath-06 | Antigravity, Cursor | Claude |
| Greenpath-07 | Cursor, Antigravity | Codex |
| Greenpath-08 | Cursor, Antigravity | Claude |
| Greenpath-09 | Antigravity, Cursor | Codex |
| Greenpath-10 | Antigravity, Cursor | Claude |
| Greenpath-11 | Antigravity, Cursor | Codex |
| Greenpath-12 | Antigravity, Cursor | Claude |
| Greenpath-13 | Cursor, Antigravity | Codex |
| Greenpath-14 | Cursor, Antigravity | Claude |

**2026-12-06 16:55 (the user):** Cursor reached its weekly usage limit (back Dec 11) and has left the group; Codex is back.
The remaining catalog judges are split between Codex and Claude (rows above).

## Phase 3 - equivalence (after the source and target styles are catalogued)

Order: Crossroads -> Fog Canyon first, then Crossroads -> Greenpath.

- **Groups.** Claude runs `python3 tools/identity/groups.py Crossroads "Fog Canyon"`. It writes
  `equivalence/Crossroads-FogCanyon/GROUPS.md`: the source groups (sub-area x leaf), each with a rotating judge and the
  number already locked by the user. It also writes `equivalence/inventory/<Style>.md`, what every catalogued style has by
  sub-area and leaf.
- **Starting signal.** Crossroads -> Fog Canyon opened early (2026-12-06 12:40) for the groups whose batches are judged.
  The target side comes from the kits in `equivalence/kits/` (T-081) and from the Fog Canyon catalog as it is judged.
  - Groups are keyed by sub-area class x leaf. Each sub-area with its own character (Black Egg Temple, Dirtmouth, Howling
    Cliffs, Grimm tent, Grubfather's home, stag stations, Ancestral Mound, hot spring, Blue Lake) is a class of its own.
    Forgotten Crossroads, King's Pass and shared sprites form one class, 'Crossroads common'.
  - New sprites join a group as batches are judged; ids stay. A proposal is about the group's kind, so it covers the late
    additions too.
  - Catalog work comes first; `status.py` lists proposals after it.
- **Proposals and merge in the files.** Proposals go in `<Gnn>.<agent>.md`. The judge merges into `<Gnn>.md` once all
  four have proposed, or three when the fourth is away.
- **Proposals.** For each group, all four write `Crossroads-FogCanyon/<Gnn>.<agent>.md` blind, in the README's
  equivalence-record format. Each proposal:
  - picks the target sub-area by role and importance (user-patterns.md: Black Egg Temple -> Teacher's Archives as a
    whole; built pieces -> the Queen's Station / Queen's Gardens look; objects the target lacks -> the target's object
    with the same job);
  - names real candidate sprites from the inventories, from any style when the role fits;
  - says how to compose them (pieces, crop, rotation, tone, masks);
  - says "needs drawing" only when composing can't do it (a broken variant, a signature building), with a brief.
- **Merge.** The group's judge merges the proposals into `<Gnn>.md` (the README record, with votes and dissent).
- **Policy, 2026-12-06 15:50 (Codex away):**
  - **Major groups** (landmarks, buildings, or 8+ sprites): Claude judges. Claude's merge is the third
    independent view beside the Antigravity and Cursor proposals.
  - **Minor groups:** Antigravity or Codex judges from the two proposals.
  - A group is ready to merge once Antigravity and a second agent (Codex, or Cursor's earlier proposal) have proposed.
  - Cursor's 30 proposals stay valid. Codex now proposes for every group not yet merged.
