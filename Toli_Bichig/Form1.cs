using System;
using System.Collections.Generic;
using System.Data.SQLite;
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

        private readonly string toliDbPath;
        private readonly string savedDbPath;

        private readonly List<WordEntry> allWords = new List<WordEntry>();
        private readonly List<WordEntry> savedWords = new List<WordEntry>();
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
            toliDbPath = InitializeDatabaseFile("toli.db");
            savedDbPath = InitializeDatabaseFile("saved.db");
            BuildCustomUI();
            this.Load += Form1_Load;
        }

        private static string InitializeDatabaseFile(string fileName)
        {
            string appDataDir = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "Toli_Bichig",
                "Database"
            );
            Directory.CreateDirectory(appDataDir);

            string destPath = Path.Combine(appDataDir, fileName);
            if (File.Exists(destPath) && new FileInfo(destPath).Length > 0)
            {
                return destPath;
            }

            string[] candidateSources =
            {
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Database", fileName),
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory, fileName),
                Path.Combine(Application.StartupPath, "Database", fileName),
                Path.Combine(Application.StartupPath, fileName)
            };

            foreach (string sourcePath in candidateSources)
            {
                if (File.Exists(sourcePath) && new FileInfo(sourcePath).Length > 0)
                {
                    File.Copy(sourcePath, destPath, true);
                    break;
                }
            }

            return destPath;
        }

        private void EnsureDatabases()
        {
            using (var conn = new SQLiteConnection($"Data Source={toliDbPath};Version=3;"))
            {
                conn.Open();
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = @"
                        CREATE TABLE IF NOT EXISTS words (
                            id INTEGER PRIMARY KEY AUTOINCREMENT,
                            eng TEXT NOT NULL,
                            mon TEXT NOT NULL,
                            rus TEXT NOT NULL
                        );";
                    cmd.ExecuteNonQuery();
                }
            }

            using (var conn = new SQLiteConnection($"Data Source={savedDbPath};Version=3;"))
            {
                conn.Open();
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = @"
                        CREATE TABLE IF NOT EXISTS saved_words (
                            id INTEGER PRIMARY KEY,
                            eng TEXT NOT NULL,
                            mon TEXT NOT NULL,
                            rus TEXT NOT NULL
                        );";
                    cmd.ExecuteNonQuery();
                }
            }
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
            EnsureDatabases();
            LoadDataFromSqlite();
            RefreshWordsGrid();
            RefreshSavedList();
        }

        private void LoadDataFromSqlite()
        {
            allWords.Clear();
            savedWords.Clear();

            using (var conn = new SQLiteConnection($"Data Source={toliDbPath};Version=3;"))
            {
                conn.Open();
                using (var cmd = new SQLiteCommand("SELECT id, eng, mon, rus FROM words ORDER BY id", conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        allWords.Add(new WordEntry
                        {
                            Id = Convert.ToInt32(reader["id"]),
                            Eng = reader["eng"]?.ToString() ?? "",
                            Mon = reader["mon"]?.ToString() ?? "",
                            Rus = reader["rus"]?.ToString() ?? ""
                        });
                    }
                }
            }

            using (var conn = new SQLiteConnection($"Data Source={savedDbPath};Version=3;"))
            {
                conn.Open();
                using (var cmd = new SQLiteCommand("SELECT id, eng, mon, rus FROM saved_words ORDER BY id", conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        savedWords.Add(new WordEntry
                        {
                            Id = Convert.ToInt32(reader["id"]),
                            Eng = reader["eng"]?.ToString() ?? "",
                            Mon = reader["mon"]?.ToString() ?? "",
                            Rus = reader["rus"]?.ToString() ?? ""
                        });
                    }
                }
            }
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

            using (var conn = new SQLiteConnection($"Data Source={toliDbPath};Version=3;"))
            {
                conn.Open();
                using (var cmd = new SQLiteCommand("INSERT INTO words (eng, mon, rus) VALUES (@eng, @mon, @rus)", conn))
                {
                    cmd.Parameters.AddWithValue("@eng", txtEng.Text.Trim());
                    cmd.Parameters.AddWithValue("@mon", txtMon.Text.Trim());
                    cmd.Parameters.AddWithValue("@rus", txtRus.Text.Trim());
                    cmd.ExecuteNonQuery();
                }
            }

            LoadDataFromSqlite();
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

            using (var conn = new SQLiteConnection($"Data Source={toliDbPath};Version=3;"))
            {
                conn.Open();
                using (var cmd = new SQLiteCommand("UPDATE words SET eng = @eng, mon = @mon, rus = @rus WHERE id = @id", conn))
                {
                    cmd.Parameters.AddWithValue("@id", selectedWordId.Value);
                    cmd.Parameters.AddWithValue("@eng", txtEng.Text.Trim());
                    cmd.Parameters.AddWithValue("@mon", txtMon.Text.Trim());
                    cmd.Parameters.AddWithValue("@rus", txtRus.Text.Trim());
                    cmd.ExecuteNonQuery();
                }
            }

            LoadDataFromSqlite();
            RefreshWordsGrid();
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (selectedWordId == null)
            {
                MessageBox.Show("Устгах мөрөө сонгоно уу.");
                return;
            }

            using (var conn = new SQLiteConnection($"Data Source={toliDbPath};Version=3;"))
            {
                conn.Open();
                using (var cmd = new SQLiteCommand("DELETE FROM words WHERE id = @id", conn))
                {
                    cmd.Parameters.AddWithValue("@id", selectedWordId.Value);
                    cmd.ExecuteNonQuery();
                }
            }

            LoadDataFromSqlite();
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
            if (word == null) return;

            using (var conn = new SQLiteConnection($"Data Source={savedDbPath};Version=3;"))
            {
                conn.Open();
                using (var cmd = new SQLiteCommand("INSERT OR IGNORE INTO saved_words (id, eng, mon, rus) VALUES (@id, @eng, @mon, @rus)", conn))
                {
                    cmd.Parameters.AddWithValue("@id", word.Id);
                    cmd.Parameters.AddWithValue("@eng", word.Eng);
                    cmd.Parameters.AddWithValue("@mon", word.Mon);
                    cmd.Parameters.AddWithValue("@rus", word.Rus);
                    cmd.ExecuteNonQuery();
                }
            }

            LoadDataFromSqlite();
            RefreshSavedList();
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
                using (var conn = new SQLiteConnection($"Data Source={savedDbPath};Version=3;"))
                {
                    conn.Open();
                    using (var cmd = new SQLiteCommand("DELETE FROM saved_words WHERE id = @id", conn))
                    {
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.ExecuteNonQuery();
                    }
                }

                LoadDataFromSqlite();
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