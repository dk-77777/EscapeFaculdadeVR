Shader "EscapeFaculdade/MeiaNoite"
{
    Properties
    {
        _Art ("Campus", 2D)="black" {}
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent+310" }
        Pass
        {
            Cull Off ZTest Always ZWrite Off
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
            TEXTURE2D(_Art); SAMPLER(sampler_Art);
            Varyings Vert(Attributes v)
            {
                Varyings o;
                UNITY_SETUP_INSTANCE_ID(v);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
                o.uv = v.uv;
                o.color = v.color;
                o.pos=TransformObjectToHClip(v.pos.xyz);
                return o;
            }
            half4 Frag(Varyings i) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
                float2 uv=i.uv;
                half3 art=SAMPLE_TEXTURE2D(_Art,sampler_Art,uv).rgb;
                float2 edge=min(uv,1-uv);
                float window=smoothstep(0,.085,min(edge.x,edge.y));
                float2 p=uv*float2(30,18);
                p.y+=_Time.y*.118;
                float2 cell=floor(p);
                float h=frac(52.982*frac(dot(cell,float2(.372,.726))));
                float2 drift=frac(p)-.5+float2(sin(_Time.y*.4+h*36)*.31,(h-.5)*.82);
                float dust=max(0,1-length(drift)*42)*h*h;
                float d=length((uv-float2(.928,.823))*float2(1.778,1));
                art.r+=.086*exp2(-d*18)*(.5+.5*sin(_Time.y*2.1));
                return half4(window*(art+dust*half3(.21,.30,.31)),1);
            }
            ENDHLSL
        }
    }
}
