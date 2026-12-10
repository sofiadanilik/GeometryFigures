
using System.Drawing;
using GeometryFigures.Drawing;

namespace GeometryFigures.Figures
{
    public class Square : Figure
    {
        private readonly int sideLength;

        protected override float HalfWidth => sideLength / 2f;

        public Square(int centerX, int centerY,
            int sideLength, DrawingCanvas drawingSurface)
            : base(centerX, centerY, drawingSurface)
        {
            this.sideLength = sideLength;
        }

        private void Draw(Color color)
        {
            drawingSurface.DrawOnCanvas(graphics =>
            {
                using Pen pen = new Pen(color, 2);

                graphics.DrawRectangle(
                    pen,
                    centerX - sideLength / 2f,
                    centerY - sideLength / 2f,
                    sideLength,
                    sideLength);
            });
        }

        public override void DrawBlack()
        {
            Draw(Color.Black);
        }

        public override void HideDrawingBackGround()
        {
            Draw(drawingSurface.BackColor);
        }
    }
}
