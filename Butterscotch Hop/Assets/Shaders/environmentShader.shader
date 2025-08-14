Shader "Unlit/environmentShader"
{
    Properties
    {
        [NoScaleOffset] _MainTex("Texture", 2D) = "white" {}
        _Color("Main Color", Color) = (1,1,1,1)
    }
        SubShader
        {

            Pass
            {
            // indicate that our pass is the "base" pass in forward
            // rendering pipeline. It gets ambient and main directional
            // light data set up; light direction in _WorldSpaceLightPos0
            // and color in _LightColor0
            Tags {"LightMode" = "ForwardBase"}

            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc" // for UnityObjectToWorldNormal
            #include "UnityLightingCommon.cginc" // for _LightColor0

            #pragma multi_compile_fwdbase nolightmap nodirlightmap nodynlightmap novertexlight
            // shadow helper functions and macros
            #include "AutoLight.cginc"

        struct v2f
        {
            float2 uv : TEXCOORD0;
            float4 pos : SV_POSITION;
            float3 normal : NORMAL;
            LIGHTING_COORDS(1, 2) // shadows
        };

        v2f vert(appdata_base v)
        {
            v2f o;

            o.pos = UnityObjectToClipPos(v.vertex);
            o.uv = v.texcoord;
            half3 worldNormal = UnityObjectToWorldNormal(v.normal);
            o.normal = worldNormal;
            // compute shadows data
            TRANSFER_VERTEX_TO_FRAGMENT(o);

            return o;
        }

        fixed4 _Color;

        fixed4 frag(v2f i) : SV_Target
        {
            float fragDot = max(0, dot(i.normal, _WorldSpaceLightPos0.xyz));
            fixed shadow = SHADOW_ATTENUATION(i);
            if (fragDot > 0.2f && shadow > 0.5)
            return _Color;
            else
            return (float4(0.65,0.83,0.89,1) * _Color);

        }
    ENDCG
    }
            UsePass "Legacy Shaders/VertexLit/SHADOWCASTER"
   }
}
