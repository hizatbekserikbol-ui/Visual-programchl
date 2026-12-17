using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.Windows.Forms;

namespace ShapeApp
{
    public partial class Form1 : Form
    {
        private enum ShapeKind
        {
            Rectangle,
            Circle,
            Triangle,
            Line
        }

        private class DrawnShape
        {
            public ShapeKind Kind { get; set; }
            public Rectangle Bounds { get; set; }
            public Color StrokeColor { get; set; }
            public Color FillColor { get; set; }
            public int Thickness { get; set; }
        }

        private readonly List<DrawnShape> shapes = new List<DrawnShape>();
        private DrawnShape previewShape = null;
        private bool isDrawing = false;
        private Point startPoint;

        private ComboBox cmbShape;
        private ComboBox cmbColor;
        private ComboBox cmbFillColor;
        private NumericUpDown numThickness;
        private Button btnStrokeDialog;
        private Button btnFillDialog;
        private Button btnClear;
        private Button btnSave;
        private Panel canvasPanel;
        private Label lblInfo;

        public Form1()
        {
            InitializeComponent();
            BuildShapeAppUI();
        }

        private void BuildShapeAppUI()
        {
            Text = "ShapeApp - Геометрийн дүрсийн програм";
            Size = new Size(1060, 640);
            StartPosition = FormStartPosition.CenterScreen;
            Font = new Font("Segoe UI", 9.5f);

            var topPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 56,
                BackColor = Color.FromArgb(245, 247, 250),
                Padding = new Padding(10, 10, 10, 10)
            };

            var lblShape = new Label { Text = "Дүрс:", Location = new Point(12, 18), AutoSize = true };
            cmbShape = new ComboBox
            {
                Location = new Point(54, 14),
                Width = 115,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbShape.Items.AddRange(new object[] { "Rectangle", "Circle", "Triangle", "Line" });
            cmbShape.SelectedIndex = 0;

            var lblColor = new Label { Text = "Хүрээ:", Location = new Point(178, 18), AutoSize = true };
            cmbColor = new ComboBox
            {
                Location = new Point(226, 14),
                Width = 105,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbColor.Items.AddRange(new object[] { "Blue", "Red", "Green", "Orange", "Purple", "Black" });
            cmbColor.SelectedIndex = 0;

            btnStrokeDialog = new Button
            {
                Text = "Хүрээ өнгө",
                Location = new Point(336, 13),
                Size = new Size(88, 28)
            };
            btnStrokeDialog.Click += BtnStrokeDialog_Click;

            var lblFill = new Label { Text = "Дүүргэлт:", Location = new Point(432, 18), AutoSize = true };
            cmbFillColor = new ComboBox
            {
                Location = new Point(494, 14),
                Width = 105,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbFillColor.Items.AddRange(new object[] { "LightBlue", "Transparent", "LightCoral", "LightGreen", "Khaki", "Plum" });
            cmbFillColor.SelectedIndex = 0;

            btnFillDialog = new Button
            {
                Text = "Дүүргэлт өнгө",
                Location = new Point(604, 13),
                Size = new Size(98, 28)
            };
            btnFillDialog.Click += BtnFillDialog_Click;

            var lblThick = new Label { Text = "Зузаан:", Location = new Point(710, 18), AutoSize = true };
            numThickness = new NumericUpDown
            {
                Location = new Point(764, 15),
                Width = 52,
                Minimum = 1,
                Maximum = 20,
                Value = 2
            };

            btnClear = new Button
            {
                Text = "Цэвэрлэх",
                Location = new Point(826, 13),
                Size = new Size(88, 28)
            };
            btnClear.Click += (s, e) =>
            {
                shapes.Clear();
                previewShape = null;
                lblInfo.Text = "Дүрс сонгоод самбар дээр хулганаар чирж зурна уу.";
                canvasPanel.Invalidate();
            };

            btnSave = new Button
            {
                Text = "PNG Хадгалах",
                Location = new Point(922, 13),
                Size = new Size(110, 28),
                BackColor = Color.FromArgb(220, 242, 224)
            };
            btnSave.Click += BtnSave_Click;

            topPanel.Controls.AddRange(new Control[]
            {
                lblShape, cmbShape, lblColor, cmbColor, btnStrokeDialog,
                lblFill, cmbFillColor, btnFillDialog, lblThick, numThickness,
                btnClear, btnSave
            });

            canvasPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White
            };
            typeof(Panel).InvokeMember(
                "DoubleBuffered",
                System.Reflection.BindingFlags.SetProperty | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic,
                null,
                canvasPanel,
                new object[] { true });

            canvasPanel.MouseDown += CanvasPanel_MouseDown;
            canvasPanel.MouseMove += CanvasPanel_MouseMove;
            canvasPanel.MouseUp += CanvasPanel_MouseUp;
            canvasPanel.Paint += CanvasPanel_Paint;

            var bottomPanel = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 34,
                BackColor = Color.FromArgb(240, 240, 240)
            };

            lblInfo = new Label
            {
                Text = "Дүрс сонгоод самбар дээр хулганаар чирж зурна уу.",
                Location = new Point(14, 8),
                AutoSize = true,
                ForeColor = Color.FromArgb(40, 40, 40)
            };
            bottomPanel.Controls.Add(lblInfo);

            Controls.Add(canvasPanel);
            Controls.Add(topPanel);
            Controls.Add(bottomPanel);
        }

