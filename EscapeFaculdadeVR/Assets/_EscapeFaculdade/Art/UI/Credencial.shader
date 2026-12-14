Shader "EscapeFaculdade/Credencial"
{
    Properties
    {
        _BaseColor ("PVC", Color) = (1,1,1,1)
        _Pulse ("Reflexo", Float) = 0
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
            CBUFFER_START(UnityPerMaterial)
                half4 _BaseColor;
                half _Pulse;
            CBUFFER_END
            struct Input { float4 p:POSITION; float3 n:NORMAL; UNITY_VERTEX_INPUT_INSTANCE_ID };
            struct Output { float4 p:SV_POSITION; half3 c:TEXCOORD0; UNITY_VERTEX_OUTPUT_STEREO };
            Output Vert(Input v)
            {
                Output o;
                UNITY_SETUP_INSTANCE_ID(v);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
                o.p=TransformObjectToHClip(v.p.xyz);
                float3 n=TransformObjectToWorldNormal(v.n);
                float light=.72+.42*saturate(n.y-n.z);
                o.c=_BaseColor.rgb*(light+_Pulse*(.52+.32*sin(_Time.y*3.4)));
                return o;
            }
            half4 Frag(Output i):SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
                return half4(i.c,1);
            }
            ENDHLSL
        }
    }
}
