
using System.Drawing;
using System.Windows.Forms;

namespace GeometryFigures.Figures
{
    public class Square : Figure
    {
        private int sideLength;
        private readonly Control drawingSurface;

        public Square(int centerX, int centerY,
            int sideLength, Control drawingSurface)
            : base(centerX, centerY, drawingSurface)
        {
            this.sideLength = sideLength;
            this.drawingSurface = drawingSurface;
        }

        private void Draw(Color color)
        {
            using Graphics graphics = drawingSurface.CreateGraphics();
            using Pen pen = new Pen(color, 2);

            graphics.DrawRectangle(
                pen,
                centerX - sideLength / 2f,
                centerY - sideLength / 2f,
                sideLength,
                sideLength);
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
