using System.Drawing;

namespace JuliaFractalExplorer.Core
{
    public interface IColorProvider
    {
        string Name { get; }
        string Description { get; }
        Color GetColor(int iteration, int maxIterations);
    }
}
