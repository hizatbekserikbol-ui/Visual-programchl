using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;

namespace WindowsFormsApp2
{
    public class Student
    {
        public string CodeOrName { get; set; }
        public string Phone { get; set; }
        public int Age { get; set; }
        public DateTime BirthDate { get; set; }
        public string Department { get; set; }
        public string Branch { get; set; }
        public bool HasScholarship { get; set; }
        public string StudyMode { get; set; }
        public List<string> Activities { get; set; } = new List<string>();
        public string Language { get; set; }
        public Image Photo { get; set; }
    }

    public partial class Form1 : Form
    {
        private readonly List<Student> students = new List<Student>();

        private TextBox textBox1;
        private Label lblTotal;
        private LinkLabel linkLabel1;

        private CheckBox chkScholarship;
        private RadioButton rdoDayStudy;
        private CheckedListBox checkedListBox1;
        private NumericUpDown numericUpDown1;
        private ComboBox comboBox1;
        private MaskedTextBox maskedTextBox1;
        private DateTimePicker dateTimePicker1;
        private Button button1;

        private ListBox lstLanguages;
        private PictureBox pictureBox1;

        private ListView listView1;
        private TreeView treeView1;
        private RichTextBox richTextBox1;
        private ProgressBar progressBar1;
        private ToolTip toolTip1;
        private NotifyIcon notifyIcon1;

        private const string PlaceholderText = "Бүртгэлийн мэдээлэл энд харагдана...";
        private const string DefaultCodeOrName = "M.SW23D061";
        private const string DefaultPhotoFileName = "IMG_0953.jpeg";

        // 1) Хамгийн найдвартай (файл зөөхгүй): IMG_0953.jpeg-ийн Base64-ийг энд тавина
        // PowerShell: [Convert]::ToBase64String([IO.File]::ReadAllBytes("IMG_0953.jpeg")) | Set-Clipboard
        private const string DefaultPhotoBase64 = "";

        private bool isUpdatingAge = false;

        public Form1()
        {
            InitializeComponent();
            BuildUI();
            WireEvents();
        }

        private Image LoadImageFromBytes(byte[] bytes)
        {
            using (var ms = new MemoryStream(bytes))
            using (var img = Image.FromStream(ms))
            {
                return (Image)img.Clone();
            }
        }

        private Image LoadEmbeddedPhoto()
        {
            Assembly asm = Assembly.GetExecutingAssembly();
            string resourceName = asm.GetManifestResourceNames()
                .FirstOrDefault(n => n.EndsWith(DefaultPhotoFileName, StringComparison.OrdinalIgnoreCase));

            if (string.IsNullOrEmpty(resourceName)) return null;

            using (Stream stream = asm.GetManifestResourceStream(resourceName))
            {
                if (stream == null) return null;
                using (var ms = new MemoryStream())
                {
                    stream.CopyTo(ms);
                    return LoadImageFromBytes(ms.ToArray());
                }
            }
        }

        private Image LoadDefaultPhoto()
        {
            if (!string.IsNullOrWhiteSpace(DefaultPhotoBase64))
            {
                return LoadImageFromBytes(Convert.FromBase64String(DefaultPhotoBase64));
            }

            Image embedded = LoadEmbeddedPhoto();
            if (embedded != null)
            {
                return embedded;
            }

            string[] candidatePaths =
            {
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory, DefaultPhotoFileName),
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets", DefaultPhotoFileName),
                Path.Combine(Directory.GetCurrentDirectory(), DefaultPhotoFileName)
            };

            foreach (string path in candidatePaths)
            {
                if (File.Exists(path))
                {
                    return LoadImageFromBytes(File.ReadAllBytes(path));
                }
            }

            return null;
        }

        private void SetDefaultPhoto()
        {
            pictureBox1.Image?.Dispose();
            pictureBox1.Image = LoadDefaultPhoto();
        }

