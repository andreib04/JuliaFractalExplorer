namespace JuliaFractalExplorer.Fractal
{
    public class JuliaCalculator
    {
        public int Iterate(double real, double imag, double cr, double ci, int maxIter)
        {
            double zr = real, zi = imag;
            for(int i = 0; i< maxIter; i++)
            {
                if (zr * zr + zi * zi > 4.0) return i;
                double newZr = zr * zr - zi * zi + cr;
                zi = 2.0 * zr * zi + ci;
                zr = newZr;
            }
            return maxIter;
        }
    }
}
