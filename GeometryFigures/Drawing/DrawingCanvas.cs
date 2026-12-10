
using System;
using System.Drawing;
using System.Windows.Forms;

namespace GeometryFigures.Drawing
{
    public class DrawingCanvas : Panel
    {
        private Bitmap? buffer;

        public DrawingCanvas()
        {
            DoubleBuffered = true;
            ResizeRedraw = true;
            BackColor = Color.White;
        }

        private Bitmap EnsureBuffer()
        {
            int width = Math.Max(1, ClientSize.Width);
            int height = Math.Max(1, ClientSize.Height);

            if (buffer == null ||
                buffer.Width != width ||
                buffer.Height != height)
            {
                Bitmap newBuffer = new Bitmap(width, height);

                using (Graphics graphics =
                    Graphics.FromImage(newBuffer))
                {
                    graphics.Clear(BackColor);

                    if (buffer != null)
                    {
                        graphics.DrawImageUnscaled(buffer, 0, 0);
                    }
                }

                buffer?.Dispose();
                buffer = newBuffer;
            }

            return buffer;
        }

        public void DrawOnCanvas(Action<Graphics> drawAction)
        {
            using (Graphics graphics =
                Graphics.FromImage(EnsureBuffer()))
            {
                drawAction(graphics);
            }

            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            e.Graphics.DrawImageUnscaled(EnsureBuffer(), 0, 0);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                buffer?.Dispose();
            }

            base.Dispose(disposing);
        }
    }
}
