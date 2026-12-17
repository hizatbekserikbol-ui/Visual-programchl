using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Windows.Forms;

namespace paint_mouse_event
{
    public partial class Form1 : Form
    {
        private enum ToolMode
        {
            Pen,
            Eraser,
            Line,
            Rectangle,
            Circle,
            Triangle
        }

        private enum DrawStyleMode
        {
            Outline,
            Fill
        }

        private Bitmap canvasBitmap;
        private Graphics canvasGraphics;
        private PictureBox picCanvas;

        private readonly Stack<Bitmap> undoStack = new Stack<Bitmap>();
        private const int MaxUndoSteps = 25;

        private bool isDrawing = false;
        private bool hasStrokeStarted = false;
        private Point startPoint;
        private Point lastPoint;
        private Point currentPoint;

        private ToolMode currentTool = ToolMode.Pen;
        private DrawStyleMode currentStyle = DrawStyleMode.Outline;
        private Color currentColor = Color.Black;
        private int brushSize = 4;

        private ComboBox cmbTool;
        private ComboBox cmbStyle;
        private NumericUpDown numSize;
        private Button btnColor;
        private Button btnUndo;
        private Button btnClear;
        private Button btnSave;
        private Label lblStatus;

        public Form1()
        {
            InitializeComponent();
            KeyPreview = true;
            BuildPaintUI();
            InitCanvas(1000, 600);
        }

        private void BuildPaintUI()
        {
            Text = "Paint - Mouse Event (Зурах програм)";
            Size = new Size(1020, 660);
            StartPosition = FormStartPosition.CenterScreen;
            Font = new Font("Segoe UI", 9.5f);

            var topPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 52,
                BackColor = Color.FromArgb(245, 247, 250)
            };

            var lblTool = new Label { Text = "Хэрэгсэл:", Location = new Point(12, 16), AutoSize = true };
            cmbTool = new ComboBox
            {
                Location = new Point(78, 13),
                Width = 110,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbTool.Items.AddRange(new object[] { "Pen", "Eraser", "Line", "Rectangle", "Circle", "Triangle" });
            cmbTool.SelectedIndex = 0;
            cmbTool.SelectedIndexChanged += (s, e) =>
            {
                switch (cmbTool.SelectedItem?.ToString())
                {
                    case "Eraser": currentTool = ToolMode.Eraser; break;
                    case "Line": currentTool = ToolMode.Line; break;
                    case "Rectangle": currentTool = ToolMode.Rectangle; break;
                    case "Circle": currentTool = ToolMode.Circle; break;
                    case "Triangle": currentTool = ToolMode.Triangle; break;
                    default: currentTool = ToolMode.Pen; break;
                }
            };

            var lblStyle = new Label { Text = "Горим:", Location = new Point(198, 16), AutoSize = true };
            cmbStyle = new ComboBox
            {
                Location = new Point(248, 13),
                Width = 95,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbStyle.Items.AddRange(new object[] { "Outline", "Fill" });
            cmbStyle.SelectedIndex = 0;
            cmbStyle.SelectedIndexChanged += (s, e) =>
            {
                currentStyle = (cmbStyle.SelectedItem?.ToString() == "Fill")
                    ? DrawStyleMode.Fill
                    : DrawStyleMode.Outline;
            };

            var lblSize = new Label { Text = "Зузаан:", Location = new Point(353, 16), AutoSize = true };
            numSize = new NumericUpDown
            {
                Location = new Point(406, 13),
                Width = 55,
                Minimum = 1,
                Maximum = 50,
                Value = 4
            };
            numSize.ValueChanged += (s, e) => brushSize = (int)numSize.Value;

            btnColor = new Button
            {
                Text = "Өнгө сонгох",
                Location = new Point(472, 11),
                Size = new Size(105, 29),
                BackColor = currentColor,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnColor.Click += BtnColor_Click;

            btnUndo = new Button
            {
                Text = "Undo",
                Location = new Point(586, 11),
                Size = new Size(72, 29),
                Enabled = false
            };
            btnUndo.Click += (s, e) => UndoLastAction();

            btnClear = new Button
            {
                Text = "Цэвэрлэх",
                Location = new Point(666, 11),
                Size = new Size(92, 29)
            };
            btnClear.Click += (s, e) => ClearCanvas();

            btnSave = new Button
            {
                Text = "PNG Хадгалах",
                Location = new Point(766, 11),
                Size = new Size(115, 29),
                BackColor = Color.FromArgb(220, 242, 224),
                FlatStyle = FlatStyle.Flat
            };
            btnSave.Click += BtnSave_Click;

            topPanel.Controls.AddRange(new Control[]
            {
                lblTool, cmbTool, lblStyle, cmbStyle, lblSize, numSize,
                btnColor, btnUndo, btnClear, btnSave
            });

            var bottomPanel = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 32,
                BackColor = Color.FromArgb(240, 240, 240)
            };

            lblStatus = new Label
            {
                Text = "Бэлэн. Shift дарж зурвал тэгш хэмтэй (дугуй/квадрат) болно. Ctrl+Z = Undo.",
                Location = new Point(12, 7),
                AutoSize = true
            };
            bottomPanel.Controls.Add(lblStatus);

            picCanvas = new PictureBox
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Cursor = Cursors.Cross
            };
            typeof(PictureBox).InvokeMember(
                "DoubleBuffered",
                System.Reflection.BindingFlags.SetProperty | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic,
                null,
                picCanvas,
                new object[] { true });

            picCanvas.MouseDown += PicCanvas_MouseDown;
            picCanvas.MouseMove += PicCanvas_MouseMove;
            picCanvas.MouseUp += PicCanvas_MouseUp;
            picCanvas.Paint += PicCanvas_Paint;
            picCanvas.Resize += PicCanvas_Resize;

            Controls.Add(picCanvas);
            Controls.Add(topPanel);
            Controls.Add(bottomPanel);
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == (Keys.Control | Keys.Z))
            {
                UndoLastAction();
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void InitCanvas(int width, int height)
        {
            int w = Math.Max(1, width);
            int h = Math.Max(1, height);

            canvasGraphics?.Dispose();
            canvasBitmap?.Dispose();

            canvasBitmap = new Bitmap(w, h);
            canvasGraphics = Graphics.FromImage(canvasBitmap);
            canvasGraphics.SmoothingMode = SmoothingMode.AntiAlias;
            canvasGraphics.Clear(Color.White);
            picCanvas.Image = canvasBitmap;
        }

        private void PicCanvas_Resize(object sender, EventArgs e)
        {
            if (picCanvas.Width <= 0 || picCanvas.Height <= 0) return;

            if (canvasBitmap == null)
            {
                InitCanvas(picCanvas.Width, picCanvas.Height);
                return;
            }

            if (picCanvas.Width <= canvasBitmap.Width && picCanvas.Height <= canvasBitmap.Height)
            {
                return;
            }

            int newWidth = Math.Max(canvasBitmap.Width, picCanvas.Width);
            int newHeight = Math.Max(canvasBitmap.Height, picCanvas.Height);

            Bitmap nextBitmap = new Bitmap(newWidth, newHeight);
            using (Graphics g = Graphics.FromImage(nextBitmap))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.White);
                g.DrawImage(canvasBitmap, 0, 0);
            }

