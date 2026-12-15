Shader "EscapeFaculdade/Vigia"
{
    Properties
    {
        _BaseMap ("Albedo", 2D) = "white" {}
        _BaseColor ("Cor", Color) = (1,1,1,1)
        _Portrait ("Professor da abertura", 2D) = "black" {}
        _Region ("Região do retrato", Float) = 0
        _Fabric ("Trama", Range(0,1)) = 0
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Geometry" }
        Pass
        {
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_instancing
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            TEXTURE2D(_BaseMap);
            SAMPLER(sampler_BaseMap);
            TEXTURE2D(_Portrait);
            SAMPLER(sampler_Portrait);
            float4x4 _VigiaLocal;
            CBUFFER_START(UnityPerMaterial)
                half4 _BaseColor;
                half _Fabric;
                half _Region;
            CBUFFER_END
            struct Attributes
            {
                float4 position : POSITION;
                float2 uv : TEXCOORD0;
                float3 normal : NORMAL;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };
            struct Varyings
            {
                float4 position : SV_POSITION;
                float2 uv : TEXCOORD0;
                float3 light : TEXCOORD1;
                float2 weave : TEXCOORD2;
                float edge : TEXCOORD3;
                float3 local : TEXCOORD4;
                UNITY_VERTEX_OUTPUT_STEREO
            };
            Varyings Vert(Attributes v)
            {
                Varyings o;
                UNITY_SETUP_INSTANCE_ID(v);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
                float3 world = TransformObjectToWorld(v.position.xyz);
                o.position = TransformWorldToHClip(world);
                o.uv = v.uv;
                o.local = mul(_VigiaLocal,float4(world,1)).xyz;
                float3 n = TransformObjectToWorldNormal(v.normal);
                float3 view = GetWorldSpaceNormalizeViewDir(world);
                // The flashlight follows the camera, including when the actor turns around.
                float key = saturate(dot(n, normalize(view + float3(-.36,.50,0))));
                float front = saturate(dot(view,n));
                float side = saturate(dot(n,normalize(float3(.76,.58,.26))));
                o.light = (.23 + .32*front + key*.80) * float3(1.02,1,.98)
                    + side * float3(.13,.18,.22);
                o.edge = pow(1-front,3) * .65;
                o.weave = float2(world.y, v.position.x + v.position.z);
                return o;
            }
            half4 Frag(Varyings i) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
                half3 c = SAMPLE_TEXTURE2D(_BaseMap,sampler_BaseMap,i.uv).rgb * _BaseColor.rgb;
                // Sample the original 887 x 1774 portrait, excluding the crossed arms.
                // The rear and temples retain their authored UVs.
                if (_Region > .5)
                {
                    float3 p = i.local;
                    float2 pixel;
                    half mixAmount;
                    if (_Region < 1.5)
                    {
                        pixel = float2(436 - p.x * 1000, 198 - (p.y - 1.626) * 1030);
                        mixAmount = smoothstep(.025,.075,p.z) * smoothstep(1.49,1.52,p.y);
                    }
                    else if (_Region < 2.5)
                    {
                        pixel = float2(432 - p.x * 440, 779 - (p.y - 1.2) * 277);
                        mixAmount = .90;
                    }
                    else if (_Region < 3.5)
                    {
                        bool neck = p.y > 1.39 && abs(p.x) < .105;
                        pixel = neck ? float2(436 - p.x * 765, clamp(335 - (p.y - 1.48) * 380,314,355))
                                     : float2(402 - p.x * 264, 637 - (p.y - 1.14) * 48);
                        mixAmount = neck ? .94 : .74;
                    }
                    else
                    {
                        pixel = float2(351 - p.x * 291, 1190 - (p.y - .54) * 510);
                        mixAmount = .62;
                    }
                    half4 art = SAMPLE_TEXTURE2D(_Portrait,sampler_Portrait,
                        float2(pixel.x / 887, 1 - pixel.y / 1774));
                    c = lerp(c, art.rgb * (_Region < 1.5 ? 1.36 : 1.10), art.a * mixAmount);
                }
                float fibers = sin(i.weave.x * 603) * sin(i.weave.y * 441);
                float detail = saturate(1 - fwidth(i.weave.x)*120);
                c *= 1 + .034 * _Fabric * detail * fibers;
                return half4(c * i.light + i.edge * half3(.056,.092,.105),1);
            }
            ENDHLSL
        }
    }
}
