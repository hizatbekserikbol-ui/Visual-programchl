using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace Toli_Bichig
{
    public partial class Form1 : Form
    {
        private class WordEntry
        {
            public int Id { get; set; }
            public string Eng { get; set; }
            public string Mon { get; set; }
            public string Rus { get; set; }
        }

        private readonly string toliDbPath = Path.Combine(Application.StartupPath, "toli.db");
        private readonly string savedDbPath = Path.Combine(Application.StartupPath, "saved.db");

        private readonly List<WordEntry> allWords = new List<WordEntry>();
        private readonly List<WordEntry> savedWords = new List<WordEntry>();
        private int nextId = 1;
        private int? selectedWordId = null;

        private TextBox txtSearch, txtEng, txtMon, txtRus;
        private ComboBox cmbLang;
        private DataGridView dgvWords;
        private ListBox lstSaved;
        private Button btnAdd, btnEdit, btnDelete, btnClear, btnSaveWord, btnRemoveSaved, btnAbout;
        private Label lblStatus;

        public Form1()
        {
            InitializeComponent();
            BuildCustomUI();
            this.Load += Form1_Load;
        }

        private void BuildCustomUI()
        {
            this.Text = "Гурван хэлний толь бичиг";
            this.Size = new Size(880, 560);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Font = new Font("Segoe UI", 9.5f);

            Label lblSearch = new Label { Text = "Хайх:", Location = new Point(15, 18), AutoSize = true };
            txtSearch = new TextBox { Location = new Point(60, 15), Width = 470 };

            Label lblLang = new Label { Text = "Хэл:", Location = new Point(545, 18), AutoSize = true };
            cmbLang = new ComboBox { Location = new Point(585, 15), Width = 255, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbLang.Items.AddRange(new object[] { "Бүгд", "Англи", "Монгол", "Орос" });
            cmbLang.SelectedIndex = 0;

            Label lblWordsTitle = new Label { Text = "toli.db · words", Location = new Point(15, 52), AutoSize = true, ForeColor = Color.DimGray };
            dgvWords = new DataGridView
            {
                Location = new Point(15, 75),
                Size = new Size(550, 320),
                ReadOnly = true,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White
            };

            Label lblSavedTitle = new Label { Text = "saved.db · saved_words", Location = new Point(580, 52), AutoSize = true, ForeColor = Color.DimGray };
            lstSaved = new ListBox { Location = new Point(580, 75), Size = new Size(260, 280) };
            btnRemoveSaved = new Button { Text = "Хасах", Location = new Point(580, 362), Size = new Size(260, 33) };

            Label lblEng = new Label { Text = "Англи", Location = new Point(15, 415), AutoSize = true };
            txtEng = new TextBox { Location = new Point(62, 412), Width = 185 };

            Label lblMon = new Label { Text = "Монгол", Location = new Point(262, 415), AutoSize = true };
            txtMon = new TextBox { Location = new Point(318, 412), Width = 185 };

            Label lblRus = new Label { Text = "Орос", Location = new Point(520, 415), AutoSize = true };
            txtRus = new TextBox { Location = new Point(560, 412), Width = 280 };

            btnAdd = new Button { Text = "+ Нэмэх", Location = new Point(15, 450), Size = new Size(115, 35) };
            btnEdit = new Button { Text = "Засах", Location = new Point(138, 450), Size = new Size(115, 35) };
            btnDelete = new Button { Text = "Устгах", Location = new Point(261, 450), Size = new Size(115, 35) };
            btnClear = new Button { Text = "Цэвэрлэх", Location = new Point(384, 450), Size = new Size(115, 35) };
            btnSaveWord = new Button { Text = "Санах", Location = new Point(507, 450), Size = new Size(160, 35) };
            btnAbout = new Button { Text = "тухай", Location = new Point(675, 450), Size = new Size(165, 35) };
            btnAbout.Click += BtnAbout_Click;

            lblStatus = new Label { Text = "Нийт: 0 үг · Санасан: 0", Location = new Point(15, 495), AutoSize = true, ForeColor = Color.DimGray };

            this.Controls.AddRange(new Control[]
            {
                lblSearch, txtSearch, lblLang, cmbLang,
                lblWordsTitle, dgvWords, lblSavedTitle, lstSaved, btnRemoveSaved,
                lblEng, txtEng, lblMon, txtMon, lblRus, txtRus,
                btnAdd, btnEdit, btnDelete, btnClear, btnSaveWord, btnAbout, lblStatus
            });

            txtSearch.TextChanged += (s, e) => RefreshWordsGrid();
            cmbLang.SelectedIndexChanged += (s, e) => RefreshWordsGrid();
            dgvWords.CellClick += DgvWords_CellClick;
            btnAdd.Click += BtnAdd_Click;
            btnEdit.Click += BtnEdit_Click;
            btnDelete.Click += BtnDelete_Click;
            btnClear.Click += (s, e) => ClearInputs();
            btnSaveWord.Click += BtnSaveWord_Click;
            btnRemoveSaved.Click += BtnRemoveSaved_Click;
        }

        private void BtnAbout_Click(object sender, EventArgs e)
        {
            using (var dlg = new Form())
            {
                dlg.Text = "Програмын тухай";
                dlg.ClientSize = new Size(440, 235);
                dlg.StartPosition = FormStartPosition.CenterParent;
                dlg.FormBorderStyle = FormBorderStyle.FixedDialog;
                dlg.MaximizeBox = false;
                dlg.MinimizeBox = false;
                dlg.BackColor = Color.White;
                dlg.Font = new Font("Segoe UI", 9.5f);

                var picInfo = new PictureBox
                {
                    Image = SystemIcons.Information.ToBitmap(),
                    Location = new Point(28, 28),
                    Size = new Size(36, 36),
                    SizeMode = PictureBoxSizeMode.StretchImage
                };

                var lblTitle = new Label
                {
                    Text = "Толь бичиг",
                    Font = new Font("Segoe UI", 10.5f, FontStyle.Bold),
                    ForeColor = Color.FromArgb(20, 60, 130),
                    Location = new Point(82, 26),
                    AutoSize = true
                };

                var lblVersion = new Label
                {
                    Text = "Хувилбар: 1.0.0.0",
                    ForeColor = Color.FromArgb(20, 60, 130),
                    Location = new Point(82, 48),
                    AutoSize = true
                };

                var lblDesc = new Label
                {
                    Text = "Англи - Орос - Монгол толь бичиг.",
                    Location = new Point(82, 82),
                    AutoSize = true
                };

                var lblAuthor = new Label
                {
                    Text = "Оюутны код: M.M.SW23D061\nОюутан: Х.Серикбол\nCopyright © 2026",
                    Location = new Point(82, 114),
                    AutoSize = true
                };

                var bottomBar = new Panel
                {
                    Dock = DockStyle.Bottom,
                    Height = 48,
                    BackColor = Color.FromArgb(242, 242, 242)
                };

                var btnOk = new Button
                {
                    Text = "OK",
                    Size = new Size(95, 28),
                    Location = new Point(328, 10),
                    DialogResult = DialogResult.OK
                };

                bottomBar.Controls.Add(btnOk);
                dlg.Controls.AddRange(new Control[] { picInfo, lblTitle, lblVersion, lblDesc, lblAuthor, bottomBar });
                dlg.AcceptButton = btnOk;
                dlg.ShowDialog(this);
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadDataFromFiles();
            RefreshWordsGrid();
            RefreshSavedList();
        }

        private void LoadDataFromFiles()
        {
            allWords.Clear();
            savedWords.Clear();

            if (File.Exists(toliDbPath))
            {
                foreach (var line in File.ReadAllLines(toliDbPath))
                {
                    var parts = line.Split('\t');
                    if (parts.Length >= 4 && int.TryParse(parts[0], out int id))
                    {
                        allWords.Add(new WordEntry { Id = id, Eng = parts[1], Mon = parts[2], Rus = parts[3] });
                    }
                }
            }
            else
            {
                var seed = new[]
                {
                    ("one", "нэг", "один"),
                    ("two", "хоёр", "два"),
                    ("three", "гурав", "три"),
                    ("four", "дөрөв", "четыре"),
                    ("five", "тав", "пять"),
                    ("six", "зургаа", "шесть"),
                    ("seven", "долоо", "семь"),
                    ("eight", "найм", "восемь"),
                    ("nine", "ес", "девять"),
                    ("ten", "арав", "десять")
                };

                int id = 1;
                foreach (var item in seed)
                {
                    allWords.Add(new WordEntry { Id = id++, Eng = item.Item1, Mon = item.Item2, Rus = item.Item3 });
                }
                SaveWordsToFile();
            }

            if (File.Exists(savedDbPath))
            {
                foreach (var line in File.ReadAllLines(savedDbPath))
                {
                    var parts = line.Split('\t');
                    if (parts.Length >= 4 && int.TryParse(parts[0], out int id))
                    {
                        savedWords.Add(new WordEntry { Id = id, Eng = parts[1], Mon = parts[2], Rus = parts[3] });
                    }
                }
            }

            nextId = (allWords.Count > 0 ? allWords.Max(w => w.Id) : 0) + 1;
        }

        private void SaveWordsToFile()
        {
            var lines = allWords.OrderBy(w => w.Id)
                .Select(w => $"{w.Id}\t{w.Eng}\t{w.Mon}\t{w.Rus}");
            File.WriteAllLines(toliDbPath, lines);
        }

        private void SaveSavedWordsToFile()
        {
            var lines = savedWords.OrderBy(w => w.Id)
                .Select(w => $"{w.Id}\t{w.Eng}\t{w.Mon}\t{w.Rus}");
            File.WriteAllLines(savedDbPath, lines);
        }

        private void RefreshWordsGrid()
        {
            string q = txtSearch.Text.Trim().ToLower();
            string lang = cmbLang.SelectedItem?.ToString() ?? "Бүгд";

            var filtered = allWords.Where(w =>
            {
                if (string.IsNullOrEmpty(q)) return true;
                if (lang == "Англи") return w.Eng.ToLower().Contains(q);
                if (lang == "Монгол") return w.Mon.ToLower().Contains(q);
                if (lang == "Орос") return w.Rus.ToLower().Contains(q);
                return w.Eng.ToLower().Contains(q) || w.Mon.ToLower().Contains(q) || w.Rus.ToLower().Contains(q);
            })
            .OrderBy(w => w.Id)
            .Select(w => new
            {
                Dugar = w.Id,
                Англи = w.Eng,
                Монгол = w.Mon,
                Орос = w.Rus
            })
            .ToList();

            dgvWords.DataSource = filtered;
            if (dgvWords.Columns["Dugar"] != null)
                dgvWords.Columns["Dugar"].HeaderText = "№";

            UpdateStatus();
        }

        private void RefreshSavedList()
        {
            lstSaved.Items.Clear();
            foreach (var w in savedWords.OrderBy(x => x.Id))
            {
                lstSaved.Items.Add($"{w.Id}: {w.Eng} - {w.Mon} ({w.Rus})");
            }
            UpdateStatus();
        }

        private void DgvWords_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvWords.Rows[e.RowIndex].Cells["Dugar"].Value != null)
            {
                selectedWordId = Convert.ToInt32(dgvWords.Rows[e.RowIndex].Cells["Dugar"].Value);
                txtEng.Text = dgvWords.Rows[e.RowIndex].Cells["Англи"].Value?.ToString();
                txtMon.Text = dgvWords.Rows[e.RowIndex].Cells["Монгол"].Value?.ToString();
                txtRus.Text = dgvWords.Rows[e.RowIndex].Cells["Орос"].Value?.ToString();
            }
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtEng.Text) || string.IsNullOrWhiteSpace(txtMon.Text) || string.IsNullOrWhiteSpace(txtRus.Text))
            {
                MessageBox.Show("Бүх талбарыг бөглөнө үү.");
                return;
            }

            allWords.Add(new WordEntry
            {
                Id = nextId++,
                Eng = txtEng.Text.Trim(),
                Mon = txtMon.Text.Trim(),
                Rus = txtRus.Text.Trim()
            });

            SaveWordsToFile();
            ClearInputs();
            RefreshWordsGrid();
        }

        private void BtnEdit_Click(object sender, EventArgs e)
        {
            if (selectedWordId == null)
            {
                MessageBox.Show("Засах мөрөө сонгоно уу.");
                return;
            }

            var word = allWords.FirstOrDefault(w => w.Id == selectedWordId.Value);
            if (word != null)
            {
                word.Eng = txtEng.Text.Trim();
                word.Mon = txtMon.Text.Trim();
                word.Rus = txtRus.Text.Trim();
                SaveWordsToFile();
                RefreshWordsGrid();
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (selectedWordId == null)
            {
                MessageBox.Show("Устгах мөрөө сонгоно уу.");
                return;
            }

            allWords.RemoveAll(w => w.Id == selectedWordId.Value);
            SaveWordsToFile();
            ClearInputs();
            RefreshWordsGrid();
        }

        private void BtnSaveWord_Click(object sender, EventArgs e)
        {
            if (selectedWordId == null)
            {
                MessageBox.Show("Санах үгээ сонгоно уу.");
                return;
            }

            var word = allWords.FirstOrDefault(w => w.Id == selectedWordId.Value);
            if (word != null && !savedWords.Any(s => s.Id == word.Id))
            {
                savedWords.Add(new WordEntry
                {
                    Id = word.Id,
                    Eng = word.Eng,
                    Mon = word.Mon,
                    Rus = word.Rus
                });
                SaveSavedWordsToFile();
                RefreshSavedList();
            }
        }

        private void BtnRemoveSaved_Click(object sender, EventArgs e)
        {
            if (lstSaved.SelectedItem == null)
            {
                MessageBox.Show("Хасах үгээ жагсаалтаас сонгоно уу.");
                return;
            }

            string item = lstSaved.SelectedItem.ToString();
            int idx = item.IndexOf(':');
            if (idx > 0 && int.TryParse(item.Substring(0, idx), out int id))
            {
                savedWords.RemoveAll(s => s.Id == id);
                SaveSavedWordsToFile();
                RefreshSavedList();
            }
        }

        private void ClearInputs()
        {
            selectedWordId = null;
            txtEng.Clear();
            txtMon.Clear();
            txtRus.Clear();
        }

        private void UpdateStatus()
        {
            lblStatus.Text = $"Нийт: {allWords.Count} үг · Санасан: {savedWords.Count}";
        }
    }
}