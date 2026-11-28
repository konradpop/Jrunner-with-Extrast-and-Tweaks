using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace JRunner
{
    /// <summary>
    /// Lightweight palette themes. Applied recursively to a Form's controls at runtime.
    /// Deliberately conservative: only colours/typography change, never layout or behaviour.
    /// </summary>
    public class Theme
    {
        public string Name;
        public Color Window;      // form background
        public Color Panel;       // panels, group boxes, tab pages
        public Color Input;       // text boxes, combos, lists
        public Color Text;
        public Color Dim;
        public Color Button;
        public Color ButtonHover;
        public Color Accent;
        public Color AccentText;
        public Color Border;
        public bool Dark;

        public Theme(string name, Color window, Color panel, Color input, Color text, Color dim,
                     Color button, Color buttonHover, Color accent, Color accentText, Color border, bool dark)
        {
            Name = name; Window = window; Panel = panel; Input = input; Text = text; Dim = dim;
            Button = button; ButtonHover = buttonHover; Accent = accent; AccentText = accentText;
            Border = border; Dark = dark;
        }
    }

    public static class Themes
    {
        public static readonly Theme Classic = null; // sentinel: leave the original look alone

        public static readonly Theme DarkTeal = new Theme("Dark teal",
            Color.FromArgb(30, 31, 34), Color.FromArgb(43, 45, 49), Color.FromArgb(38, 40, 45),
            Color.FromArgb(230, 230, 230), Color.FromArgb(154, 160, 166), Color.FromArgb(51, 54, 60),
            Color.FromArgb(61, 65, 72), Color.FromArgb(78, 201, 176), Color.FromArgb(16, 35, 31),
            Color.FromArgb(58, 61, 67), true);

        public static readonly Theme LightBlue = new Theme("Light blue",
            Color.FromArgb(247, 248, 250), Color.White, Color.White,
            Color.FromArgb(26, 28, 31), Color.FromArgb(102, 112, 133), Color.FromArgb(238, 242, 247),
            Color.FromArgb(226, 232, 241), Color.FromArgb(10, 102, 194), Color.White,
            Color.FromArgb(227, 230, 234), false);

        public static readonly Theme XboxGreen = new Theme("Xbox green",
            Color.FromArgb(15, 18, 16), Color.FromArgb(23, 27, 24), Color.FromArgb(22, 26, 23),
            Color.FromArgb(232, 239, 233), Color.FromArgb(143, 162, 148), Color.FromArgb(31, 38, 32),
            Color.FromArgb(40, 49, 42), Color.FromArgb(16, 124, 16), Color.FromArgb(234, 255, 234),
            Color.FromArgb(42, 51, 44), true);

        public static readonly Theme Slate = new Theme("Slate",
            Color.FromArgb(36, 39, 46), Color.FromArgb(46, 50, 58), Color.FromArgb(40, 44, 51),
            Color.FromArgb(226, 232, 240), Color.FromArgb(148, 163, 184), Color.FromArgb(56, 61, 70),
            Color.FromArgb(68, 74, 84), Color.FromArgb(129, 140, 248), Color.White,
            Color.FromArgb(62, 68, 78), true);

        public static List<Theme> All = new List<Theme> { Classic, DarkTeal, LightBlue, XboxGreen, Slate };

        public static Theme ByName(string name)
        {
            if (string.IsNullOrEmpty(name) || name == "Classic") return Classic;
            foreach (Theme t in All) if (t != null && t.Name == name) return t;
            return Classic;
        }

        public static string DisplayName(Theme t) { return t == null ? "Classic" : t.Name; }
    }

    public static class ThemeStore
    {
        static string Path_ { get { return System.IO.Path.Combine(variables.AppData, "theme.txt"); } }

        public static Theme Load()
        {
            try { if (File.Exists(Path_)) return Themes.ByName(File.ReadAllText(Path_).Trim()); }
            catch { }
            return Themes.DarkTeal; // default for fresh installs
        }

        public static void Save(Theme t)
        {
            try
            {
                Directory.CreateDirectory(variables.AppData);
                File.WriteAllText(Path_, Themes.DisplayName(t));
            }
            catch { }
        }
    }

    public static class ThemeEngine
    {
        public static Theme Current { get; set; }

        public static void Apply(Control root, Theme t)
        {
            if (t == null || root == null) return;
            Current = t;
            try
            {
                ApplyOne(root, t);
                foreach (Control c in root.Controls) Apply(c, t);
            }
            catch { }
        }

        static void ApplyOne(Control c, Theme t)
        {
            // Leave the log console and anything explicitly opted out alone
            if (c.Tag is string && (string)c.Tag == "notheme") return;

            if (c is Form)
            {
                c.BackColor = t.Window;
                c.ForeColor = t.Text;
                return;
            }

            if (c is MenuStrip || c is StatusStrip || c is ToolStrip)
            {
                c.BackColor = t.Panel;
                c.ForeColor = t.Text;
                return;
            }

            if (c is TabPage) { c.BackColor = t.Panel; c.ForeColor = t.Text; return; }

            if (c is GroupBox || c is Panel || c is UserControl)
            {
                c.BackColor = t.Panel;
                c.ForeColor = t.Text;
                return;
            }

            if (c is Button)
            {
                Button b = (Button)c;
                b.FlatStyle = FlatStyle.Flat;
                b.BackColor = t.Button;
                b.ForeColor = t.Text;
                b.FlatAppearance.BorderColor = t.Border;
                b.FlatAppearance.MouseOverBackColor = t.ButtonHover;
                return;
            }

            if (c is TextBox || c is ComboBox || c is ListBox || c is NumericUpDown || c is RichTextBox)
            {
                c.BackColor = t.Input;
                c.ForeColor = t.Text;
                return;
            }

            if (c is CheckBox || c is RadioButton || c is Label || c is LinkLabel)
            {
                if (c.BackColor != Color.Transparent) c.BackColor = t.Panel;
                c.ForeColor = t.Text;
                return;
            }

            if (c is DataGridView)
            {
                DataGridView g = (DataGridView)c;
                g.BackgroundColor = t.Panel;
                g.GridColor = t.Border;
                g.DefaultCellStyle.BackColor = t.Input;
                g.DefaultCellStyle.ForeColor = t.Text;
                g.DefaultCellStyle.SelectionBackColor = t.Accent;
                g.DefaultCellStyle.SelectionForeColor = t.AccentText;
                g.ColumnHeadersDefaultCellStyle.BackColor = t.Panel;
                g.ColumnHeadersDefaultCellStyle.ForeColor = t.Text;
                return;
            }

            c.BackColor = t.Panel;
            c.ForeColor = t.Text;
        }
    }
}