            canvasGraphics?.Dispose();
            canvasBitmap?.Dispose();

            canvasBitmap = nextBitmap;
            canvasGraphics = Graphics.FromImage(canvasBitmap);
            canvasGraphics.SmoothingMode = SmoothingMode.AntiAlias;
            picCanvas.Image = canvasBitmap;
            picCanvas.Invalidate();
        }

        private void PushUndoSnapshot()
        {
            if (canvasBitmap == null) return;

            undoStack.Push((Bitmap)canvasBitmap.Clone());
            while (undoStack.Count > MaxUndoSteps)
            {
                var oldestList = new List<Bitmap>(undoStack);
                oldestList.RemoveAt(oldestList.Count - 1);
                undoStack.Clear();
                for (int i = oldestList.Count - 1; i >= 0; i--)
                {
                    undoStack.Push(oldestList[i]);
                }
            }
            btnUndo.Enabled = undoStack.Count > 0;
        }

        private void UndoLastAction()
        {
            if (undoStack.Count == 0) return;

            Bitmap previous = undoStack.Pop();
            canvasGraphics?.Dispose();
            canvasBitmap?.Dispose();

            canvasBitmap = previous;
            canvasGraphics = Graphics.FromImage(canvasBitmap);
            canvasGraphics.SmoothingMode = SmoothingMode.AntiAlias;
            picCanvas.Image = canvasBitmap;
            picCanvas.Invalidate();

            btnUndo.Enabled = undoStack.Count > 0;
            lblStatus.Text = "Сүүлийн үйлдэл буцаагдлаа (Undo).";
        }

        private void ClearCanvas()
        {
            PushUndoSnapshot();
            canvasGraphics.Clear(Color.White);
            picCanvas.Invalidate();
            lblStatus.Text = "Самбар цэвэрлэгдлээ.";
        }

        private void BtnColor_Click(object sender, EventArgs e)
        {
            using (var cd = new ColorDialog { Color = currentColor })
            {
                if (cd.ShowDialog() == DialogResult.OK)
                {
                    currentColor = cd.Color;
                    btnColor.BackColor = currentColor;
                    btnColor.ForeColor = (currentColor.GetBrightness() > 0.6f) ? Color.Black : Color.White;
                }
            }
        }

        private Point GetAdjustedEndPoint(Point start, Point rawEnd, bool keepProportion)
        {
            if (!keepProportion) return rawEnd;

            int dx = rawEnd.X - start.X;
            int dy = rawEnd.Y - start.Y;
            int side = Math.Max(Math.Abs(dx), Math.Abs(dy));

            int signX = dx >= 0 ? 1 : -1;
            int signY = dy >= 0 ? 1 : -1;

            return new Point(start.X + signX * side, start.Y + signY * side);
        }

