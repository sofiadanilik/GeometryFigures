
using System.Drawing;
using GeometryFigures.Drawing;

namespace GeometryFigures.Figures
{
    public class Rhomb : Figure
    {
        private readonly int horDiagLen;
        private readonly int vertDiagLen;

        protected override float HalfWidth => horDiagLen / 2f;

        public Rhomb(int centerX, int centerY,
            int horDiagLen, int vertDiagLen,
            DrawingCanvas drawingSurface)
            : base(centerX, centerY, drawingSurface)
        {
            this.horDiagLen = horDiagLen;
            this.vertDiagLen = vertDiagLen;
        }

        private void Draw(Color color)
        {
            drawingSurface.DrawOnCanvas(graphics =>
            {
                using Pen pen = new Pen(color, 2);
                pen.LineJoin = System.Drawing.Drawing2D.LineJoin.Round;

                PointF[] points = new PointF[]
                {
                    new PointF(centerX,
                        centerY - vertDiagLen / 2f),

                    new PointF(centerX + horDiagLen / 2f,
                        centerY),

                    new PointF(centerX,
                        centerY + vertDiagLen / 2f),

                    new PointF(centerX - horDiagLen / 2f,
                        centerY)
                };

                graphics.DrawPolygon(pen, points);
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
