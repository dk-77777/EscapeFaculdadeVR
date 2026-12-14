Shader "EscapeFaculdade/Passagem"
{
    Properties
    {
        _BaseColor ("Marker",Color)=(.36,.95,.9,1)
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent+145" }
        Pass
        {
            ZWrite Off Cull Back Blend SrcAlpha OneMinusSrcAlpha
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
                o.uv=v.pos.xz*2;
                o.color.a=v.normal.y;
                return o;
            }
            half4 Frag(Varyings i) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
                clip(i.color.a-.1);
                float r=length(i.uv);
                float pulse=frac(_Time.y*.66);
                float inner=1-smoothstep(.025,.09,abs(r-.68));
                float wave=(1-pulse)*(1-smoothstep(.015,.07,abs(r-.68-pulse*.3)));
                float chevron=step(abs(i.uv.x),.36)*(1-smoothstep(.03,.10,abs(i.uv.y+.64*abs(i.uv.x)-.17)));
                return half4(_BaseColor.rgb,saturate(.10*(1-r)+.89*inner+.75*wave+.88*chevron));
            }
            ENDHLSL
        }
    }
}