        private void DrawFreehandSegment(Point p1, Point p2)
        {
            Color drawColor = (currentTool == ToolMode.Eraser) ? Color.White : currentColor;
            using (var pen = new Pen(drawColor, brushSize))
            {
                pen.StartCap = LineCap.Round;
                pen.EndCap = LineCap.Round;
                pen.LineJoin = LineJoin.Round;
                canvasGraphics.DrawLine(pen, p1, p2);
            }
        }

        private void PicCanvas_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left) return;

            isDrawing = true;
            hasStrokeStarted = false;
            startPoint = e.Location;
            lastPoint = e.Location;
            currentPoint = e.Location;

            if (currentTool == ToolMode.Pen || currentTool == ToolMode.Eraser)
            {
                PushUndoSnapshot();
                hasStrokeStarted = true;
                DrawFreehandSegment(e.Location, e.Location);
                picCanvas.Invalidate();
            }

            lblStatus.Text = $"Зурж байна... X: {e.X}, Y: {e.Y}";
        }

        private void PicCanvas_MouseMove(object sender, MouseEventArgs e)
        {
            bool shiftPressed = (ModifierKeys & Keys.Shift) == Keys.Shift;
            Point targetPoint = GetAdjustedEndPoint(startPoint, e.Location, shiftPressed);

            lblStatus.Text = $"X: {targetPoint.X}, Y: {targetPoint.Y} | {currentTool} ({currentStyle})" +
                             (shiftPressed ? " [Shift: Тэгш хэм]" : "");

            if (!isDrawing) return;

            currentPoint = targetPoint;

            if (currentTool == ToolMode.Pen || currentTool == ToolMode.Eraser)
            {
                if (!hasStrokeStarted)
                {
                    PushUndoSnapshot();
                    hasStrokeStarted = true;
                }

                DrawFreehandSegment(lastPoint, e.Location);
                lastPoint = e.Location;
                picCanvas.Invalidate();
            }
            else
            {
                picCanvas.Invalidate();
            }
        }

        private void PicCanvas_MouseUp(object sender, MouseEventArgs e)
        {
            if (!isDrawing) return;
            isDrawing = false;

            bool shiftPressed = (ModifierKeys & Keys.Shift) == Keys.Shift;
            Point endPt = GetAdjustedEndPoint(startPoint, e.Location, shiftPressed);

            if (currentTool == ToolMode.Line || currentTool == ToolMode.Rectangle ||
                currentTool == ToolMode.Circle || currentTool == ToolMode.Triangle)
            {
                PushUndoSnapshot();
                DrawShapeOnGraphics(canvasGraphics, startPoint, endPt);
                picCanvas.Invalidate();
            }

            hasStrokeStarted = false;
            lblStatus.Text = $"Зураг дууслаа. X: {endPt.X}, Y: {endPt.Y}";
        }

        private void PicCanvas_Paint(object sender, PaintEventArgs e)
        {
            if (!isDrawing) return;

            if (currentTool == ToolMode.Line || currentTool == ToolMode.Rectangle ||
                currentTool == ToolMode.Circle || currentTool == ToolMode.Triangle)
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                DrawShapeOnGraphics(e.Graphics, startPoint, currentPoint);
            }
        }

        private void DrawShapeOnGraphics(Graphics g, Point p1, Point p2)
        {
            using (var pen = new Pen(currentColor, brushSize))
            using (var brush = new SolidBrush(currentColor))
            {
                pen.StartCap = LineCap.Round;
                pen.EndCap = LineCap.Round;
                pen.LineJoin = LineJoin.Round;

                var rect = new Rectangle(
                    Math.Min(p1.X, p2.X),
                    Math.Min(p1.Y, p2.Y),
                    Math.Abs(p2.X - p1.X),
                    Math.Abs(p2.Y - p1.Y));

                switch (currentTool)
                {
                    case ToolMode.Line:
                        g.DrawLine(pen, p1, p2);
                        break;

                    case ToolMode.Rectangle:
                        if (rect.Width > 0 && rect.Height > 0)
                        {
                            if (currentStyle == DrawStyleMode.Fill)
                                g.FillRectangle(brush, rect);
                            g.DrawRectangle(pen, rect);
                        }
                        break;

                    case ToolMode.Circle:
                        if (rect.Width > 0 && rect.Height > 0)
                        {
                            if (currentStyle == DrawStyleMode.Fill)
                                g.FillEllipse(brush, rect);
                            g.DrawEllipse(pen, rect);
                        }
                        break;

                    case ToolMode.Triangle:
                        if (rect.Width > 0 && rect.Height > 0)
                        {
                            Point[] pts =
                            {
                                new Point(rect.Left + rect.Width / 2, rect.Top),
                                new Point(rect.Left, rect.Bottom),
                                new Point(rect.Right, rect.Bottom)
                            };
                            if (currentStyle == DrawStyleMode.Fill)
                                g.FillPolygon(brush, pts);
                            g.DrawPolygon(pen, pts);
                        }
                        break;
                }
            }
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            using (var sfd = new SaveFileDialog { Filter = "PNG Image|*.png", FileName = "drawing.png" })
            {
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    canvasBitmap.Save(sfd.FileName, ImageFormat.Png);
                    MessageBox.Show("Зураг амжилттай хадгалагдлаа.", "Paint", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }
    }
}