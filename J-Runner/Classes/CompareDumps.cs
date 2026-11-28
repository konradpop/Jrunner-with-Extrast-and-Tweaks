using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace JRunner
{
    /// <summary>
    /// Compares up to four NAND dumps and reports exactly which ones agree.
    /// Every dump must match before the result is PASS - a 3-vs-1 split is a fail.
    /// </summary>
    public class CompareDumps : Form
    {
        private TextBox[] paths = new TextBox[4];
        private Button[] browse = new Button[4];
        private TextBox results;
        private Button btnCompare;

        public CompareDumps()
        {
            Build(null);
        }

        public CompareDumps(string[] initial)
        {
            Build(initial);
        }

        private void Build(string[] initial)
        {
            Text = "Compare NAND dumps";
            FormBorderStyle = FormBorderStyle.SizableToolWindow;
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(620, 430);
            MinimumSize = new Size(520, 360);
            Font = new Font("Segoe UI", 8.25f);

            for (int i = 0; i < 4; i++)
            {
                Label l = new Label();
                l.Text = "Dump " + (i + 1);
                l.Location = new Point(12, 16 + i * 30);
                l.AutoSize = true;
                Controls.Add(l);

                TextBox t = new TextBox();
                t.Location = new Point(76, 12 + i * 30);
                t.Size = new Size(ClientSize.Width - 76 - 90 - 24, 23);
                t.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
                Controls.Add(t);
                paths[i] = t;

                Button b = new Button();
                b.Text = "...";
                b.Size = new Size(34, 23);
                b.Location = new Point(ClientSize.Width - 58, 12 + i * 30);
                b.Anchor = AnchorStyles.Top | AnchorStyles.Right;
                int idx = i;
                b.Click += (s, e) => Pick(idx);
                Controls.Add(b);
                browse[i] = b;
            }

            btnCompare = new Button();
            btnCompare.Text = "Compare all four";
            btnCompare.Size = new Size(140, 27);
            btnCompare.Location = new Point(12, 140);
            btnCompare.Click += (s, e) => RunCompare();
            Controls.Add(btnCompare);

            Button clear = new Button();
            clear.Text = "Clear";
            clear.Size = new Size(80, 27);
            clear.Location = new Point(160, 140);
            clear.Click += (s, e) =>
            {
                foreach (TextBox t in paths) t.Text = "";
                results.Text = "";
            };
            Controls.Add(clear);

            results = new TextBox();
            results.Multiline = true;
            results.ReadOnly = true;
            results.ScrollBars = ScrollBars.Vertical;
            results.Font = new Font("Consolas", 9f);
            results.Location = new Point(12, 176);
            results.Size = new Size(ClientSize.Width - 24, ClientSize.Height - 176 - 46);
            results.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            results.BackColor = Color.Black;
            results.ForeColor = Color.Gainsboro;
            Controls.Add(results);

            Button close = new Button();
            close.Text = "Close";
            close.Size = new Size(90, 27);
            close.Location = new Point(ClientSize.Width - 102, ClientSize.Height - 34);
            close.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            close.Click += (s, e) => Close();
            Controls.Add(close);

            AcceptButton = btnCompare;
            results.Text = "Pick 2 to 4 dumps and press Compare.\r\nAll of them must be identical for a PASS.\r\n";

            if (initial != null)
            {
                for (int i = 0; i < initial.Length && i < 4; i++)
                    if (!string.IsNullOrEmpty(initial[i])) paths[i].Text = initial[i];
            }
        }

        private void Pick(int i)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "NAND dumps (*.bin)|*.bin|All files (*.*)|*.*";
                if (ofd.ShowDialog(this) == DialogResult.OK) paths[i].Text = ofd.FileName;
            }
        }

        private void RunCompare()
        {
            List<int> used = new List<int>();
            List<string> files = new List<string>();
            List<string> hashes = new List<string>();

            for (int i = 0; i < 4; i++)
            {
                string f = paths[i].Text.Trim();
                if (f.Length == 0) continue;
                if (!File.Exists(f)) { results.Text = "Dump " + (i + 1) + " not found:\r\n" + f; return; }
                used.Add(i + 1);
                files.Add(f);
            }

            if (files.Count < 2) { results.Text = "Pick at least two dumps."; return; }

            results.Text = "Hashing " + files.Count + " dumps, please wait...\r\n";
            Application.DoEvents();

            for (int i = 0; i < files.Count; i++)
            {
                try
                {
                    byte[] blob = Nand.BadBlock.find_bad_blocks_b(files[i], true);
                    hashes.Add(Oper.GetMD5HashFromFile(blob));
                }
                catch (Exception ex)
                {
                    results.Text += "Dump " + used[i] + " failed: " + ex.Message + "\r\n";
                    return;
                }
                results.Text += "Dump " + used[i] + ": " + hashes[i].Substring(0, 16) + "\r\n";
                Application.DoEvents();
            }

            // group by hash
            Dictionary<string, List<int>> groups = new Dictionary<string, List<int>>();
            for (int i = 0; i < hashes.Count; i++)
            {
                if (!groups.ContainsKey(hashes[i])) groups[hashes[i]] = new List<int>();
                groups[hashes[i]].Add(used[i]);
            }

            results.Text += "\r\nGroups:\r\n";
            int n = 0;
            foreach (KeyValuePair<string, List<int>> g in groups)
            {
                n++;
                string who = string.Join(", ", g.Value.ConvertAll(x => x.ToString()).ToArray());
                results.Text += "  " + g.Key.Substring(0, 16) + "  -> dump(s) " + who +
                                (g.Value.Count > 1 ? "   (match)" : "   (alone)") + "\r\n";
            }

            bool pass = groups.Count == 1 && files.Count == 4;
            results.Text += "\r\n";
            if (groups.Count == 1)
            {
                if (files.Count == 4)
                    results.Text += "RESULT: PASS - all 4 dumps are identical.\r\n";
                else
                    results.Text += "RESULT: only " + files.Count + " dumps supplied and they match. " +
                                    "Load all 4 for the full check.\r\n";
            }
            else
            {
                results.Text += "RESULT: FAIL - " + groups.Count + " different results. All four must match.\r\n";

                // work out which dumps are the odd ones out (everything outside the biggest group)
                List<int> majority = new List<int>();
                foreach (KeyValuePair<string, List<int>> g in groups)
                    if (g.Value.Count > majority.Count) majority = g.Value;

                List<int> odd = new List<int>();
                foreach (int d in used) if (!majority.Contains(d)) odd.Add(d);

                if (odd.Count > 0)
                {
                    string list = string.Join(", ", odd.ConvertAll(x => "Dump " + x).ToArray());
                    results.Text += "Mismatched: " + list + "\r\n";

                    DialogResult dr = MessageBox.Show(
                        list + " differ from the others.\r\n\r\n" +
                        "Delete " + (odd.Count > 1 ? "those files" : "that file") + " so you can read the NAND again?",
                        "Dumps do not match", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                    if (dr == DialogResult.Yes)
                    {
                        foreach (int d in odd)
                        {
                            string f = paths[d - 1].Text.Trim();
                            try
                            {
                                if (File.Exists(f)) File.Delete(f);
                                results.Text += "Deleted: " + f + "\r\n";
                            }
                            catch (Exception ex)
                            {
                                results.Text += "Could not delete " + f + ": " + ex.Message + "\r\n";
                            }
                            paths[d - 1].Text = "";
                        }
                        results.Text += "Those slots are cleared - press Read Nand to capture them again.\r\n";
                    }
                }
            }

            try
            {
                if (pass && variables.playSuccess)
                {
                    System.Media.SoundPlayer ok = new System.Media.SoundPlayer(Properties.Resources.chime);
                    ok.Play();
                }
            }
            catch { }
        }
    }
}
