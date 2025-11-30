using UnityEngine;
using System.Runtime.InteropServices;

namespace Sam3dImporter
{
    [StructLayout(LayoutKind.Sequential)]
    public struct GaussianData
    {
        public Vector3 pos;
        public Vector3 color;
        public Vector3 scale;
        public Quaternion rot;
        public float opacity;
    }

    [System.Serializable]
    public sealed class PlyImportSettings
    {
        public bool useSam3DCoords = true;
        public bool invertX = false;
        public bool invertY = false;
        public bool invertZ = false;
    }
}

