
using System;
using System.Drawing;
using System.Windows.Forms;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using GeometryFigures.Figures;
using GeometryFigures.Drawing;
using GeometryFigures.Controls;

namespace GeometryFigures
{
    public partial class Form1 : Form
    {
        private readonly HashSet<Figure> movingFigures =
            new HashSet<Figure>();

        public Form1()
        {
            InitializeComponent();

            Color backgroundColor =
                Color.FromArgb(241, 245, 249);

            Color primaryColor =
                Color.FromArgb(40, 92, 186);

            Color textColor =
                Color.FromArgb(30, 41, 59);

            Color borderColor =
                Color.FromArgb(203, 213, 225);

            Text = "Geometry Figures — Лабораторна робота";
            ClientSize = new Size(800, 550);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            BackColor = backgroundColor;

            Label titleLabel = new Label();
            titleLabel.Text = "Геометричні фігури";
            titleLabel.Font = new Font(
                "Segoe UI", 13, FontStyle.Bold);
            titleLabel.ForeColor = textColor;
            titleLabel.Location = new Point(15, 7);
            titleLabel.Size = new Size(350, 27);

            Controls.Add(titleLabel);

            Label subtitleLabel = new Label();
            subtitleLabel.Text =
                "GUI • Наслідування • Поліморфізм";
            subtitleLabel.ForeColor = Color.SlateGray;
            subtitleLabel.Location = new Point(390, 10);
            subtitleLabel.Size = new Size(395, 24);
            subtitleLabel.TextAlign =
                ContentAlignment.MiddleRight;

            Controls.Add(subtitleLabel);

            DrawingCanvas canvas = new DrawingCanvas();
            canvas.Location = new Point(15, 147);
            canvas.Size = new Size(770, 370);
            canvas.BorderStyle = BorderStyle.FixedSingle;

            Controls.Add(canvas);

            FigureSettingsControl[] settingsControls =
                new FigureSettingsControl[]
                {
                    new SquareSettingsControl(),
                    new CircleSettingsControl(),
                    new RhombSettingsControl()
                };

            Figure[] figures = settingsControls
                .Select(settings => settings.CreateFigure(canvas))
                .ToArray();

            ComboBox figureBox = new ComboBox();
            figureBox.Location = new Point(15, 43);
            figureBox.Size = new Size(140, 30);
            figureBox.DropDownStyle =
                ComboBoxStyle.DropDownList;

            figureBox.Items.Add("Квадрат");
            figureBox.Items.Add("Коло");
            figureBox.Items.Add("Ромб");

            figureBox.SelectedIndex = 0;

            Controls.Add(figureBox);

            Panel settingsHost = new Panel();
            settingsHost.Location = new Point(15, 78);
            settingsHost.Size = new Size(560, 65);
            settingsHost.BackColor = backgroundColor;

            Controls.Add(settingsHost);

            foreach (FigureSettingsControl settings
                in settingsControls)
            {
                settings.Dock = DockStyle.Fill;
                settings.BackColor = backgroundColor;
                settings.ForeColor = textColor;

                settingsHost.Controls.Add(settings);
                settings.Visible = false;
            }

            Button CreateButton(
                string text,
                int x,
                int y,
                int width,
                int height,
                bool primary = false)
            {
                Button button = new Button();

                button.Text = text;
                button.Location = new Point(x, y);
                button.Size = new Size(width, height);

                button.FlatStyle = FlatStyle.Flat;
                button.UseVisualStyleBackColor = false;

                button.FlatAppearance.BorderColor =
                    primary ? primaryColor : borderColor;

                button.BackColor =
                    primary ? primaryColor : Color.White;

                button.ForeColor =
                    primary ? Color.White : textColor;

                button.FlatAppearance.MouseOverBackColor =
                    primary
                    ? Color.FromArgb(32, 78, 160)
                    : Color.FromArgb(226, 232, 240);

                button.Cursor = Cursors.Hand;

                Controls.Add(button);

                return button;
            }

            Button drawButton = CreateButton(
                "Намалювати", 165, 37, 125, 35);

            Button hideButton = CreateButton(
                "Стерти", 300, 37, 100, 35);

            Button moveButton = CreateButton(
                "Рух праворуч", 410, 37, 150, 35);

            Button moveAllButton = CreateButton(
                "Рух усіх фігур", 570, 37, 215, 35, true);

            Button applyButton = CreateButton(
                "Застосувати налаштування",
                585, 78, 200, 30, true);

            Button resetButton = CreateButton(
                "Повернути на початок",
                585, 111, 200, 30);

            Label statusLabel = new Label();
            statusLabel.Location = new Point(15, 525);
            statusLabel.Size = new Size(550, 22);
            statusLabel.ForeColor = textColor;

            Controls.Add(statusLabel);

            Label countLabel = new Label();
            countLabel.Text = "Кількість фігур: 3";
            countLabel.Location = new Point(585, 525);
            countLabel.Size = new Size(200, 22);
            countLabel.ForeColor = Color.SlateGray;
            countLabel.TextAlign =
                ContentAlignment.MiddleRight;

            Controls.Add(countLabel);

            Figure SelectedFigure()
            {
                return figures[figureBox.SelectedIndex];
            }

            void ShowSettings()
            {
                for (int i = 0;
                    i < settingsControls.Length; i++)
                {
                    settingsControls[i].Visible =
                        i == figureBox.SelectedIndex;
                }

                settingsControls[
                    figureBox.SelectedIndex].BringToFront();
            }

            void UpdateButtons()
            {
                bool isMoving =
                    movingFigures.Contains(SelectedFigure());

                drawButton.Enabled = !isMoving;
                hideButton.Enabled = !isMoving;
                moveButton.Enabled = !isMoving;

                bool allStopped =
                    movingFigures.Count == 0;

                moveAllButton.Enabled = allStopped;
                resetButton.Enabled = allStopped;
                applyButton.Enabled = allStopped;
                settingsHost.Enabled = allStopped;

                statusLabel.Text = allStopped
                    ? "● Готово до роботи"
                    : $"● Рухаються фігури: {movingFigures.Count} із 3";

                statusLabel.ForeColor = allStopped
                    ? Color.SeaGreen
                    : primaryColor;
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
                    MessageBox.Show(
                        ex.Message,
                        "Помилка",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
                finally
                {
                    movingFigures.Remove(figure);
                    UpdateButtons();
                }
            }

            figureBox.SelectedIndexChanged += (sender, e) =>
            {
                ShowSettings();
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

            applyButton.Click += (sender, e) =>
            {
                int index = figureBox.SelectedIndex;

                Figure newFigure =
                    settingsControls[index].CreateFigure(canvas);

                figures[index].HideDrawingBackGround();

                figures[index] = newFigure;

                figures[index].DrawBlack();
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
                        "Дочекайтеся завершення руху фігур.",
                        "Геометричні фігури",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
            };

            ShowSettings();
            UpdateButtons();
        }
    }
}
