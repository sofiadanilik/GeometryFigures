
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

        public void MoveRight()
        {
            for (int i = 0; i < 50; i++)
            {
                DrawBlack();

                System.Threading.Thread.Sleep(100);

                HideDrawingBackGround();

                centerX += 5;
            }

            DrawBlack();
        }
    }
}
