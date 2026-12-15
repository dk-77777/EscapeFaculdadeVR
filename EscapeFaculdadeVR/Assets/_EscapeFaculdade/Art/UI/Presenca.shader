Shader "EscapeFaculdade/Presenca"
{
    Properties
    {
        _BaseMap ("Retrato", 2D) = "white" {}
        _BaseColor ("Luz", Color) = (1,1,1,1)
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent+200" }
        Pass
        {
            Blend SrcAlpha OneMinusSrcAlpha
            Cull Back ZWrite Off
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_instancing
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            TEXTURE2D(_BaseMap);
            SAMPLER(sampler_BaseMap);
            half4 _BaseColor;
            float4 _Signal;
            struct Attributes
            {
                float4 pos : POSITION;
                float2 uv : TEXCOORD0;
                float3 normal : NORMAL;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };
            struct Varyings
            {
                float4 pos : SV_POSITION;
                float2 uv : TEXCOORD0;
                float light : TEXCOORD1;
                UNITY_VERTEX_OUTPUT_STEREO
            };
            Varyings Vert(Attributes v)
            {
                Varyings o;
                UNITY_SETUP_INSTANCE_ID(v);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
                o.uv = v.uv;
                float chest = saturate(1 - abs(v.uv.y - .68) * 5);
                float breath = sin(_Signal.x * 1.65) * chest;
                v.pos.y += .0028 * breath;
                v.pos.z -= .008 * breath;
                o.pos = TransformObjectToHClip(v.pos.xyz);
                float3 n = TransformObjectToWorldNormal(v.normal);
                o.light = .74 + .39 * dot(n, normalize(float3(-.74,.50,-.45)));
                return o;
            }
            half4 Frag(Varyings i) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
                half4 art = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, i.uv);
                float light = i.light * lerp(.16,1.08,smoothstep(.04,.78,i.uv.y));
                float bars = .55 + .45 * sin(i.uv.y * 190 + _Signal.x * 24);
                light *= 1 + _Signal.z * (.034 * sin(_Signal.x*2.1) - _Signal.y*.43*bars);
                return half4(art.rgb * _BaseColor.rgb * light, art.a * smoothstep(.01,.15,i.uv.y) * (1-_Signal.y));
            }
            ENDHLSL
        }
    }
}
