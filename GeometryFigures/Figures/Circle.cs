
using System.Drawing;
using GeometryFigures.Drawing;

namespace GeometryFigures.Figures
{
    public class Circle : Figure
    {
        private readonly int radius;

        protected override float HalfWidth => radius;

        public Circle(int centerX, int centerY,
            int radius, DrawingCanvas drawingSurface)
            : base(centerX, centerY, drawingSurface)
        {
            this.radius = radius;
        }

        private void Draw(Color color)
        {
            drawingSurface.DrawOnCanvas(graphics =>
            {
                using Pen pen = new Pen(color, 2);

                graphics.DrawEllipse(
                    pen,
                    centerX - radius,
                    centerY - radius,
                    radius * 2,
                    radius * 2);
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
