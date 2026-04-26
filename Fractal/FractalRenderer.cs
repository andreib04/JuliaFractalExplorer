using JuliaFractalExplorer.Core;
using System.Drawing;

namespace JuliaFractalExplorer.Fractal
{
    public class FractalRenderer
    {
        private readonly JuliaCalculator _calc = new JuliaCalculator();

        public Bitmap RenderSingle(ViewPort vp, JuliaParameters p,
                                   IColorProvider colors, int w, int h)
        {
            var bmp = new Bitmap(w, h);
            double rRange = vp.RealMax - vp.RealMin;
            double iRange = vp.ImagMax - vp.ImagMin;

            for (int py = 0; py < h; py++)
                for (int px = 0; px < w; px++)
                {
                    double real = vp.RealMin + px * rRange / w;
                    double imag = vp.ImagMin + py * iRange / h;
                    int iter = _calc.Iterate(real, imag, p.CR, p.CI, p.MaxIterations);
                    bmp.SetPixel(px, py, colors.GetColor(iter, p.MaxIterations));
                }
            return bmp;
        }

        public Bitmap RenderGrid(JuliaParameters p, IColorProvider colors, int w, int h)
        {
            var bmp = new Bitmap(w, h);
            var g = Graphics.FromImage(bmp);

            int cellW = w / p.GridCols;
            int cellH = h / p.GridRows;
            int total = p.GridRows * p.GridCols;
            int midIdx = total / 2;

            for (int row = 0; row < p.GridRows; row++)
                for (int col = 0; col < p.GridCols; col++)
                {
                    int idx = row * p.GridCols + col;
                    var cellParams = new JuliaParameters
                    {
                        CR = p.CR + (idx - midIdx) * 0.08,
                        CI = p.CI + (row - p.GridRows / 2) * 0.08,
                        MaxIterations = p.MaxIterations
                    };

                    var cell = RenderSingle(ViewPort.Default, cellParams, colors, cellW, cellH);
                    g.DrawImage(cell, col * cellW, row * cellH);

                    var font = new Font("Consolas", 7f);
                    g.DrawString(string.Format("c={0:F2}+{1:F2}i", cellParams.CR, cellParams.CI),
                        font, Brushes.White, col * cellW + 2, row * cellH + 2);
                    font.Dispose();
                }

            g.Dispose();
            return bmp;
        }
    }
}
