using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace KDSSample.Controls
{
    public class LoadingOverlayControl : Control
    {
        private readonly Timer _spinTimer = new Timer();
        private float _spinAngle = 0f;
        private Bitmap _blurredBackground;

        private const int SpinnerDiameter = 52;
        private const float SpinnerThickness = 5f;
        private const float SpinnerArcSpan = 90f;
        private const int TextSpacing = 12;
        private const string LoadingText = "Loading...";
        private const int BlurRadius = 10;
        private const int BlurPasses = 2;

        public LoadingOverlayControl()
        {
            SetStyle(
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw |
                ControlStyles.UserPaint |
                ControlStyles.SupportsTransparentBackColor,
                true);

            BackColor = Color.Transparent;
            TabStop = false;
            Cursor = Cursors.WaitCursor;

            _spinTimer.Interval = 25;
            _spinTimer.Tick += OnSpinTick;
        }

        /// <summary>Captures the parent control surface and stores a blurred copy as the background.</summary>
        public void CaptureBackground(Control source)
        {
            _blurredBackground?.Dispose();
            _blurredBackground = null;

            try
            {
                using (var raw = new Bitmap(source.ClientSize.Width, source.ClientSize.Height, PixelFormat.Format32bppArgb))
                {
                    source.DrawToBitmap(raw, source.ClientRectangle);
                    _blurredBackground = ApplyBoxBlur(raw, BlurRadius, BlurPasses);
                }
            }
            catch { }

            Invalidate();
        }

        private static Bitmap ApplyBoxBlur(Bitmap source, int radius, int passes)
        {
            int w = source.Width, h = source.Height;
            var srcData = source.LockBits(
                new Rectangle(0, 0, w, h), ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);
            int stride = Math.Abs(srcData.Stride);
            byte[] buf = new byte[stride * h];
            Marshal.Copy(srcData.Scan0, buf, 0, buf.Length);
            source.UnlockBits(srcData);

            byte[] tmp = new byte[buf.Length];
            for (int p = 0; p < passes; p++)
            {
                BlurHorizontal(buf, tmp, w, h, stride, radius);
                BlurVertical(tmp, buf, w, h, stride, radius);
            }

            var result = new Bitmap(w, h, PixelFormat.Format32bppArgb);
            var dstData = result.LockBits(
                new Rectangle(0, 0, w, h), ImageLockMode.WriteOnly, PixelFormat.Format32bppArgb);
            Marshal.Copy(buf, 0, dstData.Scan0, buf.Length);
            result.UnlockBits(dstData);
            return result;
        }

        private static void BlurHorizontal(byte[] src, byte[] dst, int w, int h, int stride, int radius)
        {
            for (int y = 0; y < h; y++)
            {
                for (int ch = 0; ch < 3; ch++)
                {
                    int sum = 0, count = 0;
                    for (int dx = -radius; dx <= radius; dx++)
                    {
                        if (dx >= 0 && dx < w)
                        { sum += src[y * stride + dx * 4 + ch]; count++; }
                    }
                    for (int x = 0; x < w; x++)
                    {
                        dst[y * stride + x * 4 + ch] = (byte)(count > 0 ? sum / count : 0);
                        int rem = x - radius;
                        int add = x + radius + 1;
                        if (rem >= 0 && rem < w) { sum -= src[y * stride + rem * 4 + ch]; count--; }
                        if (add >= 0 && add < w) { sum += src[y * stride + add * 4 + ch]; count++; }
                    }
                }
                for (int x = 0; x < w; x++)
                    dst[y * stride + x * 4 + 3] = 255;
            }
        }

        private static void BlurVertical(byte[] src, byte[] dst, int w, int h, int stride, int radius)
        {
            for (int x = 0; x < w; x++)
            {
                for (int ch = 0; ch < 3; ch++)
                {
                    int sum = 0, count = 0;
                    for (int dy = -radius; dy <= radius; dy++)
                    {
                        if (dy >= 0 && dy < h)
                        { sum += src[dy * stride + x * 4 + ch]; count++; }
                    }
                    for (int y = 0; y < h; y++)
                    {
                        dst[y * stride + x * 4 + ch] = (byte)(count > 0 ? sum / count : 0);
                        int rem = y - radius;
                        int add = y + radius + 1;
                        if (rem >= 0 && rem < h) { sum -= src[rem * stride + x * 4 + ch]; count--; }
                        if (add >= 0 && add < h) { sum += src[add * stride + x * 4 + ch]; count++; }
                    }
                }
            }
            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                    dst[y * stride + x * 4 + 3] = 255;
        }

        private void OnSpinTick(object sender, EventArgs e)
        {
            _spinAngle = (_spinAngle + 9f) % 360f;
            Invalidate();
        }

        protected override void OnVisibleChanged(EventArgs e)
        {
            base.OnVisibleChanged(e);
            if (Visible)
                _spinTimer.Start();
            else
                _spinTimer.Stop();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            // Background: blurred capture or solid fallback
            if (_blurredBackground != null)
            {
                g.DrawImage(_blurredBackground, 0, 0);
                using (var veil = new SolidBrush(Color.FromArgb(80, 255, 255, 255)))
                    g.FillRectangle(veil, ClientRectangle);
            }
            else
            {
                using (var brush = new SolidBrush(Color.FromArgb(200, 211, 215, 219)))
                    g.FillRectangle(brush, ClientRectangle);
            }

            var cx = ClientSize.Width / 2f;
            var cy = ClientSize.Height / 2f;

            var spinnerRect = new RectangleF(
                cx - SpinnerDiameter / 2f,
                cy - SpinnerDiameter / 2f,
                SpinnerDiameter,
                SpinnerDiameter);

            using (var trackPen = new Pen(Color.FromArgb(192, 196, 200), SpinnerThickness))
            {
                trackPen.StartCap = LineCap.Round;
                trackPen.EndCap = LineCap.Round;
                g.DrawEllipse(trackPen, spinnerRect);
            }

            using (var arcPen = new Pen(Color.FromArgb(0, 120, 212), SpinnerThickness))
            {
                arcPen.StartCap = LineCap.Round;
                arcPen.EndCap = LineCap.Round;
                g.DrawArc(arcPen, spinnerRect, _spinAngle, SpinnerArcSpan);
            }

            using (var font = new Font("Segoe UI", 11f, FontStyle.Regular, GraphicsUnit.Point))
            using (var brush = new SolidBrush(Color.FromArgb(80, 84, 90)))
            {
                var textSize = g.MeasureString(LoadingText, font);
                g.DrawString(
                    LoadingText,
                    font,
                    brush,
                    cx - textSize.Width / 2f,
                    cy + SpinnerDiameter / 2f + TextSpacing);
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _spinTimer.Stop();
                _spinTimer.Dispose();
                _blurredBackground?.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
