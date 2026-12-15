Shader "EscapeFaculdade/Penumbra"
{
    Properties
    {
        _Darkness ("Darkness", Range(0,1)) = 0
        _Beacon ("Switch direction and strength", Vector) = (0,0,1,0)
        _Night ("Night, danger and heartbeat", Vector) = (0,0,0,0)
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent+100" }
        Pass
        {
            // One transparent pass for blackout and the head-mounted flashlight.
            // URP renderers can select just one LightMode for a transparent draw.
            Tags { "LightMode"="SRPDefaultUnlit" }
            Cull Front
            ZWrite Off
            ZTest Always
            Blend SrcAlpha OneMinusSrcAlpha
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_instancing
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"
            CBUFFER_START(UnityPerMaterial)
                float4 _Night;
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
                float alignment = saturate(dot(ray, -UNITY_MATRIX_V[2].xyz));
                float halo = smoothstep(.79, .977, alignment);
                float core = smoothstep(.924, .994, alignment);
                float depth = SampleSceneDepth(GetNormalizedScreenSpaceUV(input.positionCS));
                float meters = LinearEyeDepth(depth, _ZBufferParams) / max(.4, alignment);
                // Missing XR depth must still yield a cone, never a fully lit hallway.
                if (depth <= 0 || depth >= 1) meters = 3.2;
                float range = rcp(1 + .047 * meters * meters) * (1 - smoothstep(6, 11, meters));
                float lamp = (.24 * halo + .76 * core) * range * _Night.z;
                float light = saturate(.006 + lamp);
                float open = 1 - _Darkness * (1 - .85 * pool);
                float transmission = open * lerp(1, light, _Night.x);
                half3 shadows = half3(.0006,.0011,.0021);
                shadows += half3(.018,.0008,.0003) * _Night.y * (1 - core);
                return half4(shadows + half3(.22,.085,.012) * pool, 1 - transmission);
            }
            ENDHLSL
        }
    }
}
