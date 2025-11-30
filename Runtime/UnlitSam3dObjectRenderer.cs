using UnityEngine;
using System.IO;
using System.Runtime.InteropServices;

namespace Sam3dImporter
{
    [ExecuteAlways]
    public class UnlitSam3dObjectRenderer : MonoBehaviour
    {
        [Header("File Settings")]
        [SerializeField] Object plyFile;
        [SerializeField] string plyFilePath = "Assets/sam3d-splat.ply";
        [SerializeField] Material splatMaterial;

        [Header("Import Settings (Reload required)")]
        [SerializeField] PlyImportSettings importSettings = new PlyImportSettings();

        [Header("Rendering Settings")]
        [Range(0.0f, 1.0f)] [SerializeField] float pointSize = 0.05f;
        [SerializeField] Color colorTint = Color.white;

        ComputeBuffer dataBuffer;
        int vertexCount = 0;

        void OnValidate()
        {
    #if UNITY_EDITOR
            if (plyFile != null)
            {
                string path = UnityEditor.AssetDatabase.GetAssetPath(plyFile);
                if (plyFilePath != path) plyFilePath = path;
            }
    #endif
        }

        void OnEnable()
        {
            if (dataBuffer == null)
            {
                Reload();
            }
        }

        [ContextMenu("Reload PLY")]
        public void Reload()
        {
            ReleaseBuffer();
            
            var data = PlyLoader.Load(plyFilePath, importSettings);
            if (data != null && data.Length > 0)
            {
                vertexCount = data.Length;
                dataBuffer = new ComputeBuffer(vertexCount, Marshal.SizeOf<GaussianData>());
                dataBuffer.SetData(data);
            }
        }

        void Update()
        {
            if (dataBuffer == null)
            {
                if (plyFile != null || File.Exists(plyFilePath))
                {
                    Reload();
                }
                return;
            }
            if (splatMaterial == null)
            {
                return;
            }
            splatMaterial.SetMatrix("_ObjectMatrix", transform.localToWorldMatrix);
            splatMaterial.SetFloat("_PointSize", pointSize);
            splatMaterial.SetColor("_ColorTint", colorTint);
            splatMaterial.SetBuffer("_GaussianData", dataBuffer);

            Graphics.DrawProcedural(splatMaterial, new Bounds(transform.position, Vector3.one * 1000), MeshTopology.Triangles, 6, vertexCount);
        }

        void OnDisable()
        {
            ReleaseBuffer();
        }

        void OnDestroy()
        {
            ReleaseBuffer();
        }

        void ReleaseBuffer()
        {
            if (dataBuffer != null)
            {
                dataBuffer.Release();
                dataBuffer = null;
            }
        }

        public void SetPlyFilePath(string plyFilePath)
        {
            this.plyFilePath = plyFilePath;
        }
    }
}
