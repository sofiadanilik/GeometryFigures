
using System;
using GeometryFigures.Drawing;

namespace GeometryFigures.Figures
{
    public abstract class Figure
    {
        protected int centerX;
        protected int centerY;

        private readonly int initialX;
        private readonly int initialY;

        protected readonly DrawingCanvas drawingSurface;

        protected abstract float HalfWidth { get; }

        protected Figure(int centerX, int centerY,
            DrawingCanvas drawingSurface)
        {
            this.centerX = centerX;
            this.centerY = centerY;

            initialX = centerX;
            initialY = centerY;

            this.drawingSurface = drawingSurface;
        }

        public abstract void DrawBlack();

        public abstract void HideDrawingBackGround();

        private void RunOnUiThread(Action action)
        {
            if (drawingSurface.InvokeRequired)
            {
                drawingSurface.Invoke(action);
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
                bool canMove = false;

                RunOnUiThread(() =>
                {
                    if (centerX + 5 + HalfWidth + 2
                        <= drawingSurface.ClientSize.Width - 1)
                    {
                        DrawBlack();
                        canMove = true;
                    }
                });

                if (!canMove)
                {
                    break;
                }

                System.Threading.Thread.Sleep(100);

                RunOnUiThread(() =>
                {
                    HideDrawingBackGround();
                    centerX += 5;
                });
            }

            RunOnUiThread(DrawBlack);
        }

        public void ResetPosition()
        {
            RunOnUiThread(() =>
            {
                HideDrawingBackGround();

                centerX = initialX;
                centerY = initialY;

                DrawBlack();
            });
        }
    }
}