        private ShapeKind GetSelectedShapeKind()
        {
            switch (cmbShape.SelectedItem?.ToString())
            {
                case "Circle": return ShapeKind.Circle;
                case "Triangle": return ShapeKind.Triangle;
                case "Line": return ShapeKind.Line;
                default: return ShapeKind.Rectangle;
            }
        }

        private Color GetSelectedStrokeColor()
        {
            switch (cmbColor.SelectedItem?.ToString())
            {
                case "Red": return Color.Crimson;
                case "Green": return Color.ForestGreen;
                case "Orange": return Color.DarkOrange;
                case "Purple": return Color.MediumPurple;
                case "Black": return Color.Black;
                default: return Color.RoyalBlue;
            }
        }

        private Color GetSelectedFillColor()
        {
            switch (cmbFillColor.SelectedItem?.ToString())
            {
                case "Transparent": return Color.Transparent;
                case "LightCoral": return Color.FromArgb(140, Color.LightCoral);
                case "LightGreen": return Color.FromArgb(140, Color.LightGreen);
                case "Khaki": return Color.FromArgb(140, Color.Khaki);
                case "Plum": return Color.FromArgb(140, Color.Plum);
                default: return Color.FromArgb(140, Color.LightSkyBlue);
            }
        }

        private void BtnStrokeDialog_Click(object sender, EventArgs e)
        {
            using (var cd = new ColorDialog())
            {
                cd.Color = ActiveStrokeColor();
                if (cd.ShowDialog() == DialogResult.OK)
                {
                    if (!cmbColor.Items.Contains("Custom"))
                    {
                        cmbColor.Items.Add("Custom");
                    }
                    cmbColor.Tag = cd.Color;
                    cmbColor.SelectedItem = "Custom";
                }
            }
        }

        private void BtnFillDialog_Click(object sender, EventArgs e)
        {
            using (var cd = new ColorDialog())
            {
                cd.Color = ActiveFillColor();
                if (cd.ShowDialog() == DialogResult.OK)
                {
                    if (!cmbFillColor.Items.Contains("Custom"))
                    {
                        cmbFillColor.Items.Add("Custom");
                    }
                    cmbFillColor.Tag = Color.FromArgb(150, cd.Color);
                    cmbFillColor.SelectedItem = "Custom";
                }
            }
        }

        private Color ActiveStrokeColor()
        {
            if (cmbColor.SelectedItem?.ToString() == "Custom" && cmbColor.Tag is Color c)
            {
                return c;
            }
            return GetSelectedStrokeColor();
        }

        private Color ActiveFillColor()
        {
            if (cmbFillColor.SelectedItem?.ToString() == "Custom" && cmbFillColor.Tag is Color c)
            {
                return c;
            }
            return GetSelectedFillColor();
        }

        private Rectangle MakeNormalizedRect(Point p1, Point p2)
        {
            int x = Math.Min(p1.X, p2.X);
            int y = Math.Min(p1.Y, p2.Y);
            int w = Math.Abs(p2.X - p1.X);
            int h = Math.Abs(p2.Y - p1.Y);
            return new Rectangle(x, y, w, h);
        }

