using JuliaFractalExplorer.Core;
using System.Collections.Generic;

namespace JuliaFractalExplorer.Fractal
{
    public class ZoomManager
    {
        private readonly Stack<ViewPort> _history = new Stack<ViewPort>();

        public ViewPort Current { get; private set; } = ViewPort.Default;
        public bool CanZoomOut => _history.Count > 0;
        public int Depth => _history.Count;

        public ViewPort ZoomIn(double screenX, double screenY,
                               int renderW, int renderH, double factor = 0.35)
        {
            double cr = Current.RealMin + screenX / renderW * (Current.RealMax - Current.RealMin);
            double ci = Current.ImagMin + screenY / renderH * (Current.ImagMax - Current.ImagMin);
            _history.Push(Current);
            Current = Current.ZoomInto(cr, ci, factor);
            return Current;
        }

        public ViewPort ZoomOut()
        {
            if (CanZoomOut) Current = _history.Pop();
            return Current;
        }

        public ViewPort Reset()
        {
            _history.Clear();
            Current = ViewPort.Default;
            return Current;
        }
    }
}
