Shader "EscapeFaculdade/Penumbra"
{
    Properties
    {
        _Darkness ("Darkness", Range(0,1)) = 0
        _Beacon ("Switch direction and strength", Vector) = (0,0,1,0)
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent+100" }
        Pass
        {
            Cull Front
            ZWrite Off
            ZTest Always
            Blend SrcAlpha OneMinusSrcAlpha
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_instancing
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            CBUFFER_START(UnityPerMaterial)
                float _Darkness;
                float4 _Beacon;
            CBUFFER_END
            struct Attributes
            {
                float4 positionOS : POSITION;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };
            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 world : TEXCOORD0;
                UNITY_VERTEX_OUTPUT_STEREO
            };
            Varyings Vert(Attributes input)
            {
                Varyings output;
                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);
                output.world = TransformObjectToWorld(input.positionOS.xyz);
                output.positionCS = TransformWorldToHClip(output.world);
                return output;
            }
            half4 Frag(Varyings input) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);
                float3 ray = normalize(input.world - GetCameraPositionWS());
                float3 target = normalize(_Beacon.xyz - GetCameraPositionWS());
                float d = max(0, 1 - dot(ray, target));
                float pool = exp2(-d * 750) * _Beacon.w;
                float alpha = _Darkness * (1 - .85 * pool);
                return half4(half3(.001, .004, .009) + half3(.18, .058, .005) * pool, alpha);
            }
            ENDHLSL
        }
    }
}
