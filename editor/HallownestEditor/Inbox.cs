using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace HallownestEditor
{
    // editor-inbox.json (next to style-map.json): pictures the agents approved, to be imported and mapped BY THE OPEN
    // EDITOR (so it stays the only writer of style-map.json while it's open). Processed when the file appears/changes,
    // then deleted; the result goes to editor-inbox.log.
    public static class Inbox
    {
        public class Item
        {
            public string file { get; set; }      // the PNG (absolute, or relative to the repo)
            public string sprite { get; set; }    // the original sprite it replaces (same canvas size)
            public string prefix { get; set; }    // imported name = prefix + sprite (e.g. "gp_")
            public string group { get; set; }     // Library category, e.g. "Imported · Greenpath"
            public string style { get; set; }     // put it in this style's cell of the row (null = import only)
            public string from { get; set; }      // the row's left style (its cell holds `sprite`)
            public string row { get; set; }       // the row's name (to find it)
            public bool queue { get; set; }       // mark its draw-queue.json entry "drawn"
        }
        public static string FilePath => Path.Combine(Path.GetDirectoryName(StyleMap.FilePath), "editor-inbox.json");
        static string Repo => Path.GetDirectoryName(StyleMap.FilePath);

        // returns a one-line summary, or null when there's nothing to do
        public static string Process()
        {
            if (!File.Exists(FilePath)) return null;
            List<Item> items;
            try { items = JsonSerializer.Deserialize<List<Item>>(File.ReadAllText(FilePath)) ?? new(); }
            catch (IOException) { return null; }                       // still being written: the watcher fires again
            catch (Exception ex) { return "Inbox not readable: " + ex.Message; }
            // as the room view's Refresh: the Library scanned and the mapping reloaded (and tidied: every picture has its row);
            // the editor saves each change at once, so the file holds everything that's open
            if (Library.AllPictures.Count == 0) Library.Scan();
            StyleMap.Load();
            var log = new List<string>(); int imported = 0, mapped = 0, locked = 0;
            foreach (var g in items.Where(i => i.sprite != null && i.file != null).GroupBy(i => i.prefix ?? ""))
            {
                // ImportLike takes a folder: stage this prefix's pictures as <sprite>.png
                string tmp = Path.Combine(Path.GetTempPath(), "HallownestEditor", "inbox-" + Guid.NewGuid().ToString("N"));
                Directory.CreateDirectory(tmp);
                foreach (var i in g)
                {
                    var src = Path.IsPathRooted(i.file) ? i.file : Path.Combine(Repo, i.file);
                    if (File.Exists(src)) File.Copy(src, Path.Combine(tmp, i.sprite + ".png"), true); else log.Add("missing file " + src);
                }
                var problems = new List<string>();
                var done = Library.ImportLike(tmp, g.Key, problems);
                log.AddRange(problems);
                imported += done.Count;
                try { Directory.Delete(tmp, true); } catch { }
                foreach (var i in g)
                {
                    string name = g.Key + i.sprite;
                    if (!Library.Imported.TryGetValue(name, out var m)) continue;
                    if (!string.IsNullOrEmpty(i.group)) m.group = i.group;
                    if (i.style == null) continue;
                    var row = StyleMap.Data.rows.FirstOrDefault(r => r.name == i.row && i.from != null && r.cells.TryGetValue(i.from, out var c) && c.key == i.sprite)
                              ?? StyleMap.Data.rows.FirstOrDefault(r => i.from != null && r.cells.TryGetValue(i.from, out var c) && c.key == i.sprite);
                    if (row == null && i.from != null)
                    {
                        // the picture's own row may not exist yet (the editor adds it when it next tidies the mapping): do that now
                        StyleMap.Ensure();
                        row = StyleMap.Data.rows.FirstOrDefault(r => r.cells.TryGetValue(i.from, out var c) && c.key == i.sprite);
                    }
                    if (row == null && i.from != null && Library.Sprites.ContainsKey(i.sprite))
                    {
                        // a picture in no style (e.g. only switched on by the game): give it its own row
                        row = new StyleMap.Row { name = i.row ?? i.sprite, cells = { [i.from] = new StyleMap.Cell { key = i.sprite } } };
                        StyleMap.Data.rows.Add(row);
                        log.Add($"{i.sprite}: new row {row.name}");
                    }
                    if (row == null) { log.Add($"{i.sprite}: row not found"); continue; }
                    if (row.cells.TryGetValue(i.style, out var cur) && cur.locked) { locked++; log.Add($"{i.sprite}: {row.name} is locked - not changed"); continue; }
                    // a redraw of a picture already in this cell keeps the cell's edits (rotation, scale, tone...)
                    if (cur == null || cur.key != "imported/" + name) row.cells[i.style] = new StyleMap.Cell { key = "imported/" + name };
                    mapped++;
                    if (i.queue)
                    {
                        // finished and matched: off the queue (the user, 2026-12-03)
                        var q = DrawQueue.Load();
                        q.RemoveAll(e => e.sprite == i.sprite && e.style == i.style);
                        DrawQueue.Save(q);
                    }
                }
            }
            Library.SaveImported();
            StyleMap.Save();
            try { File.Delete(FilePath); } catch { }
            string summary = $"Inbox: {imported} picture{(imported == 1 ? "" : "s")} imported, {mapped} mapped" + (locked > 0 ? $", {locked} left alone (locked)" : "");
            File.AppendAllText(Path.Combine(Repo, "editor-inbox.log"), $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} {summary}{Environment.NewLine}" + string.Concat(log.Select(l => "  " + l + Environment.NewLine)));
            return summary;
        }
    }
}
