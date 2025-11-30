using System.Collections.Generic;

namespace Sam3dImporter
{
    sealed class PropertyIndexer
    {
        public int X { get; private set; }
        public int Y { get; private set; }
        public int Z { get; private set; }
        public int R { get; private set; }
        public int G { get; private set; }
        public int B { get; private set; }
        public int Opacity { get; private set; }
        public int S0 { get; private set; }
        public int S1 { get; private set; }
        public int S2 { get; private set; }
        public int R0 { get; private set; }
        public int R1 { get; private set; }
        public int R2 { get; private set; }
        public int R3 { get; private set; }

        public PropertyIndexer(List<PlyProperty> properties)
        {
            X = properties.FindIndex(p => p.name == "x");
            Y = properties.FindIndex(p => p.name == "y");
            Z = properties.FindIndex(p => p.name == "z");

            R = properties.FindIndex(p => p.name == "f_dc_0");
            if (R == -1)
            {
                R = properties.FindIndex(p => p.name == "red");
            }

            G = properties.FindIndex(p => p.name == "f_dc_1");
            if (G == -1)
            {
                G = properties.FindIndex(p => p.name == "green");
            }

            B = properties.FindIndex(p => p.name == "f_dc_2");
            if (B == -1)
            {
                B = properties.FindIndex(p => p.name == "blue");
            }

            Opacity = properties.FindIndex(p => p.name == "opacity");
            if (Opacity == -1)
            {
                Opacity = properties.FindIndex(p => p.name == "alpha");
            }

            S0 = properties.FindIndex(p => p.name == "scale_0");
            S1 = properties.FindIndex(p => p.name == "scale_1");
            S2 = properties.FindIndex(p => p.name == "scale_2");

            R0 = properties.FindIndex(p => p.name == "rot_0");
            R1 = properties.FindIndex(p => p.name == "rot_1");
            R2 = properties.FindIndex(p => p.name == "rot_2");
            R3 = properties.FindIndex(p => p.name == "rot_3");
        }
    }
}