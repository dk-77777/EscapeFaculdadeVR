Shader "EscapeFaculdade/Ferro"
{
    Properties
    {
        _BaseColor ("Metal",Color)=(1,1,1,1)
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Geometry" }
        Pass
        {
            ZWrite On Cull Back
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_instancing
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            struct Attributes
            {
                float4 pos : POSITION;
                float2 uv : TEXCOORD0;
                half4 color : COLOR;
                float3 normal : NORMAL;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };
            struct Varyings
            {
                float4 pos : SV_POSITION;
                float2 uv : TEXCOORD0;
                half4 color : COLOR;
                UNITY_VERTEX_OUTPUT_STEREO
            };
            half4 _BaseColor;
            Varyings Vert(Attributes v)
            {
                Varyings o;
                UNITY_SETUP_INSTANCE_ID(v);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
                o.uv = v.uv;
                o.color = v.color;
                o.pos=TransformObjectToHClip(v.pos.xyz);
                float3 normal=TransformObjectToWorldNormal(v.normal);
                o.color.rgb*=.71+.55*dot(normal,normalize(float3(-.5,1,-.5)))+.19*normal.x;
                o.uv=v.pos.xy;
                return o;
            }
            half4 Frag(Varyings i) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
                float grain=frac(52.982*frac(dot(i.uv,float2(120.42,231.72))));
                return half4(i.color.rgb*_BaseColor.rgb*(.89+.20*grain)+.003,1);
            }
            ENDHLSL
        }
    }
}
