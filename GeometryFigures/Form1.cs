
using System.Drawing;
using System.Windows.Forms;
using GeometryFigures.Figures;

namespace GeometryFigures
{
    public partial class Form1 : Form
    {
        private readonly Square square;
        private readonly Circle circle;
        private readonly Rhomb rhomb;

        private Figure selectedFigure;

        public Form1()
        {
            InitializeComponent();

            Text = "Geometry Figures";
            ClientSize = new Size(800, 450);

            Panel canvas = new Panel();
            canvas.Location = new Point(15, 65);
            canvas.Size = new Size(770, 370);
            canvas.BackColor = Color.White;
            canvas.BorderStyle = BorderStyle.FixedSingle;

            Controls.Add(canvas);

            square = new Square(120, 65, 80, canvas);
            circle = new Circle(120, 180, 40, canvas);
            rhomb = new Rhomb(120, 295, 100, 80, canvas);

            selectedFigure = square;

            ComboBox figureBox = new ComboBox();
            figureBox.Location = new Point(15, 20);
            figureBox.Size = new Size(140, 30);
            figureBox.DropDownStyle = ComboBoxStyle.DropDownList;

            figureBox.Items.Add("Квадрат");
            figureBox.Items.Add("Коло");
            figureBox.Items.Add("Ромб");

            figureBox.SelectedIndex = 0;

            figureBox.SelectedIndexChanged += (sender, e) =>
            {
                switch (figureBox.SelectedIndex)
                {
                    case 0:
                        selectedFigure = square;
                        break;

                    case 1:
                        selectedFigure = circle;
                        break;

                    case 2:
                        selectedFigure = rhomb;
                        break;
                }
            };

            Controls.Add(figureBox);

            Button drawButton = new Button();
            drawButton.Text = "Намалювати";
            drawButton.Location = new Point(165, 15);
            drawButton.Size = new Size(150, 35);

            drawButton.Click += (sender, e) =>
            {
                selectedFigure.DrawBlack();
            };

            Controls.Add(drawButton);

            Button hideButton = new Button();
            hideButton.Text = "Стерти";
            hideButton.Location = new Point(325, 15);
            hideButton.Size = new Size(150, 35);

            hideButton.Click += (sender, e) =>
            {
                selectedFigure.HideDrawingBackGround();
            };

            Controls.Add(hideButton);

            Button moveButton = new Button();
            moveButton.Text = "Рух праворуч";
            moveButton.Location = new Point(485, 15);
            moveButton.Size = new Size(150, 35);

            moveButton.Click += (sender, e) =>
            {
                selectedFigure.MoveRight();
            };

            Controls.Add(moveButton);
        }
    }
}
