Shader "EscapeFaculdade/Baliza"
{
    Properties
    {
        _BaseColor ("LED",Color)=(1,.14,.02,1)
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent+68" }
        Pass
        {
            ZWrite Off Cull Off Blend One One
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
                o.uv=(v.uv-.5)*2;
                return o;
            }
            half4 Frag(Varyings i) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
                float r=length(i.uv);
                half shine=saturate(1-r);
                float glow=shine*shine*.63+.96*exp2(-r*13);
                return half4(_BaseColor.rgb*glow*(.88+.12*sin(_Time.y*2.15)),1);
            }
            ENDHLSL
        }
    }
}
