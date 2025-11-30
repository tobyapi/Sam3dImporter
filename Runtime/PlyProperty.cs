namespace Sam3dImporter
{
    public sealed class PlyProperty
    {
        public string name;
        public PlyPropertyType type;
    }

    public enum PlyPropertyType
    {
        Float,
        UChar,
        Other
    }
}