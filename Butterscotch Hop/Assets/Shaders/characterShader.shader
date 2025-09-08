Shader "Unlit/characterShader"
{
    Properties
    {
        _NoiseTex("Noise Texture", 2D) = "white" {} //can be removed
        _Color("Main Color", Color) = (1,1,1,1) //color of the grass 
        _Highlight("Highlight Color", Color) = (1,1,1,1)

        [Header(Trample)] //grass player interaction
        _Trample("Trample", Vector) = (0, 0, 0, 0) //vector 
        _TrampleStrength("Trample Strength", Range(0, 1)) = 0.2 //strength of the trample
        _Rustle("Rustle Time", Range(0,5)) = 3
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

                float randX;
                float randY;
                float4 grassPos;
                float _Rustle;
                float4 _Trample;
                float _TrampleStrength;

                sampler2D _NoiseTex;

                struct inVer
                {
                    float4 vertex : POSITION;
                    float3 normal : NORMAL;
                    float3 texCoord : TEXCOORD0;
                };

                struct v2f
                {
                    float2 uv : TEXCOORD0;
                    float4 pos : SV_POSITION;
                    float3 normal : NORMAL;
                    LIGHTING_COORDS(1, 2) // shadows
                };


                v2f vert(inVer v)
                {
                    //return variable v2f
                    v2f o;
                    
                    //get the position of the object with the given material, put it's x and y position into randX and randY
                    grassPos = mul(unity_ObjectToWorld, float4(0, 0, 0, 1));
                    randX = grassPos.x;
                    randY = grassPos.z;


                    /* if (_Trample.x == randX && _Trample.z == randY)
                     {
                         v.vertex.x += (sin((v.vertex.y + _Time.y + (randX + randY))) * 0.001)/(0.001 * _Rustle); //wave function for moving the blades of grass
                         v.vertex.y += cos((v.vertex.x + _Time.y + (randX + randY))) * 0.001; //wave function for moving the blades of grass
                         _Rustle += 0.1;
                     }
                     else
                     { */
                    v.vertex.x += sin(2 * (v.vertex.y + _Time.y + (randX + randY))) * 0.0015; //wave function for moving the blades of grass
                    v.vertex.y += cos(2 * (v.vertex.x + _Time.y + (randX + randY))) * 0.001; //wave function for moving the blades of grass
                //}

                    o.pos = UnityObjectToClipPos(v.vertex); //convert vertex position for o
                    o.uv = v.texCoord; //copy over texture coordinates 
                    half3 worldNormal = UnityObjectToWorldNormal(v.normal); //get the world normal
                    o.normal = worldNormal; //set o normal to the normal of the object with the shader (compute cell shading in fragment function)
                    
                    TRANSFER_VERTEX_TO_FRAGMENT(o);// compute shadows data

                    return o;
          
                }

                fixed4 _Color;
                fixed4 _Highlight;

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
            Pass
            {
                Tags
                {
                    "LightMode" = "ShadowCaster"
                }

                CGPROGRAM
                #pragma vertex vert
                #pragma fragment frag
                #pragma multi_compile_shadowcaster
                #include "UnityCG.cginc"
                float randX;
                float randY;
                float4 grassPos;
                float _Rustle;
                float4 _Trample;
                float _TrampleStrength;

                struct v2f {
                    V2F_SHADOW_CASTER;
                };

                v2f vert(appdata_base v)
                {
                    grassPos = mul(unity_ObjectToWorld, float4(0, 0, 0, 1));
                    randX = grassPos.x;
                    randY = grassPos.z;
                    
                    v2f o;

                   /* if (_Trample.x == randX && _Trample.z == randY)
                    {
                        v.vertex.x += (sin((v.vertex.y + _Time.y + (randX + randY))) * 0.001)/(0.001 * _Rustle); //wave function for moving the blades of grass
                        v.vertex.y += cos((v.vertex.x + _Time.y + (randX + randY))) * 0.001; //wave function for moving the blades of grass
                        _Rustle += 0.1;
                    }
                    else
                    { */
                        v.vertex.x += sin(2 * (v.vertex.y + _Time.y + (randX + randY))) * 0.0015; //wave function for moving the blades of grass
                        v.vertex.y += cos(2 * (v.vertex.x + _Time.y + (randX + randY))) * 0.001; //wave function for moving the blades of grass
                    //}
                    TRANSFER_SHADOW_CASTER_NORMALOFFSET(o)
                    return o;
                }

                float4 frag(v2f i) : SV_Target
                {
                    SHADOW_CASTER_FRAGMENT(i)
                }
                ENDCG
            }
    }
}