        private void BuildUI()
        {
            this.Text = "Оюутны бүртгэлийн программ";
            this.Size = new Size(760, 740);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(245, 245, 245);

            textBox1 = new TextBox
            {
                Location = new Point(20, 18),
                Width = 145,
                Font = new Font("Segoe UI", 9.5f),
                Text = DefaultCodeOrName,
                ForeColor = Color.Gray
            };

            lblTotal = new Label
            {
                Text = "Нийт: 0",
                Location = new Point(210, 21),
                AutoSize = true,
                Font = new Font("Segoe UI", 9.5f)
            };

            linkLabel1 = new LinkLabel
            {
                Text = "Цэвэрлэх",
                Location = new Point(445, 21),
                AutoSize = true,
                Font = new Font("Segoe UI", 9.5f)
            };

            chkScholarship = new CheckBox
            {
                Text = "Тэтгэлэгтэй",
                Location = new Point(20, 62),
                AutoSize = true
            };

            rdoDayStudy = new RadioButton
            {
                Text = "Өдрийн сургалт",
                Location = new Point(20, 88),
                AutoSize = true,
                Checked = true
            };

            checkedListBox1 = new CheckedListBox
            {
                Location = new Point(20, 122),
                Size = new Size(145, 112),
                CheckOnClick = true,
                BorderStyle = BorderStyle.FixedSingle
            };

            numericUpDown1 = new NumericUpDown
            {
                Location = new Point(20, 248),
                Width = 145,
                Minimum = 15,
                Maximum = 80,
                Value = 18
            };

            comboBox1 = new ComboBox
            {
                Location = new Point(20, 302),
                Width = 145,
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            maskedTextBox1 = new MaskedTextBox
            {
                Location = new Point(20, 334),
                Width = 145,
                Mask = "0000-0000"
            };

            dateTimePicker1 = new DateTimePicker
            {
                Location = new Point(20, 366),
                Width = 145,
                Format = DateTimePickerFormat.Short
            };

            button1 = new Button
            {
                Text = "Бүртгэх",
                Location = new Point(20, 405),
                Size = new Size(145, 42),
                Font = new Font("Segoe UI", 11f, FontStyle.Bold),
                BackColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            button1.FlatAppearance.BorderColor = Color.DodgerBlue;
            button1.FlatAppearance.BorderSize = 1;

            lstLanguages = new ListBox
            {
                Location = new Point(210, 62),
                Size = new Size(145, 130),
                BorderStyle = BorderStyle.FixedSingle
            };

            Label lblPhotoTitle = new Label
            {
                Text = "Цээж зураг",
                Location = new Point(210, 198),
                AutoSize = true
            };

            pictureBox1 = new PictureBox
            {
                Location = new Point(210, 220),
                Size = new Size(145, 135),
                BackColor = Color.FromArgb(232, 232, 232),
                BorderStyle = BorderStyle.FixedSingle,
                SizeMode = PictureBoxSizeMode.Zoom,
                Cursor = Cursors.Hand
            };

            listView1 = new ListView
            {
                Location = new Point(415, 62),
                Size = new Size(305, 130),
                View = View.Details,
                FullRowSelect = true,
                GridLines = true,
                BorderStyle = BorderStyle.FixedSingle
            };

            treeView1 = new TreeView
            {
                Location = new Point(415, 202),
                Size = new Size(305, 135),
                BorderStyle = BorderStyle.FixedSingle
            };

            richTextBox1 = new RichTextBox
            {
                Location = new Point(415, 347),
                Size = new Size(305, 255),
                BorderStyle = BorderStyle.FixedSingle,
                Font = new Font("Segoe UI", 9.5f),
                ForeColor = Color.DimGray,
                Text = PlaceholderText
            };

            Label lblProgress = new Label
            {
                Text = "Бүртгэлийн явц",
                Location = new Point(20, 615),
                AutoSize = true
            };

            progressBar1 = new ProgressBar
            {
                Location = new Point(20, 642),
                Size = new Size(700, 24),
                Minimum = 0,
                Maximum = 100
            };

            toolTip1 = new ToolTip();
            notifyIcon1 = new NotifyIcon
            {
                Icon = SystemIcons.Information,
                Visible = false
            };

            this.Controls.AddRange(new Control[]
            {
                textBox1, lblTotal, linkLabel1,
                chkScholarship, rdoDayStudy, checkedListBox1, numericUpDown1,
                comboBox1, maskedTextBox1, dateTimePicker1, button1,
                lstLanguages, lblPhotoTitle, pictureBox1,
                listView1, treeView1, richTextBox1,
                lblProgress, progressBar1
            });
        }

        private void WireEvents()
        {
            this.Load += Form1_Load;
            this.FormClosing += Form1_FormClosing;

            textBox1.Enter += TextBox1_Enter;
            textBox1.Leave += TextBox1_Leave;
            textBox1.TextChanged += Input_Changed;

            maskedTextBox1.TextChanged += Input_Changed;
            maskedTextBox1.MaskInputRejected += maskedTextBox1_MaskInputRejected;

            comboBox1.SelectedIndexChanged += Input_Changed;
            checkedListBox1.ItemCheck += checkedListBox1_ItemCheck;
            lstLanguages.SelectedIndexChanged += Input_Changed;

            dateTimePicker1.ValueChanged += dateTimePicker1_ValueChanged;
            numericUpDown1.ValueChanged += Input_Changed;
            chkScholarship.CheckedChanged += Input_Changed;
            rdoDayStudy.CheckedChanged += Input_Changed;

            treeView1.AfterSelect += treeView1_AfterSelect;
            pictureBox1.Click += pictureBox1_Click;
            button1.Click += button1_Click;
            listView1.SelectedIndexChanged += listView1_SelectedIndexChanged;
            linkLabel1.LinkClicked += linkLabel1_LinkClicked;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            button1.Text = "Бүртгэх";
            linkLabel1.Text = "Цэвэрлэх";
            maskedTextBox1.Mask = "0000-0000";

            checkedListBox1.Items.Clear();
            checkedListBox1.Items.AddRange(new object[]
            {
                "Программчлал",
                "Өгөгдлийн бүтэц",
                "Алгоритм",
                "Өгөгдлийн сан",
                "Сүлжээ"
            });

            lstLanguages.Items.Clear();
            lstLanguages.Items.AddRange(new object[]
            {
                "Монгол",
                "Англи",
                "Орос",
                "Хятад",
                "Япон",
                "Солонгос"
            });
            lstLanguages.SelectedIndex = 0;

            comboBox1.Items.Clear();
            comboBox1.Items.AddRange(new object[]
            {
                "-- Тэнхим сонгох --",
                "Компьютерын ухаан",
                "Мэдээллийн технологи",
                "Программ хангамж",
                "Математик",
                "Физик"
            });
            comboBox1.SelectedIndex = 0;

            numericUpDown1.Minimum = 15;
            numericUpDown1.Maximum = 80;
            dateTimePicker1.MaxDate = DateTime.Today;

            isUpdatingAge = true;
            dateTimePicker1.Value = DateTime.Today.AddYears(-18);
            numericUpDown1.Value = 18;
            isUpdatingAge = false;

            treeView1.Nodes.Clear();
            treeView1.Nodes.Add(new TreeNode("Компьютерын ухаан"));
            treeView1.Nodes.Add(new TreeNode("Мэдээллийн технологи"));
            treeView1.Nodes.Add(new TreeNode("Программ хангамж"));

            TreeNode sciNode = new TreeNode("Байгалийн ухааны сургууль");
            sciNode.Nodes.Add(new TreeNode("Математик"));
            sciNode.Nodes.Add(new TreeNode("Физик"));
            treeView1.Nodes.Add(sciNode);
            treeView1.ExpandAll();

            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            SetDefaultPhoto();

            listView1.Columns.Clear();
            listView1.Columns.Add("Овог нэр", 125);
            listView1.Columns.Add("Утас", 95);
            listView1.Columns.Add("Нас", 75);

            progressBar1.Minimum = 0;
            progressBar1.Maximum = 100;

            UpdateTotalCount();
            UpdateProgress();
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            foreach (var s in students)
            {
                s.Photo?.Dispose();
            }
            students.Clear();

            pictureBox1.Image?.Dispose();
            pictureBox1.Image = null;

            if (notifyIcon1 != null)
            {
                notifyIcon1.Visible = false;
                notifyIcon1.Dispose();
            }
        }

        private void TextBox1_Enter(object sender, EventArgs e)
        {
            if (textBox1.Text == DefaultCodeOrName && textBox1.ForeColor == Color.Gray)
            {
                textBox1.Text = "";
                textBox1.ForeColor = Color.Black;
            }
        }

        private void TextBox1_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                textBox1.Text = DefaultCodeOrName;
                textBox1.ForeColor = Color.Gray;
            }
        }