        private void CanvasPanel_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left) return;
            isDrawing = true;
            startPoint = e.Location;
            previewShape = new DrawnShape
            {
                Kind = GetSelectedShapeKind(),
                Bounds = new Rectangle(e.Location, Size.Empty),
                StrokeColor = ActiveStrokeColor(),
                FillColor = ActiveFillColor(),
                Thickness = (int)numThickness.Value
            };
        }

        private void CanvasPanel_MouseMove(object sender, MouseEventArgs e)
        {
            if (!isDrawing || previewShape == null) return;

            previewShape.Bounds = previewShape.Kind == ShapeKind.Line
                ? new Rectangle(startPoint.X, startPoint.Y, e.X - startPoint.X, e.Y - startPoint.Y)
                : MakeNormalizedRect(startPoint, e.Location);

            UpdateShapeMetrics(previewShape);
            canvasPanel.Invalidate();
        }

        private void CanvasPanel_MouseUp(object sender, MouseEventArgs e)
        {
            if (!isDrawing || previewShape == null) return;
            isDrawing = false;

            if (previewShape.Kind == ShapeKind.Line)
            {
                previewShape.Bounds = new Rectangle(startPoint.X, startPoint.Y, e.X - startPoint.X, e.Y - startPoint.Y);
            }
            else
            {
                previewShape.Bounds = MakeNormalizedRect(startPoint, e.Location);
            }

            if (Math.Abs(previewShape.Bounds.Width) > 2 || Math.Abs(previewShape.Bounds.Height) > 2)
            {
                shapes.Add(previewShape);
                UpdateShapeMetrics(previewShape);
            }

            previewShape = null;
            canvasPanel.Invalidate();
        }

        private void UpdateShapeMetrics(DrawnShape s)
        {
            int w = Math.Abs(s.Bounds.Width);
            int h = Math.Abs(s.Bounds.Height);

            switch (s.Kind)
            {
                case ShapeKind.Rectangle:
                    lblInfo.Text = $"Rectangle | Өргөн: {w}px, Өндөр: {h}px | Талбай: {w * h}px² | Хүрээ: {2 * (w + h)}px";
                    break;
                case ShapeKind.Circle:
                    double rx = w / 2.0;
                    double ry = h / 2.0;
                    double area = Math.PI * rx * ry;
                    double perim = Math.PI * (3 * (rx + ry) - Math.Sqrt((3 * rx + ry) * (rx + 3 * ry)));
                    lblInfo.Text = $"Circle | Диаметр: {w}x{h}px | Талбай: {area:F1}px² | Хүрээ: {perim:F1}px";
                    break;
                case ShapeKind.Triangle:
                    double triArea = 0.5 * w * h;
                    lblInfo.Text = $"Triangle | Суурь: {w}px, Өндөр: {h}px | Талбай: {triArea:F1}px²";
                    break;
                case ShapeKind.Line:
                    double len = Math.Sqrt(w * w + h * h);
                    lblInfo.Text = $"Line | Урт: {len:F1}px (ΔX: {w}px, ΔY: {h}px)";
                    break;
            }
        }

        private void CanvasPanel_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            foreach (var shape in shapes)
            {
                DrawSingleShape(e.Graphics, shape);
            }

            if (previewShape != null)
            {
                DrawSingleShape(e.Graphics, previewShape);
            }
        }

        private void DrawSingleShape(Graphics g, DrawnShape shape)
        {
            using (var pen = new Pen(shape.StrokeColor, shape.Thickness))
            using (var brush = new SolidBrush(shape.FillColor))
            {
                var r = shape.Bounds;
                switch (shape.Kind)
                {
                    case ShapeKind.Rectangle:
                        if (r.Width > 0 && r.Height > 0)
                        {
                            if (shape.FillColor != Color.Transparent) g.FillRectangle(brush, r);
                            g.DrawRectangle(pen, r);
                        }
                        break;
                    case ShapeKind.Circle:
                        if (r.Width > 0 && r.Height > 0)
                        {
                            if (shape.FillColor != Color.Transparent) g.FillEllipse(brush, r);
                            g.DrawEllipse(pen, r);
                        }
                        break;
                    case ShapeKind.Triangle:
                        if (r.Width > 0 && r.Height > 0)
                        {
                            Point[] pts =
                            {
                                new Point(r.Left + r.Width / 2, r.Top),
                                new Point(r.Left, r.Bottom),
                                new Point(r.Right, r.Bottom)
                            };
                            if (shape.FillColor != Color.Transparent) g.FillPolygon(brush, pts);
                            g.DrawPolygon(pen, pts);
                        }
                        break;
                    case ShapeKind.Line:
                        g.DrawLine(pen, r.Left, r.Top, r.Left + r.Width, r.Top + r.Height);
                        break;
                }
            }
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            using (var sfd = new SaveFileDialog { Filter = "PNG Image|*.png", FileName = "shapes.png" })
            {
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    using (var bmp = new Bitmap(canvasPanel.Width, canvasPanel.Height))
                    {
                        canvasPanel.DrawToBitmap(bmp, new Rectangle(0, 0, bmp.Width, bmp.Height));
                        bmp.Save(sfd.FileName, ImageFormat.Png);
                    }
                    MessageBox.Show("Зураг амжилттай хадгалагдлаа.", "ShapeApp", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }
    }
}