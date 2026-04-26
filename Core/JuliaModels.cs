namespace JuliaFractalExplorer.Core
{
    public class JuliaParameters
    {
        public double CR { get; set; } = -0.7;
        public double CI { get; set; } = 0.27015;
        public int MaxIterations { get; set; } = 256;
        public int GridRows { get; set; } = 3;
        public int GridCols { get; set; } = 3;
        public FractalType Type { get; set; } = FractalType.SingleJulia;

        public JuliaParameters Clone() => (JuliaParameters)MemberwiseClone();
    }

    public class ViewPort
    {
        public double RealMin { get; set; } = -2.0;
        public double RealMax { get; set; } = 2.0;
        public double ImagMin { get; set; } = -1.5;
        public double ImagMax { get; set; } = 1.5;

        public static ViewPort Default => new ViewPort();

        public ViewPort ZoomInto(double centerReal, double centerImag, double factor)
        {
            double hw = (RealMax - RealMin) * factor / 2;
            double hh = (ImagMax - ImagMin) * factor / 2;
            return new ViewPort
            {
                RealMin = centerReal - hw,
                RealMax = centerReal + hw,
                ImagMin = centerImag - hh,
                ImagMax = centerImag + hh
            };
        }
    }
}
