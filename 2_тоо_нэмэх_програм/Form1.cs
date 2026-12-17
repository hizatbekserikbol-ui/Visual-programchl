using System;
using System.Drawing;
using System.Windows.Forms;

namespace _2_тоо_нэмэх_програм
{
    public partial class Form1 : Form
    {
        private TextBox txtNum1;
        private TextBox txtNum2;
        private Button btnAdd;
        private Label lblResult;

        public Form1()
        {
            InitializeComponent();
            BuildUI();
        }

        private void BuildUI()
        {
            this.Text = "2 тоо нэмэх програм";
            this.Size = new Size(360, 220);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Font = new Font("Segoe UI", 10f);

            Label lbl1 = new Label { Text = "1-р тоо:", Location = new Point(25, 25), AutoSize = true };
            txtNum1 = new TextBox { Location = new Point(120, 22), Width = 190 };

            Label lbl2 = new Label { Text = "2-р тоо:", Location = new Point(25, 65), AutoSize = true };
            txtNum2 = new TextBox { Location = new Point(120, 62), Width = 190 };

            btnAdd = new Button { Text = "Нэмэх (+)", Location = new Point(120, 102), Size = new Size(190, 34) };
            btnAdd.Click += BtnAdd_Click;

            lblResult = new Label { Text = "Нийлбэр: -", Location = new Point(25, 148), AutoSize = true, Font = new Font("Segoe UI", 11f, FontStyle.Bold) };

            this.Controls.AddRange(new Control[] { lbl1, txtNum1, lbl2, txtNum2, btnAdd, lblResult });
            this.AcceptButton = btnAdd;
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            if (double.TryParse(txtNum1.Text.Trim(), out double a) && double.TryParse(txtNum2.Text.Trim(), out double b))
            {
                double sum = a + b;
                lblResult.Text = $"Нийлбэр: {sum}";
            }
            else
            {
                MessageBox.Show("Зөв тоон утга оруулна уу.", "Анхааруулга", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}