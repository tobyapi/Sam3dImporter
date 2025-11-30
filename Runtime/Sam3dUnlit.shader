Shader "Custom/Sam3dUnlit"
{
    Properties
    {
        _PointSize ("Point Size", Float) = 1.0        
        _ColorTint ("Color Tint", Color) = (1,1,1,1)
        [Toggle] _OverrideColor ("Override Data Color", Float) = 0
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" "Queue"="Geometry" }
        Cull Off
        ZWrite On 
        Blend Off

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 5.0
            #include "UnityCG.cginc"

            struct GaussianData
            {
                float3 pos;
                float3 color;
                float3 scale;
                float4 rot;
                float opacity;
            };

            StructuredBuffer<GaussianData> _GaussianData;
            
            float _PointSize;
            float4 _ColorTint;
            float _OverrideColor;
            float4x4 _ObjectMatrix;

            struct v2f
            {
                float4 pos : SV_POSITION;
                float4 col : COLOR;
                float2 uv : TEXCOORD0;
            };

            v2f vert (uint vID : SV_VertexID, uint iID : SV_InstanceID)
            {
                v2f o;
                GaussianData d = _GaussianData[iID];

                float4 worldPos = mul(_ObjectMatrix, float4(d.pos, 1.0));
                float3 viewPos = mul(UNITY_MATRIX_V, worldPos).xyz;
                
                float2 quad[6] = { float2(-0.5, -0.5), float2(0.5, -0.5), float2(-0.5, 0.5),
                                   float2(-0.5, 0.5), float2(0.5, -0.5), float2(0.5, 0.5) };
                float2 offset = quad[vID];

                float maxScale = max(d.scale.x, max(d.scale.y, d.scale.z));
                if (isnan(maxScale) || maxScale < 0.000001)
                {
                    o.pos = 0; o.col = 0; o.uv = 0; return o;
                }

                float finalSize = maxScale * _PointSize;
                viewPos.xy += offset * finalSize;
                
                o.pos = mul(UNITY_MATRIX_P, float4(viewPos, 1.0));
                o.uv = offset * 2.0;

                float3 baseColor;
                if (_OverrideColor > 0.5)
                {
                    baseColor = _ColorTint.rgb;
                }
                else
                {
                    baseColor = d.color * _ColorTint.rgb;
                }

                o.col = float4(baseColor, d.opacity);
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                float distSq = dot(i.uv, i.uv);
                if (distSq > 1.0)
                {
                    discard;
                }
                float alpha = exp(-0.5 * distSq * 4.0) * i.col.a;
                
                if (alpha < 0.1)
                {
                    discard;
                }
                return fixed4(i.col.rgb, 1.0);
            }
            ENDCG
        }
    }
}