
using System.Drawing;
using System.Windows.Forms;
using GeometryFigures.Figures;

namespace GeometryFigures
{
    public partial class Form1 : Form
    {
        private readonly Square square;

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

            square = new Square(120, 120, 80, canvas);

            Button drawButton = new Button();
            drawButton.Text = "Намалювати";
            drawButton.Location = new Point(15, 15);
            drawButton.Size = new Size(150, 35);

            drawButton.Click += (sender, e) =>
            {
                square.DrawBlack();
            };

            Controls.Add(drawButton);

            Button hideButton = new Button();
            hideButton.Text = "Стерти";
            hideButton.Location = new Point(175, 15);
            hideButton.Size = new Size(150, 35);

            hideButton.Click += (sender, e) =>
            {
                square.HideDrawingBackGround();
            };

            Controls.Add(hideButton);

            Button moveButton = new Button();
            moveButton.Text = "Рух праворуч";
            moveButton.Location = new Point(335, 15);
            moveButton.Size = new Size(150, 35);

            moveButton.Click += (sender, e) =>
            {
                square.MoveRight();
            };

            Controls.Add(moveButton);
        }
    }
}
