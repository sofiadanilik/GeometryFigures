
using System.Windows.Forms;
using GeometryFigures.Drawing;
using GeometryFigures.Figures;

namespace GeometryFigures.Controls
{
    public class CircleSettingsControl
        : FigureSettingsControl
    {
        private readonly NumericUpDown radiusInput;

        public CircleSettingsControl() : base(180)
        {
            radiusInput = AddNumberField(
                "Радіус",
                220, 155, 10, 45, 40);
        }

        public override Figure CreateFigure(
            DrawingCanvas canvas)
        {
            return new Circle(
                CenterX,
                CenterY,
                (int)radiusInput.Value,
                canvas);
        }
    }
}
