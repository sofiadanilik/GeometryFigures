
using System;
using System.Windows.Forms;

namespace GeometryFigures.Figures
{
    public abstract class Figure
    {
        protected int centerX;
        protected int centerY;

        private readonly Control movementSurface;

        protected Figure(int centerX, int centerY,
            Control drawingSurface)
        {
            this.centerX = centerX;
            this.centerY = centerY;
            movementSurface = drawingSurface;
        }

        public abstract void DrawBlack();

        public abstract void HideDrawingBackGround();

        private void RunOnUiThread(Action action)
        {
            if (movementSurface.InvokeRequired)
            {
                movementSurface.Invoke(action);
            }
            else
            {
                action();
            }
        }

        public void MoveRight()
        {
            for (int i = 0; i < 50; i++)
            {
                RunOnUiThread(DrawBlack);

                System.Threading.Thread.Sleep(100);

                RunOnUiThread(() =>
                {
                    HideDrawingBackGround();
                    centerX += 5;
                });
            }

            RunOnUiThread(DrawBlack);
        }
    }
}
