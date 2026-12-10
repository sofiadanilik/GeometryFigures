
using System.Windows.Forms;
using GeometryFigures.Drawing;
using GeometryFigures.Figures;

namespace GeometryFigures.Controls
{
    public class SquareSettingsControl
        : FigureSettingsControl
    {
        private readonly NumericUpDown sideInput;

        public SquareSettingsControl() : base(65)
        {
            sideInput = AddNumberField(
                "Довжина сторони",
                220, 155, 20, 90, 80);
        }

        public override Figure CreateFigure(
            DrawingCanvas canvas)
        {
            return new Square(
                CenterX,
                CenterY,
                (int)sideInput.Value,
                canvas);
        }
    }
}
