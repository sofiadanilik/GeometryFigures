
using System.Windows.Forms;
using GeometryFigures.Drawing;
using GeometryFigures.Figures;

namespace GeometryFigures.Controls
{
    public class RhombSettingsControl
        : FigureSettingsControl
    {
        private readonly NumericUpDown horDiagInput;
        private readonly NumericUpDown vertDiagInput;

        public RhombSettingsControl() : base(295)
        {
            horDiagInput = AddNumberField(
                "Гор. діагональ",
                220, 155, 20, 160, 100);

            vertDiagInput = AddNumberField(
                "Верт. діагональ",
                385, 155, 20, 90, 80);
        }

        public override Figure CreateFigure(
            DrawingCanvas canvas)
        {
            return new Rhomb(
                CenterX,
                CenterY,
                (int)horDiagInput.Value,
                (int)vertDiagInput.Value,
                canvas);
        }
    }
}
