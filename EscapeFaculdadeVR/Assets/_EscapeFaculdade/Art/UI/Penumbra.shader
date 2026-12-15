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
                // Fixed lens aberration in head space, with no frame or eye noise.
                float2 dir = mul((float3x3)UNITY_MATRIX_V, ray).xy;
                alignment += (.0025 * sin(dir.x*24 + dir.y*11) + .003 * sin(dir.y*26 - dir.x*9)) * (1 - smoothstep(.965,1,alignment));
                float halo = smoothstep(.79, .977, alignment);
                float core = smoothstep(.924, .994, alignment);
                float depth = SampleSceneDepth(GetNormalizedScreenSpaceUV(input.positionCS));
                float meters = LinearEyeDepth(depth, _ZBufferParams) / max(.4, alignment);
                // Missing XR depth must still yield a cone, never a fully lit hallway.
                if (depth <= 0 || depth >= 1) meters = 3.2;
                float range = rcp(1 + .047 * meters * meters) * (1 - smoothstep(6, 11, meters));
                float lamp = (.24 * halo + .76 * core) * range * _Night.z;
                float bloom = .025 * halo * smoothstep(2,4,meters) * (1 - smoothstep(4,7,meters));
                float light = saturate(.006 + lamp + bloom);
                float open = 1 - _Darkness * (1 - .85 * pool);
                float transmission = open * lerp(1, light, _Night.x);
                // Project the slats onto the two inside windows, in world coordinates.
                if (_Night.w > .5 && meters < 7)
                {
                    float3 surface = GetCameraPositionWS() + ray * meters;
                    float win = step(abs(abs(surface.x) - 1.50), .045) * step(abs(surface.y-1.87),.75)
                        * max(step(abs(surface.z-12),1.35)*step(0,surface.x),step(abs(surface.z-6.8),1.35)*step(surface.x,0));
                    float blind = smoothstep(-.65,.65,sin(surface.y*46+surface.z*1.3));
                    transmission *= 1 - .23*win*blind;
                    float3 cell = ray * 62;
                    float grain = frac(dot(floor(cell),float3(.3271,.7821,.4331)));
                    float3 delta = frac(cell) - .5;
                    float dust = step(.98,grain)*saturate(1-dot(delta,delta)*17);
                    transmission += .035*win;
                    transmission += .09*dust*halo;
                }
                half3 shadows = half3(.0006,.0011,.0021);
                shadows += half3(.018,.0008,.0003) * _Night.y * (1 - core);
                return half4(shadows + half3(.22,.085,.012) * pool, 1 - transmission);
            }
            ENDHLSL
        }
    }
}
