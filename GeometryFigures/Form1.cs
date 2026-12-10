
using System;
using System.Drawing;
using System.Windows.Forms;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using GeometryFigures.Figures;
using GeometryFigures.Drawing;

namespace GeometryFigures
{
    public partial class Form1 : Form
    {
        private readonly HashSet<Figure> movingFigures =
            new HashSet<Figure>();

        public Form1()
        {
            InitializeComponent();

            Text = "Geometry Figures";
            ClientSize = new Size(800, 490);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;

            DrawingCanvas canvas = new DrawingCanvas();
            canvas.Location = new Point(15, 105);
            canvas.Size = new Size(770, 370);
            canvas.BorderStyle = BorderStyle.FixedSingle;

            Controls.Add(canvas);

            Figure[] figures = new Figure[]
            {
                new Square(120, 65, 80, canvas),
                new Circle(120, 180, 40, canvas),
                new Rhomb(120, 295, 100, 80, canvas)
            };

            ComboBox figureBox = new ComboBox();
            figureBox.Location = new Point(15, 20);
            figureBox.Size = new Size(140, 30);
            figureBox.DropDownStyle = ComboBoxStyle.DropDownList;

            figureBox.Items.Add("Квадрат");
            figureBox.Items.Add("Коло");
            figureBox.Items.Add("Ромб");

            figureBox.SelectedIndex = 0;

            Controls.Add(figureBox);

            Button drawButton = new Button();
            drawButton.Text = "Намалювати";
            drawButton.Location = new Point(165, 15);
            drawButton.Size = new Size(125, 35);

            Controls.Add(drawButton);

            Button hideButton = new Button();
            hideButton.Text = "Стерти";
            hideButton.Location = new Point(300, 15);
            hideButton.Size = new Size(100, 35);

            Controls.Add(hideButton);

            Button moveButton = new Button();
            moveButton.Text = "Рух праворуч";
            moveButton.Location = new Point(410, 15);
            moveButton.Size = new Size(150, 35);

            Controls.Add(moveButton);

            Button moveAllButton = new Button();
            moveAllButton.Text = "Рух усіх фігур";
            moveAllButton.Location = new Point(570, 15);
            moveAllButton.Size = new Size(215, 35);

            Controls.Add(moveAllButton);

            Button resetButton = new Button();
            resetButton.Text = "Повернути на початок";
            resetButton.Location = new Point(15, 60);
            resetButton.Size = new Size(200, 35);

            Controls.Add(resetButton);

            Figure SelectedFigure()
            {
                return figures[figureBox.SelectedIndex];
            }

            void UpdateButtons()
            {
                bool isMoving =
                    movingFigures.Contains(SelectedFigure());

                drawButton.Enabled = !isMoving;
                hideButton.Enabled = !isMoving;
                moveButton.Enabled = !isMoving;

                moveAllButton.Enabled =
                    movingFigures.Count == 0;

                resetButton.Enabled =
                    movingFigures.Count == 0;

                Text = movingFigures.Count == 0
                    ? "Geometry Figures"
                    : $"Geometry Figures — рухається: {movingFigures.Count}";
            }

            async Task MoveFigureAsync(Figure figure)
            {
                if (!movingFigures.Add(figure))
                {
                    return;
                }

                UpdateButtons();

                try
                {
                    await Task.Run(() => figure.MoveRight());
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
                finally
                {
                    movingFigures.Remove(figure);
                    UpdateButtons();
                }
            }

            figureBox.SelectedIndexChanged += (sender, e) =>
            {
                UpdateButtons();
            };

            drawButton.Click += (sender, e) =>
            {
                SelectedFigure().DrawBlack();
            };

            hideButton.Click += (sender, e) =>
            {
                SelectedFigure().HideDrawingBackGround();
            };

            moveButton.Click += async (sender, e) =>
            {
                await MoveFigureAsync(SelectedFigure());
            };

            moveAllButton.Click += async (sender, e) =>
            {
                await Task.WhenAll(
                    figures.Select(MoveFigureAsync));
            };

            resetButton.Click += (sender, e) =>
            {
                foreach (Figure figure in figures)
                {
                    figure.ResetPosition();
                }
            };

            FormClosing += (sender, e) =>
            {
                if (movingFigures.Count > 0)
                {
                    e.Cancel = true;

                    MessageBox.Show(
                        "Дочекайтеся завершення руху фігур.");
                }
            };

            UpdateButtons();
        }
    }
}
