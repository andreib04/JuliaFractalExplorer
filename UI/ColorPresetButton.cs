using JuliaFractalExplorer.Core;
using System.Drawing;
using System.Windows.Forms;

namespace JuliaFractalExplorer.UI
{
    public class ColorPresetButton : Panel
    {
        private readonly IColorProvider _provider;
        private bool _selected;

        public event System.EventHandler<IColorProvider> PresetSelected;

        public bool Selected
        {
            get { return _selected; }
            set { _selected = value; Invalidate(); }
        }

        public ColorPresetButton(IColorProvider provider)
        {
            _provider = provider;
            Size = new Size(135, 52);
            Cursor = Cursors.Hand;
            BackColor = Color.FromArgb(35, 35, 45);
            Margin = new Padding(3);
            BorderStyle = BorderStyle.FixedSingle;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.Clear(BackColor);

            for (int x = 0; x < Width - 2; x++)
            {
                int iter = x * 100 / System.Math.Max(Width - 2, 1);
                var c = _provider.GetColor(iter, 100);
                var pen = new Pen(c);
                g.DrawLine(pen, x, 2, x, 14);
                pen.Dispose();
            }

            var fontName = new Font("Segoe UI", 8.5f, FontStyle.Bold);
            var brushName = new SolidBrush(_selected ? Color.White : Color.LightGray);
            g.DrawString(_provider.Name, fontName, brushName, 3, 18);
            fontName.Dispose();
            brushName.Dispose();

            var fontDesc = new Font("Segoe UI", 7f);
            var brushDesc = new SolidBrush(Color.Gray);
            g.DrawString(_provider.Description, fontDesc, brushDesc, 3, 34);
            fontDesc.Dispose();
            brushDesc.Dispose();

            if (_selected)
            {
                var pen = new Pen(Color.CornflowerBlue, 2f);
                g.DrawRectangle(pen, 1, 1, Width - 3, Height - 3);
                pen.Dispose();
            }
        }

        protected override void OnMouseClick(MouseEventArgs e)
        {
            base.OnMouseClick(e);
            PresetSelected?.Invoke(this, _provider);
        }

        protected override void OnMouseEnter(System.EventArgs e)
        {
            base.OnMouseEnter(e);
            BackColor = Color.FromArgb(50, 50, 65);
            Invalidate();
        }

        protected override void OnMouseLeave(System.EventArgs e)
        {
            base.OnMouseLeave(e);
            BackColor = Color.FromArgb(35, 35, 45);
            Invalidate();
        }
    }
}
