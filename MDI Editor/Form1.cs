using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace MDI_Editor
{
    public partial class Form1 : Form
    {
        private MenuStrip menuStrip;
        private ToolStrip toolStrip;
        private StatusStrip statusStrip;
        private ToolStripStatusLabel lblStatus;
        private ToolStripStatusLabel lblLine;
        private ToolStripMenuItem mnuWindow;
        private int docCounter = 1;

        public Form1()
        {
            InitializeComponent();
            BuildMdiUI();
            NewDocument("Тэмдэглэл 1");
        }

        private void BuildMdiUI()
        {
            Text = "MDI Editor - Тэмдэглэлийн дэвтэр";
            Size = new Size(920, 600);
            StartPosition = FormStartPosition.CenterScreen;
            IsMdiContainer = true;

            menuStrip = new MenuStrip();

            var mnuFile = new ToolStripMenuItem("Файл");
            mnuFile.DropDownItems.Add("Шинэ цонх", null, (s, e) => NewDocument());
            mnuFile.DropDownItems.Add("Нээх...", null, OpenDocument);
            mnuFile.DropDownItems.Add("Хадгалах", null, SaveDocument);
            mnuFile.DropDownItems.Add(new ToolStripSeparator());
            mnuFile.DropDownItems.Add("Гарах", null, (s, e) => Close());

            var mnuEdit = new ToolStripMenuItem("Засвар");
            mnuEdit.DropDownItems.Add("Буцаах", null, (s, e) => ActiveEditor()?.Undo());
            mnuEdit.DropDownItems.Add("Хайчлах", null, (s, e) => ActiveEditor()?.Cut());
            mnuEdit.DropDownItems.Add("Хуулах", null, (s, e) => ActiveEditor()?.Copy());
            mnuEdit.DropDownItems.Add("Буулгах", null, (s, e) => ActiveEditor()?.Paste());

            var mnuView = new ToolStripMenuItem("Үзэх");
            var mnuToggleStatus = new ToolStripMenuItem("Төлөвийн мөр") { Checked = true, CheckOnClick = true };
            mnuToggleStatus.Click += (s, e) => statusStrip.Visible = mnuToggleStatus.Checked;
            mnuView.DropDownItems.Add(mnuToggleStatus);

            mnuWindow = new ToolStripMenuItem("Цонх");
            mnuWindow.DropDownOpening += (s, e) => RefreshWindowMenu();

            var mnuHelp = new ToolStripMenuItem("Тусламж");
            mnuHelp.DropDownItems.Add("About", null, ShowAboutDialog);

            menuStrip.Items.AddRange(new ToolStripItem[]
            {
                mnuFile, mnuEdit, mnuView, mnuWindow, mnuHelp
            });

            toolStrip = new ToolStrip();

            var btnNew = new ToolStripButton(SystemIcons.Application.ToBitmap())
            {
                ToolTipText = "Шинэ цонх",
                DisplayStyle = ToolStripItemDisplayStyle.ImageAndText,
                Text = "Шинэ"
            };
            btnNew.Click += (s, e) => NewDocument();

            var btnOpen = new ToolStripButton(SystemIcons.WinLogo.ToBitmap())
            {
                ToolTipText = "Нээх",
                DisplayStyle = ToolStripItemDisplayStyle.ImageAndText,
                Text = "Нээх"
            };
            btnOpen.Click += OpenDocument;

            var btnSave = new ToolStripButton(SystemIcons.Shield.ToBitmap())
            {
                ToolTipText = "Хадгалах",
                DisplayStyle = ToolStripItemDisplayStyle.ImageAndText,
                Text = "Хадгалах"
            };
            btnSave.Click += SaveDocument;

            var btnCascade = new ToolStripButton("Cascade")
            {
                ToolTipText = "Цонхнуудыг давхарлан өрөх",
                DisplayStyle = ToolStripItemDisplayStyle.Text
            };
            btnCascade.Click += (s, e) => LayoutMdi(MdiLayout.Cascade);

            var btnTile = new ToolStripButton("Tile")
            {
                ToolTipText = "Цонхнуудыг зэрэгцүүлэн өрөх",
                DisplayStyle = ToolStripItemDisplayStyle.Text
            };
            btnTile.Click += (s, e) => LayoutMdi(MdiLayout.TileVertical);

            var btnAbout = new ToolStripButton(SystemIcons.Information.ToBitmap())
            {
                ToolTipText = "About",
                DisplayStyle = ToolStripItemDisplayStyle.Text,
                Text = "About"
            };
            btnAbout.Click += ShowAboutDialog;

            toolStrip.Items.AddRange(new ToolStripItem[]
            {
                btnNew, btnOpen, btnSave,
                new ToolStripSeparator(),
                btnCascade, btnTile,
                new ToolStripSeparator(),
                btnAbout
            });

            statusStrip = new StatusStrip();
            lblStatus = new ToolStripStatusLabel("Ready");
            lblLine = new ToolStripStatusLabel("Мөр: 1");
            statusStrip.Items.AddRange(new ToolStripItem[] { lblStatus, lblLine });

            MdiChildActivate += (s, e) => UpdateStatus();

            Controls.Add(toolStrip);
            Controls.Add(statusStrip);
            Controls.Add(menuStrip);
            MainMenuStrip = menuStrip;
            RefreshWindowMenu();
        }

        private void RefreshWindowMenu()
        {
            mnuWindow.DropDownItems.Clear();
            mnuWindow.DropDownItems.Add("Cascade", null, (s, e) => LayoutMdi(MdiLayout.Cascade));
            mnuWindow.DropDownItems.Add("Tile Horizontal", null, (s, e) => LayoutMdi(MdiLayout.TileHorizontal));
            mnuWindow.DropDownItems.Add("Tile Vertical", null, (s, e) => LayoutMdi(MdiLayout.TileVertical));
            mnuWindow.DropDownItems.Add("Бүгдийг хаах", null, (s, e) =>
            {
                foreach (Form child in MdiChildren)
                {
                    child.Close();
                }
            });

            if (MdiChildren.Length > 0)
            {
                mnuWindow.DropDownItems.Add(new ToolStripSeparator());
                foreach (Form child in MdiChildren)
                {
                    Form target = child;
                    var item = new ToolStripMenuItem(target.Text)
                    {
                        Checked = (ActiveMdiChild == target)
                    };
                    item.Click += (s, e) => target.Activate();
                    mnuWindow.DropDownItems.Add(item);
                }
            }
        }

        private void NewDocument(string title = null, string content = "")
        {
            var child = new Form
            {
                Text = title ?? $"Тэмдэглэл {docCounter++}",
                MdiParent = this,
                Size = new Size(460, 320),
                StartPosition = FormStartPosition.Manual
            };

            int offset = ((MdiChildren.Length - 1) % 6) * 26;
            child.Location = new Point(20 + offset, 20 + offset);

            var rtb = new RichTextBox
            {
                Dock = DockStyle.Fill,
                BorderStyle = BorderStyle.None,
                Font = new Font("Segoe UI", 10.5f),
                Text = content
            };
            rtb.SelectionChanged += (s, e) => UpdateStatus();

            child.Controls.Add(rtb);
            child.Show();
            rtb.Focus();
            UpdateStatus();
        }

        private RichTextBox ActiveEditor()
        {
            if (ActiveMdiChild == null || ActiveMdiChild.Controls.Count == 0)
            {
                return null;
            }
            return ActiveMdiChild.Controls[0] as RichTextBox;
        }

        private void UpdateStatus()
        {
            var rtb = ActiveEditor();
            if (rtb == null)
            {
                lblStatus.Text = "Ready";
                lblLine.Text = "Мөр: -";
                return;
            }

            int line = rtb.GetLineFromCharIndex(rtb.SelectionStart) + 1;
            lblStatus.Text = $"Идэвхтэй: {ActiveMdiChild.Text}";
            lblLine.Text = $"Мөр: {line}";
        }

        private void OpenDocument(object sender, EventArgs e)
        {
            using (var ofd = new OpenFileDialog { Filter = "Text Files|*.txt|All Files|*.*" })
            {
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    NewDocument(Path.GetFileName(ofd.FileName), File.ReadAllText(ofd.FileName));
                }
            }
        }

        private void SaveDocument(object sender, EventArgs e)
        {
            var rtb = ActiveEditor();
            if (rtb == null || ActiveMdiChild == null) return;

            using (var sfd = new SaveFileDialog
            {
                Filter = "Text Files|*.txt|All Files|*.*",
                FileName = ActiveMdiChild.Text.EndsWith(".txt") ? ActiveMdiChild.Text : ActiveMdiChild.Text + ".txt"
            })
            {
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    File.WriteAllText(sfd.FileName, rtb.Text);
                    ActiveMdiChild.Text = Path.GetFileName(sfd.FileName);
                    UpdateStatus();
                }
            }
        }

        private void ShowAboutDialog(object sender, EventArgs e)
        {
            using (var dlg = new Form())
            {
                dlg.Text = "About";
                dlg.Size = new Size(420, 380);
                dlg.StartPosition = FormStartPosition.CenterParent;
                dlg.FormBorderStyle = FormBorderStyle.FixedDialog;
                dlg.MaximizeBox = false;
                dlg.MinimizeBox = false;
                dlg.BackColor = Color.FromArgb(245, 118, 106);

                var lblTitle = new Label
                {
                    Text = "MDI Editor",
                    Font = new Font("Segoe UI", 16f, FontStyle.Regular),
                    ForeColor = Color.FromArgb(30, 30, 30),
                    Location = new Point(24, 24),
                    AutoSize = true
                };

                var lblInfo = new Label
                {
                    Text =
                        "Version 1.0\n\n" +
                        "Хийсэн он: 2026 ПХ-3 (МУБИС)\n\n" +
                        "All rights reserved\n\n" +
                        "Оюутан: B. Altangerel\n\n" +
                        "Оюутны код: M.SW24D019",
                    Font = new Font("Segoe UI", 10.5f, FontStyle.Regular),
                    ForeColor = Color.White,
                    Location = new Point(26, 72),
                    AutoSize = true
                };

                var btnOk = new Button
                {
                    Text = "OK",
                    Size = new Size(110, 32),
                    Location = new Point(150, 295),
                    BackColor = Color.FromArgb(0, 120, 215),
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat,
                    DialogResult = DialogResult.OK
                };

                dlg.Controls.AddRange(new Control[] { lblTitle, lblInfo, btnOk });
                dlg.AcceptButton = btnOk;
                dlg.ShowDialog(this);
            }
        }
    }
}