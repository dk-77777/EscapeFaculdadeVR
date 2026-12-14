Shader "EscapeFaculdade/Vigia"
{
    Properties
    {
        _BaseMap ("Albedo", 2D) = "white" {}
        _BaseColor ("Cor", Color) = (1,1,1,1)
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
            CBUFFER_START(UnityPerMaterial)
                half4 _BaseColor;
                half _Fabric;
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
                float3 n = TransformObjectToWorldNormal(v.normal);
                float3 view = GetWorldSpaceNormalizeViewDir(world);
                // Broad overhead pools and a small fill to keep facial detail between lights.
                float pool = .5 + .5 * cos((world.z - 1.5) * 1.256637);
                float key = saturate(dot(n,normalize(float3(-.54,1,-.34))));
                float front = saturate(dot(view,n));
                float side = saturate(dot(n,normalize(float3(.76,.58,.26))));
                o.light = (.36 + .36*front + key*(.75+.70*pool)) * float3(1.08,1,.97)
                    + side * float3(.24,.34,.43);
                o.edge = pow(1-front,3) * (.55 + .65*pool);
                o.weave = float2(world.y, v.position.x + v.position.z);
                return o;
            }
            half4 Frag(Varyings i) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
                half3 c = SAMPLE_TEXTURE2D(_BaseMap,sampler_BaseMap,i.uv).rgb * _BaseColor.rgb;
                float fibers = sin(i.weave.x * 603) * sin(i.weave.y * 441);
                float detail = saturate(1 - fwidth(i.weave.x)*120);
                c *= 1 + .034 * _Fabric * detail * fibers;
                return half4(c * i.light + i.edge * half3(.056,.092,.105),1);
            }
            ENDHLSL
        }
    }
}
