using System.Drawing;
using System.Windows.Forms;

namespace JuliaFractalExplorer.UI
{
    public class FractalPictureBox : PictureBox
    {
        public event System.EventHandler<PointF> ZoomRequested;
        public event System.EventHandler ZoomOutRequested;

        private bool _isRendering;

        public bool IsRendering
        {
            get { return _isRendering; }
            set
            {
                _isRendering = value;
                Cursor = value ? Cursors.WaitCursor : Cursors.Cross;
            }
        }

        public FractalPictureBox()
        {
            SizeMode = PictureBoxSizeMode.Zoom;
            BackColor = Color.Black;
            Dock = DockStyle.Fill;
            BorderStyle = BorderStyle.None;
        }

        protected override void OnMouseClick(MouseEventArgs e)
        {
            base.OnMouseClick(e);
            if (_isRendering) return;

            if (e.Button == MouseButtons.Left)
                ZoomRequested?.Invoke(this, new PointF(e.X, e.Y));
            else if (e.Button == MouseButtons.Right)
                ZoomOutRequested?.Invoke(this, System.EventArgs.Empty);
        }

        public void ShowLoading()
        {
            var g = CreateGraphics();
            var font = new Font("Segoe UI", 14f, FontStyle.Bold);
            g.FillRectangle(Brushes.Black, ClientRectangle);
            g.DrawString("Rendering...", font, Brushes.DimGray,
                Width / 2f - 55, Height / 2f - 12);
            font.Dispose();
            g.Dispose();
        }
    }
}
