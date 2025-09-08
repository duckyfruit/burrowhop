Shader "Unlit/shinyShader"
{
    Properties
    {
        [NoScaleOffset] _MainTex("Texture", 2D) = "white" {}
        _Color("Main Color", Color) = (1,1,1,1)
        _Highlight("Highlight Color", Color) = (1,1,1,1)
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
            SHADOW_COORDS(1) // put shadows data into TEXCOORD1
            fixed3 diff : COLOR0;
            fixed3 ambient : COLOR1;
            float4 pos : SV_POSITION;
            float dot : DOT;
        };

        v2f vert(appdata_base v)
        {
            v2f o;

            //v.vertex.y += sin(2 * (v.vertex.x + _Time.y)) * 0.3;

            o.pos = UnityObjectToClipPos(v.vertex);
            o.uv = v.texcoord;
            half3 worldNormal = UnityObjectToWorldNormal(v.normal);
            half nl = max(0, dot(worldNormal, _WorldSpaceLightPos0.xyz));
            o.diff = nl * _LightColor0.rgb;
            o.ambient = ShadeSH9(half4(worldNormal, 1));
            // compute shadows data
            TRANSFER_SHADOW(o)

            o.dot = nl;
            return o;


        }
        fixed4 _Color;
        fixed4 _Highlight;
        fixed4 frag(v2f i) : SV_Target
        {

            fixed shadow = SHADOW_ATTENUATION(i);
            if (i.dot > 0.85)
                return _Highlight;
            else if (i.dot > 0.2f && shadow > 0.5)
                return _Color;
            else
                return (float4(0.65,0.83,0.89,1) * _Color);

        }
    ENDCG
    }
            UsePass "Legacy Shaders/VertexLit/SHADOWCASTER"
        }
}
