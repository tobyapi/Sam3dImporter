using UnityEngine;
using System.IO;
using System.Collections.Generic;
using System.Linq;

namespace Sam3dImporter
{
    public sealed class PlyLoader
    {
        static readonly Quaternion sam3dFixRot = Quaternion.Euler(-90, 0, 0);

        public static GaussianData[] Load(string filePath, PlyImportSettings settings)
        {
            if (!File.Exists(filePath))
            {
                Debug.LogError($"File not found: {filePath}");
                return null;
            }

            var (isBinary, vertexCount, properties) = ParseHeader(filePath);

            Debug.Log($"[PlyLoader] Loading {vertexCount} points. Mode: {(isBinary ? "Binary" : "ASCII")}");

            var indexer = new PropertyIndexer(properties);
            var validData = new List<GaussianData>(vertexCount);

            using (FileStream fs = new FileStream(filePath, FileMode.Open))
            using (BinaryReader br = new BinaryReader(fs))
            {
                SkipLineBreaks(br);
                for (var i = 0; i < vertexCount; i++)
                {
                    var gaussian = new GaussianData()
                    {
                       scale = Vector3.one,
                       rot = Quaternion.identity,
                       opacity = 1.0f,
                       color = Vector3.one,  
                    };

                    for (var p = 0; p < properties.Count; p++)
                    {
                        var val = 0f;
                        if (properties[p].type == PlyPropertyType.Float)
                        {
                            val = br.ReadSingle();
                        }
                        else if (properties[p].type == PlyPropertyType.UChar)
                        {
                            val = br.ReadByte() / 255.0f;
                        }
                        else
                        {
                            br.ReadByte();
                        }

                        if (p == indexer.X) gaussian.pos.x = val;
                        else if (p == indexer.Y) gaussian.pos.y = val;
                        else if (p == indexer.Z) gaussian.pos.z = val;
                        else if (p == indexer.R) gaussian.color.x = val;
                        else if (p == indexer.G) gaussian.color.y = val;
                        else if (p == indexer.B) gaussian.color.z = val;
                        else if (p == indexer.Opacity) gaussian.opacity = val;
                        else if (p == indexer.S0) gaussian.scale.x = val;
                        else if (p == indexer.S1) gaussian.scale.y = val;
                        else if (p == indexer.S2) gaussian.scale.z = val;
                        else if (p == indexer.R0) gaussian.rot.w = val;
                        else if (p == indexer.R1) gaussian.rot.x = val;
                        else if (p == indexer.R2) gaussian.rot.y = val;
                        else if (p == indexer.R3) gaussian.rot.z = val;
                    }

                    if (ProcessPoint(ref gaussian, settings))
                    {
                        validData.Add(gaussian);
                    }
                }
            }
            return validData.ToArray();
        }

        static void SkipLineBreaks(BinaryReader br)
        {
            var line = string.Empty;
            while (line != "end_header") 
            { 
                char c;
                var temp = string.Empty; 
                while ((c = br.ReadChar()) != '\n')
                {
                    if (c != '\r')
                    {
                        temp += c;
                    }
                }
                line = temp; 
            }
        }

        static (bool isBinary, int vertexCount, List<PlyProperty> properties) ParseHeader(string filePath)
        {
            var headers = new List<string>();
            using (var sr = new StreamReader(filePath))
            {
                var line = string.Empty;
                while ((line = sr.ReadLine()) != null)
                {
                    headers.Add(line);
                    if (line.Trim() == "end_header") break;
                }
            }

            var isBinary = headers.Exists(h => h.Contains("format binary_little_endian"));
            var vertexCount = 0;
            var properties = new List<PlyProperty>();

            foreach (var line in headers)
            {
                if (line.StartsWith("element vertex"))
                {
                    vertexCount = int.Parse(line.Split(' ')[2]);
                }
                else if (line.StartsWith("property"))
                {
                    var parts = line.Split(' ');
                    var type = parts[1] switch
                    {
                        "float" or "float32" => PlyPropertyType.Float,
                        "uchar" or "uint8" => PlyPropertyType.UChar,
                        _ => PlyPropertyType.Other,  
                    };
                    properties.Add(new PlyProperty {
                        name = parts.Last(),
                        type = type
                    });
                }
            }
            return (isBinary, vertexCount, properties);
        }

        static bool ProcessPoint(ref GaussianData g, PlyImportSettings settings)
        {
            if (float.IsNaN(g.pos.x))
            {
                return false;
            }

            if (g.color.x < 0.05f && g.color.y < 0.05f && g.color.z < 0.05f)
            {
                g.scale = Vector3.zero;
            }

            if (g.opacity <= 0.0f)
            {
                g.opacity = 1.0f;
            }

            if (g.scale.x <= 1e-6f)
            {
                g.scale = Vector3.one;
            }

            if (settings.invertX)
            {
                g.pos.x *= -1;
                g.rot.y *= -1;
                g.rot.z *= -1;
            }
            
            if (settings.invertY)
            {
                g.pos.y *= -1;
            }
            
            if (settings.invertZ)
            {
                g.pos.z *= -1;
            }

            if (settings.useSam3DCoords)
            {
                var ty = g.pos.y;
                var tz = g.pos.z;
                g.pos.y = tz;
                g.pos.z = -ty;
                g.rot = sam3dFixRot * g.rot;
            }

            return true;
        }
    }
}
