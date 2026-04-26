using JuliaFractalExplorer.Core;
using System.Collections.Generic;

namespace JuliaFractalExplorer.Colors
{
    public class ColorService
    {
        private readonly List<IColorProvider> _providers;
        private int _index = 0;

        public ColorService()
        {
            _providers = new List<IColorProvider>
            {
                new FireColorProvider(),
                new OceanColorProvider(),
                new IceColorProvider(),
                new ElectricColorProvider(),
                new SunsetColorProvider(),
                new PsychedelicColorProvider()
            };
        }

        public IColorProvider Current => _providers[_index];

        public IReadOnlyList<IColorProvider> All => _providers.AsReadOnly();

        public void Select(string name)
        {
            int i = _providers.FindIndex(p => p.Name == name);
            if (i >= 0) _index = i;
        }
    }
}

