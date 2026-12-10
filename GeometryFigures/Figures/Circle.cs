
using System.Drawing;
using System.Windows.Forms;

namespace GeometryFigures.Figures
{
    public class Circle : Figure
    {
        private int radius;
        private readonly Control drawingSurface;

        public Circle(int centerX, int centerY,
            int radius, Control drawingSurface)
            : base(centerX, centerY, drawingSurface)
        {
            this.radius = radius;
            this.drawingSurface = drawingSurface;
        }

        private void Draw(Color color)
        {
            using Graphics graphics = drawingSurface.CreateGraphics();
            using Pen pen = new Pen(color, 2);

            graphics.DrawEllipse(
                pen,
                centerX - radius,
                centerY - radius,
                radius * 2,
                radius * 2);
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
