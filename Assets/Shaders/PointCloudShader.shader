Shader "Custom/PointCloudShader"
{
    Properties
    {
        _Color ("Point Color", Color) = (0, 1, 1, 1)
        _PointSize ("Point Size", Float) = 1.0
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" "Queue"="Geometry" }
        LOD 100

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            StructuredBuffer<float3> _PointBuffer;
            fixed4 _Color;
            float _PointSize;

            struct v2f
            {
                float4 pos : SV_POSITION;
                float size : PSIZE;
            };

            v2f vert (uint id : SV_VertexID)
            {
                v2f o;
                float3 localPos = _PointBuffer[id];
                o.pos = UnityObjectToClipPos(float4(localPos, 1.0));
                
                o.size = _PointSize; 
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                return _Color;
            }
            ENDCG
        }
    }
}