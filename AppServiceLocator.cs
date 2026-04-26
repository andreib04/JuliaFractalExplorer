using JuliaFractalExplorer.Colors;
using JuliaFractalExplorer.Core;
using JuliaFractalExplorer.Fractal;

namespace JuliaFractalExplorer
{
    public class AppServiceLocator
    {
        public static ColorService ColorService { get; } = new ColorService();
        public static ZoomManager ZoomManager { get; } = new ZoomManager();
        public static FractalRenderer Renderer { get; } = new FractalRenderer();
        public static JuliaParameters Parameters { get; } = new JuliaParameters();
    }
}
