using JuliaFractalExplorer.Core;
using System;
using System.Drawing;

namespace JuliaFractalExplorer.Colors
{
    public class FireColorProvider : IColorProvider
    {
        public string Name => "Fire";
        public string Description => "Rosu, portocaliu, galben";
        public Color GetColor(int iter, int max)
        {
            if (iter == max) return Color.Black;
            double t = (double)iter / max;
            return Color.FromArgb(255, Clamp(t * 3 * 255), Clamp((t * 3 - 1) * 255), 0);
        }
        private static int Clamp(double v) { return Math.Max(0, Math.Min(255, (int)v)); }
    }

    public class OceanColorProvider : IColorProvider
    {
        public string Name => "Ocean";
        public string Description => "Albastru adanc si teal";
        public Color GetColor(int iter, int max)
        {
            if (iter == max) return Color.Black;
            double t = (double)iter / max;
            return Color.FromArgb(255, Clamp(t * 30), Clamp(t * 130 + 60), Clamp(t * 200 + 55));
        }
        private static int Clamp(double v) { return Math.Max(0, Math.Min(255, (int)v)); }
    }

    public class IceColorProvider : IColorProvider
    {
        public string Name => "Ice";
        public string Description => "Alb rece, albastru gheata";
        public Color GetColor(int iter, int max)
        {
            if (iter == max) return Color.Black;
            double t = (double)iter / max;
            int v = (int)(t * 255);
            return Color.FromArgb(255, Clamp(v * 0.7), Clamp(v * 0.88), Math.Min(255, v));
        }
        private static int Clamp(double v) { return Math.Max(0, Math.Min(255, (int)v)); }
    }

    public class ElectricColorProvider : IColorProvider
    {
        public string Name => "Electric";
        public string Description => "Mov si cyan neon";
        public Color GetColor(int iter, int max)
        {
            if (iter == max) return Color.Black;
            double t = (double)iter / max;
            return Color.FromArgb(255,
                Clamp(Math.Sin(t * Math.PI * 6) * 127 + 128),
                Clamp(t * 80),
                Clamp(Math.Cos(t * Math.PI * 4) * 127 + 128));
        }
        private static int Clamp(double v) { return Math.Max(0, Math.Min(255, (int)v)); }
    }

    public class SunsetColorProvider : IColorProvider
    {
        public string Name => "Sunset";
        public string Description => "Roz, portocaliu, mov";
        public Color GetColor(int iter, int max)
        {
            if (iter == max) return Color.Black;
            double t = (double)iter / max;
            return Color.FromArgb(255,
                Clamp(Math.Sin(t * Math.PI) * 255),
                Clamp(t * 120),
                Clamp(Math.Cos(t * Math.PI * 0.5) * 200 + 55));
        }
        private static int Clamp(double v) { return Math.Max(0, Math.Min(255, (int)v)); }
    }

    public class PsychedelicColorProvider : IColorProvider
    {
        public string Name => "Psychedelic";
        public string Description => "Curcubeu intens ciclic";
        public Color GetColor(int iter, int max)
        {
            if (iter == max) return Color.Black;
            double t = (double)iter / max * 6 * Math.PI;
            return Color.FromArgb(255,
                Clamp(Math.Sin(t) * 127 + 128),
                Clamp(Math.Sin(t + 2.094) * 127 + 128),
                Clamp(Math.Sin(t + 4.189) * 127 + 128));
        }
        private static int Clamp(double v) { return Math.Max(0, Math.Min(255, (int)v)); }
    }
}
