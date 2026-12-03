using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace HallownestEditor
{
    // Pictures queued to be drawn later for a style (Library: "Draw later" on a row). Saved as draw-queue.json next to
    // style-map.json; the drawing agents take their work from it (COORDINATION.md).
    public static class DrawQueue
    {
        public class Entry
        {
            public string sprite { get; set; }      // the picture to redraw (the row's left picture)
            public string from { get; set; }        // its style (left column)
            public string style { get; set; }       // the style to draw it in (right column)
            public string row { get; set; }         // the row's name, for finding it again
            public string note { get; set; }        // what the user wants (optional)
            public string added { get; set; }
            public string status { get; set; } = "queued";   // queued | drawing | drawn
        }
        public static string FilePath => Path.Combine(Path.GetDirectoryName(StyleMap.FilePath), "draw-queue.json");
        public static List<Entry> Load()
        {
            try { return File.Exists(FilePath) ? JsonSerializer.Deserialize<List<Entry>>(File.ReadAllText(FilePath)) ?? new() : new(); }
            catch { return new(); }
        }
        public static void Save(List<Entry> list) =>
            File.WriteAllText(FilePath, JsonSerializer.Serialize(list, new JsonSerializerOptions { WriteIndented = true }));
        public static bool Contains(string sprite, string style) => Load().Any(e => e.sprite == sprite && e.style == style);
        // adds or takes out; true = now queued
        public static bool Toggle(string sprite, string from, string style, string row, string note = null)
        {
            var list = Load();
            var e = list.FirstOrDefault(x => x.sprite == sprite && x.style == style);
            if (e != null) { list.Remove(e); Save(list); return false; }
            list.Add(new Entry { sprite = sprite, from = from, style = style, row = row, note = string.IsNullOrWhiteSpace(note) ? null : note, added = DateTime.Now.ToString("yyyy-MM-dd HH:mm") });
            Save(list); return true;
        }
    }

    // the queue: picture, styles, note (editable), status; remove / clear drawn
    public class DrawQueueWindow : Window
    {
        readonly StackPanel listPanel = new();
        readonly TextBlock status = new() { Foreground = Brushes.Gainsboro, Margin = new Thickness(8) };
        public DrawQueueWindow(Window owner)
        {
            Owner = owner; Title = "Drawing queue"; Width = 820; Height = 640;
            Background = new SolidColorBrush(Color.FromRgb(28, 30, 46));
            var dock = new DockPanel();
            var bar = new WrapPanel { Margin = new Thickness(8) };
            Button B(string t, Action a) { var b = new Button { Content = t, Padding = new Thickness(10, 3, 10, 3), Margin = new Thickness(0, 0, 6, 0) }; b.Click += (_, _) => a(); bar.Children.Add(b); return b; }
            B("Remove drawn", () => { var l = DrawQueue.Load(); l.RemoveAll(e => e.status == "drawn"); DrawQueue.Save(l); Fill(); });
            B("Open the file", () => { try { System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(DrawQueue.FilePath) { UseShellExecute = true }); } catch { } });
            DockPanel.SetDock(bar, Dock.Top); dock.Children.Add(bar);
            DockPanel.SetDock(status, Dock.Bottom); dock.Children.Add(status);
            dock.Children.Add(new ScrollViewer { Content = listPanel, VerticalScrollBarVisibility = ScrollBarVisibility.Auto });
            Content = dock;
            Fill();
        }
        void Fill()
        {
            listPanel.Children.Clear();
            var list = DrawQueue.Load();
            foreach (var e in list)
            {
                var row = new Grid { Margin = new Thickness(8, 4, 8, 4) };
                row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(110) });
                row.ColumnDefinitions.Add(new ColumnDefinition());
                row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                var img = new Image { Height = 80, Stretch = Stretch.Uniform };
                try { var p = StyleMap.ImageFor(e.sprite); if (p != null && File.Exists(p)) img.Source = new BitmapImage(new Uri(p)); } catch { }
                var border = new Border { Child = img, Background = new SolidColorBrush(Color.FromRgb(70, 74, 96)), Margin = new Thickness(0, 0, 8, 0) };
                row.Children.Add(border);
                var info = new StackPanel();
                info.Children.Add(new TextBlock { Text = $"{e.sprite}", Foreground = Brushes.White, FontSize = 14 });
                info.Children.Add(new TextBlock { Text = $"{e.from} → draw in {e.style} · row \"{e.row}\" · added {e.added} · {e.status}", Foreground = new SolidColorBrush(Color.FromRgb(170, 170, 190)), FontSize = 11 });
                var note = new TextBox { Text = e.note ?? "", Margin = new Thickness(0, 4, 0, 0), ToolTip = "A note for the drawer (what it should become)" };
                var entry = e;
                note.LostFocus += (_, _) => { var l = DrawQueue.Load(); var x = l.FirstOrDefault(y => y.sprite == entry.sprite && y.style == entry.style); if (x != null) { x.note = note.Text; DrawQueue.Save(l); } };
                info.Children.Add(note);
                Grid.SetColumn(info, 1); row.Children.Add(info);
                var rm = new Button { Content = "Remove", Padding = new Thickness(8, 2, 8, 2), Margin = new Thickness(8, 0, 0, 0), VerticalAlignment = VerticalAlignment.Center };
                rm.Click += (_, _) => { var l = DrawQueue.Load(); l.RemoveAll(y => y.sprite == entry.sprite && y.style == entry.style); DrawQueue.Save(l); Fill(); };
                Grid.SetColumn(rm, 2); row.Children.Add(rm);
                listPanel.Children.Add(row);
            }
            status.Text = $"{list.Count} queued · {list.Count(x => x.status == "drawn")} drawn · saved in {Path.GetFileName(DrawQueue.FilePath)} (the drawing agents work from it)";
        }
    }
}
