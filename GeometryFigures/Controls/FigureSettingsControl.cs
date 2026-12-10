
using System.Drawing;
using System.Windows.Forms;
using GeometryFigures.Drawing;
using GeometryFigures.Figures;

namespace GeometryFigures.Controls
{
    public abstract class FigureSettingsControl : UserControl
    {
        private readonly NumericUpDown centerXInput;
        private readonly NumericUpDown centerYInput;

        protected int CenterX => (int)centerXInput.Value;
        protected int CenterY => (int)centerYInput.Value;

        protected FigureSettingsControl(int initialY)
        {
            Size = new Size(560, 65);

            centerXInput = AddNumberField(
                "Центр X", 0, 100, 90, 680, 120);

            centerYInput = AddNumberField(
                "Центр Y", 110, 100,
                initialY - 10, initialY + 10, initialY);
        }

        protected NumericUpDown AddNumberField(
            string caption, int x, int width,
            int minimum, int maximum, int value)
        {
            Label label = new Label();
            label.Text = caption;
            label.Location = new Point(x, 0);
            label.Size = new Size(width, 22);

            Controls.Add(label);

            NumericUpDown input = new NumericUpDown();
            input.Location = new Point(x, 25);
            input.Size = new Size(width, 30);
            input.Maximum = maximum;
            input.Minimum = minimum;
            input.Value = value;

            Controls.Add(input);

            return input;
        }

        public abstract Figure CreateFigure(
            DrawingCanvas canvas);
    }
}