        private void Input_Changed(object sender, EventArgs e)
        {
            UpdateProgress();
        }

        private void checkedListBox1_ItemCheck(object sender, ItemCheckEventArgs e)
        {
            BeginInvoke(new Action(UpdateProgress));
        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {
            if (isUpdatingAge) return;

            int age = DateTime.Today.Year - dateTimePicker1.Value.Year;
            if (dateTimePicker1.Value.Date > DateTime.Today.AddYears(-age))
            {
                age--;
            }

            if (age >= numericUpDown1.Minimum && age <= numericUpDown1.Maximum)
            {
                isUpdatingAge = true;
                numericUpDown1.Value = age;
                isUpdatingAge = false;
            }

            UpdateProgress();
        }

        private void maskedTextBox1_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {
            toolTip1.Show("Зөвхөн тоо оруулна уу", maskedTextBox1, 0, maskedTextBox1.Height, 1500);
        }

        private void treeView1_AfterSelect(object sender, TreeViewEventArgs e)
        {
            if (e.Node == null) return;

            int idx = comboBox1.Items.IndexOf(e.Node.Text);
            if (idx > 0)
            {
                comboBox1.SelectedIndex = idx;
            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Зураг|*.jpg;*.jpeg;*.png;*.bmp;*.gif";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    Image loaded = LoadImageFromBytes(File.ReadAllBytes(ofd.FileName));
                    pictureBox1.Image?.Dispose();
                    pictureBox1.Image = loaded;
                    UpdateProgress();
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string nameOrCode = (textBox1.ForeColor == Color.Gray) ? "" : textBox1.Text.Trim();
            if (string.IsNullOrWhiteSpace(nameOrCode))
            {
                Warn("Овог нэр эсвэл кодоо оруулна уу.");
                textBox1.Focus();
                return;
            }

            string rawPhone = new string(maskedTextBox1.Text.Where(char.IsDigit).ToArray());
            if (rawPhone.Length < 8)
            {
                Warn("8 оронтой утасны дугаар оруулна уу.");
                maskedTextBox1.Focus();
                return;
            }

            if (comboBox1.SelectedIndex <= 0)
            {
                Warn("Тэнхимээ сонгоно уу.");
                comboBox1.Focus();
                return;
            }

            List<string> selectedActivities = new List<string>();
            foreach (var item in checkedListBox1.CheckedItems)
            {
                selectedActivities.Add(item.ToString());
            }

            Image clonedPhoto = pictureBox1.Image != null ? (Image)pictureBox1.Image.Clone() : null;

            Student student = new Student
            {
                CodeOrName = nameOrCode,
                Phone = maskedTextBox1.Text,
                Age = (int)numericUpDown1.Value,
                BirthDate = dateTimePicker1.Value.Date,
                Department = comboBox1.SelectedItem.ToString(),
                Branch = treeView1.SelectedNode?.Text ?? comboBox1.SelectedItem.ToString(),
                HasScholarship = chkScholarship.Checked,
                StudyMode = rdoDayStudy.Checked ? "Өдрийн сургалт" : "Бусад",
                Activities = selectedActivities,
                Language = lstLanguages.SelectedItem?.ToString() ?? "Сонгоогүй",
                Photo = clonedPhoto
            };

            students.Add(student);
            UpdateTotalCount();
            ShowInRichText(student);

            ListViewItem lvi = new ListViewItem(student.CodeOrName);
            lvi.SubItems.Add(student.Phone);
            lvi.SubItems.Add(student.Age.ToString());
            lvi.Tag = student;
            listView1.Items.Add(lvi);

            notifyIcon1.Visible = true;
            notifyIcon1.BalloonTipTitle = "Бүртгэл амжилттай";
            notifyIcon1.BalloonTipText = $"{student.CodeOrName} бүртгэгдлээ.";
            notifyIcon1.ShowBalloonTip(2500);
        }

        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count == 1 &&
                listView1.SelectedItems[0].Tag is Student s)
            {
                ShowInRichText(s);
                if (s.Photo != null)
                {
                    pictureBox1.Image?.Dispose();
                    pictureBox1.Image = (Image)s.Photo.Clone();
                }
            }
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            textBox1.Text = DefaultCodeOrName;
            textBox1.ForeColor = Color.Gray;

            chkScholarship.Checked = false;
            rdoDayStudy.Checked = true;
            maskedTextBox1.Clear();
            comboBox1.SelectedIndex = 0;

            isUpdatingAge = true;
            numericUpDown1.Value = 18;
            dateTimePicker1.Value = DateTime.Today.AddYears(-18);
            isUpdatingAge = false;

            for (int i = 0; i < checkedListBox1.Items.Count; i++)
            {
                checkedListBox1.SetItemChecked(i, false);
            }

            if (lstLanguages.Items.Count > 0)
            {
                lstLanguages.SelectedIndex = 0;
            }

            SetDefaultPhoto();

            richTextBox1.ForeColor = Color.DimGray;
            richTextBox1.Text = PlaceholderText;

            UpdateProgress();
        }

