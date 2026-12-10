
namespace GeometryFigures.Figures
{
    public abstract class Figure
    {
        protected int centerX;
        protected int centerY;

        protected Figure(int centerX, int centerY)
        {
            this.centerX = centerX;
            this.centerY = centerY;
        }

        public abstract void DrawBlack();

        public abstract void HideDrawingBackGround();
    }
}
