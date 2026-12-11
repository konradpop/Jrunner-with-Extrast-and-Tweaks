using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace JRunner
{
    /// <summary>
    /// Added: optional palette themes, picked from Settings > General. Applied
    /// recursively to a Form's controls at runtime. Deliberately conservative:
    /// only colours/typography/flat-style change, never layout or behaviour.
    /// </summary>
    public class Theme
    {
        public string Name;
        public Color Window;      // form background
        public Color Panel;       // panels, group boxes, tab pages
        public Color Input;       // text boxes, combos, lists
        public Color Text;
        public Color Button;
        public Color ButtonHover;
        public Color Border;

        public Theme(string name, Color window, Color panel, Color input, Color text,
                     Color button, Color buttonHover, Color border)
        {
            Name = name; Window = window; Panel = panel; Input = input; Text = text;
            Button = button; ButtonHover = buttonHover; Border = border;
        }
    }

    public static class Themes
    {
        public static readonly Theme Stock = null; // sentinel: leave the original look alone

        public static readonly Theme LightBlue = new Theme("Light Blue",
            Color.FromArgb(247, 248, 250), Color.White, Color.White,
            Color.FromArgb(26, 28, 31), Color.FromArgb(226, 232, 241),
            Color.FromArgb(207, 216, 230), Color.FromArgb(180, 190, 204));

        public static readonly Theme DarkTeal = new Theme("Dark Teal",
            Color.FromArgb(30, 31, 34), Color.FromArgb(43, 45, 49), Color.FromArgb(38, 40, 45),
            Color.FromArgb(230, 230, 230), Color.FromArgb(51, 54, 60),
            Color.FromArgb(61, 65, 72), Color.FromArgb(58, 61, 67));

        public static readonly Theme XboxGreen = new Theme("Xbox Green",
            Color.FromArgb(15, 18, 16), Color.FromArgb(23, 27, 24), Color.FromArgb(22, 26, 23),
            Color.FromArgb(232, 239, 233), Color.FromArgb(31, 38, 32),
            Color.FromArgb(40, 49, 42), Color.FromArgb(42, 51, 44));

        public static readonly List<Theme> All = new List<Theme> { Stock, LightBlue, DarkTeal, XboxGreen };

        public static Theme ByName(string name)
        {
            if (string.IsNullOrEmpty(name) || name == "Stock") return Stock;
            foreach (Theme t in All) if (t != null && t.Name == name) return t;
            return Stock;
        }

        public static string DisplayName(Theme t) { return t == null ? "Stock" : t.Name; }
    }

    public static class ThemeStore
    {
        static string Path_ { get { return Path.Combine(variables.AppData, "theme.txt"); } }

        public static Theme Load()
        {
            try { if (File.Exists(Path_)) return Themes.ByName(File.ReadAllText(Path_).Trim()); }
            catch { }
            return Themes.Stock; // default for fresh installs: leave stock alone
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
        public static void Apply(Control root, Theme t)
        {
            if (root == null) return;
            try
            {
                ApplyOne(root, t);
                foreach (Control c in root.Controls) Apply(c, t);
            }
            catch { }
        }

        static void ApplyOne(Control c, Theme t)
        {
            // Leave the log console alone either way - it has its own colour options.
            if (c.Tag is string && (string)c.Tag == "notheme") return;

            if (t == null)
            {
                // Stock: hand native rendering back so buttons/checkboxes look like
                // normal Windows controls again instead of the flat themed style.
                if (c is Button) { ((Button)c).FlatStyle = FlatStyle.Standard; ((Button)c).UseVisualStyleBackColor = true; }
                c.ResetBackColor();
                c.ResetForeColor();
                return;
            }

            if (c is Form)
            {
                c.BackColor = t.Window;
                c.ForeColor = t.Text;
                return;
            }

            if (c is MenuStrip || c is StatusStrip || c is ToolStrip || c is TabPage ||
                c is GroupBox || c is Panel || c is UserControl)
            {
                c.BackColor = t.Panel;
                c.ForeColor = t.Text;
                return;
            }

            if (c is Button)
            {
                Button b = (Button)c;
                b.UseVisualStyleBackColor = false;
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

            c.BackColor = t.Panel;
            c.ForeColor = t.Text;
        }
    }
}
