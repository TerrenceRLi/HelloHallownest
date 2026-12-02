# Style guide for redrawn pictures (the user, 2026-12-01)

The first round of generated pictures (T-004..T-033) were mostly **recolours** of the Crossroads originals, sometimes with
existing objects (moss clumps, bubbles) stamped on top. The user rejected that. Every picture is to be **redrawn** so it
belongs to the target area: its own materials, its own shapes and details - not the Crossroads picture in green or purple.

## What each style is made of

| style | motifs | materials | palette |
|---|---|---|---|
| **Crossroads** (the originals) | shells and bones, husk-like shapes | mostly stone and bricks | dark blue-grey |
| **Greenpath** | lots of moss, leaves, vines, mossy creatures | moss-covered ground and stones | deep greens, dark teal, bright leaf highlights |
| **Fog Canyon** | bubbles / pearls, soft moss, jellyfish-like forms | stone | lavender, pink-white pearls, dark teal |

## How to redesign (think by analogy with real Hollow Knight art)

- Ask "what would this object BE in that area?" and look at existing art from that area first:
  - a husk-shaped shell/head (Crossroads) -> **Greenpath**: a creature or mound smothered in moss, like Greenpath's mossy
    enemies (Mosscreep, Moss Knight, Mossfly) and its moss-covered stones; -> **Fog Canyon**: a jellyfish-like dome with
    tendrils and pearls (Ooma, Uoma) or a pearl-studded stone.
  - a brick pillar -> Greenpath: a stone trunk overgrown and rounded by moss and leaves, roots at the base; Fog Canyon:
    a stone column with pearls set into it and soft moss.
  - background shells/bones -> Greenpath: mossy boulders, leaf clusters; Fog Canyon: clusters of pearls/bubbles in haze.
- Reference sheets of in-game art (enemies + scenery per area) are in `mapping-notes/style-references.md` (Cursor).
- Per-picture design briefs (what it becomes, which reference to follow) are in `mapping-notes/design-briefs-<batch>.md` (Codex).

## Rules

- **No human-like figures** (the user, 2026-12-01). Hollow Knight's world has only bugs: any figure, statue or creature
  must read as an insect/bug of that world - a mask-like head with hollow eye holes (like the Knight, husks, Moss Knights,
  Mosskin), shells, horns or antennae, several thin limbs, carapace. No human faces, noses, hair, human bodies or
  robes-on-a-person. Compare with editor/snap/refs/*-enemies.png before drawing a figure.
- It must fit Hollow Knight's background art: hand-drawn, dark, soft-edged, the same line/shading style as the area.

- **Antigravity draws with Nano Banana** (the user, 2026-12-01): every redraw is generated with the Nano Banana image
  model from the original + brief + references, then fitted to the canvas; no scripted recolouring/compositing.

- Same pixel size (canvas) as the original sprite; transparent background; the outline MAY change inside the canvas.
- Keep where it touches the room (its base on the ground, its edge on a wall, its hanging point) so it still sits right.
- Blurred backdrops stay blurred; far-away pieces stay low-contrast and dark.
- Not allowed: recolouring the original; pasting existing scenery sprites on top of the original; tinting only.
- Self-check before posting: the light/dark pattern must differ clearly from the original (score < 0.6 in
  `editor/snap/recolour-scores.json` style, Claude re-measures), and it must read as the target area at a glance.
