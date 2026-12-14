Shader "EscapeFaculdade/Penumbra"
{
    Properties
    {
        _Darkness ("Darkness", Range(0,1)) = 0
        _Beacon ("Switch direction and strength", Vector) = (0,0,1,0)
        _Night ("Night, danger and heartbeat", Vector) = (0,0,0,0)
        _LowPrecision ("LDR fallback", Float) = 0
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent+100" }
        Pass
        {
            Cull Front ZWrite Off ZTest Always
            Blend DstColor Zero
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_instancing
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"
            float4 _Night;
            float _LowPrecision;
            struct InData { float4 pos : POSITION; UNITY_VERTEX_INPUT_INSTANCE_ID };
            struct OutData
            {
                float4 pos : SV_POSITION;
                float3 view : TEXCOORD0;
                UNITY_VERTEX_OUTPUT_STEREO
            };
            OutData Vert(InData v)
            {
                OutData o;
                UNITY_SETUP_INSTANCE_ID(v);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
                float3 world = TransformObjectToWorld(v.pos.xyz);
                o.pos = TransformWorldToHClip(world);
                o.view = TransformWorldToView(world);
                return o;
            }
            half4 Frag(OutData i) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
                float2 uv = i.pos.xy / _ScaledScreenParams.xy;
                float depth = SampleSceneDepth(uv);
                #if !UNITY_REVERSED_Z
                    depth = lerp(UNITY_NEAR_CLIP_VALUE,1,depth);
                #endif
                float3 p = ComputeWorldSpacePosition(uv,depth,UNITY_MATRIX_I_VP);
                float3 delta = p - GetCameraPositionWS();
                half beam = smoothstep(.78,1,-normalize(i.view).z);
                half reach = rcp(1+.058*dot(delta,delta));
                // Alternate pools of fluorescent light and shade down the corridor.
                float cell = frac((p.z-1.5)*.2+.5)-.5;
                half strip = saturate(1-5*abs(cell));
                half falloff = .13+.87*smoothstep(.0,2.96,p.y);
                half ambient = strip*strip*falloff;
                half light = (.045+.87*beam*beam)*reach + .34*ambient;
                float3 cool = float3(.032,.052,.069) + float3(.51,.82,.93)*light;
                half3 alarm = half3(.21,.021,.012) + half3(.85,.50,.44)*light;
                half3 grade = lerp(cool,alarm,_Night.y) * _Night.z;
                // Red spill anchored at the two end doors, independent of the view.
                float3 door = float3(p.x,p.y-2.45,min(abs(p.z-3.1),abs(p.z-29.85)));
                half glow = exp2(-3.6*dot(door,door));
                grade += half3(1,.043,.01)*glow;
                // Small warm pool under the office lamp, using the existing depth pass.
                float3 desk = (p - float3(-5.96,.775,22.04)) * float3(2.6,6,3.4);
                half pool = saturate(1 - dot(desk,desk));
                grade += half3(.92,.46,.115) * pool * pool;
                // Keep a neutral shadow floor on low precision GLES devices.
                // Anchored to pixels, never animated or seeded by eye index.
                float grain = frac(52.982 * frac(dot(i.pos.xy,float2(.06711056,.00583715)))) - .5;
                float floorLift = _LowPrecision * .056;
                float3 shaded = grade + floorLift + grain * (.006 + .036 * _LowPrecision);
                return half4(lerp(float3(1,1,1),max(shaded,.005),_Night.x),1);
            }
            ENDHLSL
        }
        Pass
        {
            Tags { "LightMode"="UniversalForward" }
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
