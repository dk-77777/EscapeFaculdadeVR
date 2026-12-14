Shader "EscapeFaculdade/Foco"
{
    Properties
    {
        _InnerDiameter ("Inner",Float)=0
        _OuterDiameter ("Outer",Float)=0.01
        _DistanceInMeters ("Depth",Float)=1
        _Progress ("Progress",Range(0,1))=0
        _Color ("Color",Color)=(1,1,1,1)
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Overlay+50" }
        Pass
        {
            Cull Off ZWrite Off ZTest Always Blend SrcAlpha OneMinusSrcAlpha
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
            float _DistanceInMeters, _Progress, _InnerDiameter, _OuterDiameter;
            half4 _Color;
            Varyings Vert(Attributes v)
            {
                Varyings o;
                UNITY_SETUP_INSTANCE_ID(v);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
                o.uv = v.uv;
                o.color = v.color;
                float radius = _Progress > 0 ? .020 * _DistanceInMeters : _OuterDiameter;
                o.uv = v.pos.xy * (1 - v.pos.z);
                o.pos = TransformObjectToHClip(float3(o.uv * radius,_DistanceInMeters));
                return o;
            }
            half4 Frag(Varyings i) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
                float r = length(i.uv);
                if (_Progress <= 0)
                {
                    clip(r - _InnerDiameter / max(.0001,_OuterDiameter));
                    return _Color;
                }
                float turn = frac(atan2(i.uv.x, i.uv.y) * .15915494 + 1);
                if (r < .15) return half4(1,1,1,.94);
                clip(r - .70);
                if (abs(r-.845) > .109) return half4(.002,.004,.007,.76);
                return turn <= _Progress ? half4(.45,1,.9,1) : half4(.055,.12,.15,.75);
            }
            ENDHLSL
        }
    }
}
