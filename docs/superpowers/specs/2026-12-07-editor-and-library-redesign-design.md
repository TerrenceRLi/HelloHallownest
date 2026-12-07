# Editor layout + new Object Library (the user's "Editor Changes.pdf", 2026-12-07)

## Why

The user wants to do the categorization and the style mapping **themselves**, in the editor. The study's categories
and mappings are set aside for reference (and, later, for the object detail descriptions). They're no longer the live
mapping.

## Decided by the user

- **Reset first (done 02:35):** the game shows the original art. `style-map.json` mappings and `apply` cleared (area
  styles kept), `reskin.json` empty, the installed reskin removed. Backup and restore steps:
  `editor/snap/backup-2026-12-07-before-new-library/`. The identity study (`identity/`) stays untouched as reference.
- **Editor:**
  - opens full screen on the world map;
  - a toggle shows the rooms exactly as the original game (without the old room edits: geo chest cave, King's Pass
    secret tunnel, secret Dirtmouth exit, the two new rooms, ...);
  - room view: only the top bar by default (left, right and bottom bars toggle back on);
  - a background-blur opacity toggle;
  - "Rock" on the same layer as "Tile map";
  - a default **selector** tool that never moves objects, and double-click opens the object in the library;
  - less lag in rooms with many objects.
- **Object Library:** its own window (opened from the editor by a button; stays open when the editor closes). Tabs:
  1. **Object detail** (default; double-click in the editor lands here):
     - left: the list of all objects, with filters;
     - centre: the image, with details below (size, uses per style, categories, later the study's notes);
     - right: the room preview with the map.
     - Left and right panes can close.
  2. **Region categorization:** one sprite at a time in the centre. A text field at the bottom takes the region name,
     with a dropdown of matching regions (mouse, scroll, Tab completes). Picking fills the field; Enter or Submit
     assigns. The list view groups images per region (expandable), with a jump menu and drag between regions or onto
     the menu, and auto-scroll near the edges. Undo/redo.
  3. **Object categorization:** the same features, for object identities ("stone walls", "brick walls", "collapse
     floors", ...).
  4. **Style mapping:** a grid. Columns are area styles, with their regions under them; rows are object categories;
     each cell holds the sprites with that region and category. Display only for now (an object editor comes later).
  - **Room preview (right pane, shared):**
    - the room image with the object marked, and a small in-game map at the top right;
    - clicking the map opens the full map with every room that uses the object highlighted (Esc or a close button
      closes it); clicking a highlighted room switches the preview to it;
    - **Show room**, or double-tapping Right arrow, opens that room in the editor with the object highlighted;
    - in the editor, **Back** (top left), or double-tapping Left arrow, returns to the library. Neither window closes.

## Claude's calls (correctable)

- **Original-rooms toggle:** hides the old edits in the editor and tells the mod to load rooms unedited (a setting the
  mod reads). It starts **on**.
- **Data:** a new `library.json` next to `editor-edits.json` (never committed):
  `{ regions: {name: {style}}, objectCategories: [names], sprites: {sprite: {region, category}} }`, one region and one
  object category per sprite. A region's style is the area style most of its sprites come from, unless the user sets
  one.
- **The map:** the editor's world-map layout (rooms as rectangles at their map positions), with the rooms that use the
  object highlighted. Room images: the editor's own room render (as in `--snapshot`) with the sprite's placements
  boxed.
- **Undo/redo:** one history per library session covering assignments, drags and renames. Ctrl+Z / Ctrl+Y.

## Approaches considered

- **Rebuild the library inside the existing WPF app (picked):** same process, so the editor and library share room data,
  images and the world layout, and jumping between them is instant. Independent lifetime via a separate top-level
  window that the app keeps alive.
- **A web page served locally (like the category editor):** fast to build and has drag-and-drop for free. But the
  room-editor jumps and highlights would need a bridge into the WPF editor, and the user asked for it inside the
  editor.
- **A separate WPF executable:** clean independence, but two processes to keep in sync for every jump.

## Out of scope for now

The object editor inside the mapping grid; applying mappings to the game from the grid.
