using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace TemdegleliinDevter
{
    public partial class Form1 : Form
    {
        private MenuStrip menuStrip;
        private ToolStrip toolStrip;
        private TabControl tabControl;
        private StatusStrip statusStrip;
        private ToolStripStatusLabel lblStatus;
        private ToolStripStatusLabel lblLine;
        private int tabCounter = 1;

        public Form1()
        {
            InitializeComponent();
            BuildUI();
            AddNewTab("Хуудас 1");
            AddNewTab("Тэмдэглэл*");
        }

        private void BuildUI()
        {
            Text = "Тэмдэглэлийн дэвтэр";
            Size = new Size(860, 560);
            StartPosition = FormStartPosition.CenterScreen;

            menuStrip = new MenuStrip();
            var mnuFile = new ToolStripMenuItem("Файл");
            mnuFile.DropDownItems.Add("Шинэ таб", null, (s, e) => AddNewTab());
            mnuFile.DropDownItems.Add("Нээх...", null, OpenFile);
            mnuFile.DropDownItems.Add("Хадгалах...", null, SaveFile);
            mnuFile.DropDownItems.Add(new ToolStripSeparator());
            mnuFile.DropDownItems.Add("Гарах", null, (s, e) => Close());

            var mnuEdit = new ToolStripMenuItem("Засвар");
            mnuEdit.DropDownItems.Add("Буцаах", null, (s, e) => ActiveEditor()?.Undo());
            mnuEdit.DropDownItems.Add("Хайчлах", null, (s, e) => ActiveEditor()?.Cut());
            mnuEdit.DropDownItems.Add("Хуулах", null, (s, e) => ActiveEditor()?.Copy());
            mnuEdit.DropDownItems.Add("Буулгах", null, (s, e) => ActiveEditor()?.Paste());

            var mnuView = new ToolStripMenuItem("Үзэх");
            mnuView.DropDownItems.Add("Төлөвийн мөр", null, (s, e) => statusStrip.Visible = !statusStrip.Visible);

            var mnuWeb = new ToolStripMenuItem("Вэб Апп");
            var mnuWindow = new ToolStripMenuItem("Цонх");

            var mnuHelp = new ToolStripMenuItem("Тусламж");
            mnuHelp.DropDownItems.Add("About", null, ShowAboutDialog);

            var mnuOther = new ToolStripMenuItem("Бусад");

            menuStrip.Items.AddRange(new ToolStripItem[]
            {
                mnuFile, mnuEdit, mnuView, mnuWeb, mnuWindow, mnuHelp, mnuOther
            });

            toolStrip = new ToolStrip();
            toolStrip.Items.Add(new ToolStripButton(SystemIcons.Application.ToBitmap()) { ToolTipText = "Шинэ" });
            toolStrip.Items.Add(new ToolStripButton(SystemIcons.WinLogo.ToBitmap()) { ToolTipText = "Нээх" });
            toolStrip.Items.Add(new ToolStripButton(SystemIcons.Shield.ToBitmap()) { ToolTipText = "Хадгалах" });
            toolStrip.Items.Add(new ToolStripSeparator());
            var btnAbout = new ToolStripButton(SystemIcons.Information.ToBitmap())
            {
                ToolTipText = "About",
                DisplayStyle = ToolStripItemDisplayStyle.Text,
                Text = "About"
            };
            btnAbout.Click += ShowAboutDialog;
            toolStrip.Items.Add(btnAbout);

            tabControl = new TabControl
            {
                Dock = DockStyle.Fill
            };
            tabControl.SelectedIndexChanged += (s, e) => UpdateStatus();

            statusStrip = new StatusStrip();
            lblStatus = new ToolStripStatusLabel("Ready");
            lblLine = new ToolStripStatusLabel("Мөр: 1");
            statusStrip.Items.AddRange(new ToolStripItem[] { lblStatus, lblLine });

            Controls.Add(tabControl);
            Controls.Add(toolStrip);
            Controls.Add(statusStrip);
            Controls.Add(menuStrip);
            MainMenuStrip = menuStrip;
        }

        private void AddNewTab(string title = null)
        {
            string tabTitle = title ?? $"Хуудас {++tabCounter}";
            var page = new TabPage(tabTitle);
            var rtb = new RichTextBox
            {
                Dock = DockStyle.Fill,
                BorderStyle = BorderStyle.None,
                Font = new Font("Segoe UI", 10.5f)
            };
            rtb.SelectionChanged += (s, e) => UpdateStatus();
            page.Controls.Add(rtb);
            tabControl.TabPages.Add(page);
            tabControl.SelectedTab = page;
            UpdateStatus();
        }

        private RichTextBox ActiveEditor()
        {
            return tabControl.SelectedTab?.Controls[0] as RichTextBox;
        }

        private void UpdateStatus()
        {
            var rtb = ActiveEditor();
            if (rtb == null) return;
            int line = rtb.GetLineFromCharIndex(rtb.SelectionStart) + 1;
            lblStatus.Text = "Ready";
            lblLine.Text = $"Мөр: {line}";
        }

        private void OpenFile(object sender, EventArgs e)
        {
            using (var ofd = new OpenFileDialog { Filter = "Text Files|*.txt|All Files|*.*" })
            {
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    AddNewTab(Path.GetFileName(ofd.FileName));
                    ActiveEditor().Text = File.ReadAllText(ofd.FileName);
                }
            }
        }

        private void SaveFile(object sender, EventArgs e)
        {
            var rtb = ActiveEditor();
            if (rtb == null) return;
            using (var sfd = new SaveFileDialog { Filter = "Text Files|*.txt|All Files|*.*" })
            {
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    File.WriteAllText(sfd.FileName, rtb.Text);
                    tabControl.SelectedTab.Text = Path.GetFileName(sfd.FileName);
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
                    Text = "Тэмдэглэлийн дэвтэр",
                    Font = new Font("Segoe UI", 16f, FontStyle.Regular),
                    ForeColor = Color.FromArgb(30, 30, 30),
                    Location = new Point(24, 24),
                    AutoSize = true
                };

                var lblInfo = new Label
                {
                    Text =
                        "Version 1.0\n\n" +
                        "Хийсэн он: 2026 ПХ-4 (МУБИС)\n\n" +
                        "All rights reserved\n\n" +
                        "Оюутан: KH.Serikbol\n\n" +
                        "Оюутны код: M.SW23D061",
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