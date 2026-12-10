
using System.Drawing;
using System.Windows.Forms;

namespace GeometryFigures.Figures
{
    public class Rhomb : Figure
    {
        private int horDiagLen;
        private int vertDiagLen;
        private readonly Control drawingSurface;

        public Rhomb(int centerX, int centerY,
            int horDiagLen, int vertDiagLen,
            Control drawingSurface)
           : base(centerX, centerY, drawingSurface)
        {
            this.horDiagLen = horDiagLen;
            this.vertDiagLen = vertDiagLen;
            this.drawingSurface = drawingSurface;
        }

        private void Draw(Color color)
        {
            using Graphics graphics = drawingSurface.CreateGraphics();
            using Pen pen = new Pen(color, 2);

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