        private void UpdateTotalCount()
        {
            lblTotal.Text = $"Нийт: {students.Count}";
        }

        private void UpdateProgress()
        {
            int score = 0;

            string nameOrCode = (textBox1.ForeColor == Color.Gray) ? "" : textBox1.Text.Trim();
            if (!string.IsNullOrWhiteSpace(nameOrCode)) score += 25;

            string digits = new string(maskedTextBox1.Text.Where(char.IsDigit).ToArray());
            if (digits.Length == 8) score += 25;

            if (comboBox1.SelectedIndex > 0) score += 20;
            if (checkedListBox1.CheckedItems.Count > 0) score += 15;
            if (pictureBox1.Image != null) score += 15;

            progressBar1.Value = Math.Min(progressBar1.Maximum, Math.Max(progressBar1.Minimum, score));
        }

        private void ShowInRichText(Student s)
        {
            string acts = s.Activities.Count > 0 ? string.Join(", ", s.Activities) : "Байхгүй";
            richTextBox1.ForeColor = Color.Black;
            richTextBox1.Text =
                $"Овог нэр / Код: {s.CodeOrName}\n" +
                $"Утас: {s.Phone}\n" +
                $"Нас: {s.Age}\n" +
                $"Төрсөн огноо: {s.BirthDate:yyyy-MM-dd}\n" +
                $"Тэнхим: {s.Department}\n" +
                $"Салбар: {s.Branch}\n" +
                $"Хэл: {s.Language}\n" +
                $"Сургалтын хэлбэр: {s.StudyMode}\n" +
                $"Тэтгэлэг: {(s.HasScholarship ? "Тийм" : "Үгүй")}\n" +
                $"Идэвх / Хичээл: {acts}";
        }

        private void Warn(string message)
        {
            MessageBox.Show(message, "Анхааруулга", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}