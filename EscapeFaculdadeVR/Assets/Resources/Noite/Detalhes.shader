Shader "EscapeFaculdade/Detalhes"
{
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" }
        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            struct A { float4 p:POSITION; float3 n:NORMAL; half4 c:COLOR; UNITY_VERTEX_INPUT_INSTANCE_ID };
            struct V { float4 p:SV_POSITION; half3 c:COLOR; UNITY_VERTEX_OUTPUT_STEREO };
            V vert(A a)
            {
                V o;
                UNITY_SETUP_INSTANCE_ID(a);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
                o.p=TransformObjectToHClip(a.p.xyz);
                float3 n=TransformObjectToWorldNormal(a.n);
                o.c=a.c.rgb*(.29+.36*saturate(dot(n,normalize(float3(.3,1,-.56))))+.1*n.y);
                return o;
            }
            half4 frag(V i):SV_Target { return half4(i.c,1); }
            ENDHLSL
        }
    }
}