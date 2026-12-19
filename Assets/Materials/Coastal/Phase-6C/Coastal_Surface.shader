Shader "ReTropica/Coastal Surface"
{
    Properties
    {
        _BaseColor("Near color", Color) = (0.24, 0.59, 0.52, 1)
        _DeepColor("Far color", Color) = (0.10, 0.30, 0.34, 1)
        _FoamColor("Foam", Color) = (0.76, 0.88, 0.73, 1)
        _DepthBias("Depth without vertex mask", Range(0, 1)) = 0.38
        _VertexBlend("Use vertex depth", Range(0, 1)) = 1
        _WaveStrength("Wave strength", Range(0, 1)) = 0.35
        _FlowSpeed("Flow speed", Range(0, 3)) = 0.55
        _ShoreFoam("Foam strength", Range(0, 1)) = 0.45
        _SurfaceShade("Shadow influence", Range(0, 1)) = 0.32
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" "Queue"="Geometry" }
        Pass
        {
            Name "CoastalForward"
            Tags { "LightMode"="UniversalForward" }
            Cull Back
            ZWrite On
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_instancing
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile_fragment _ _SHADOWS_SOFT
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            CBUFFER_START(UnityPerMaterial)
                half4 _BaseColor;
                half4 _DeepColor;
                half4 _FoamColor;
                half _DepthBias;
                half _VertexBlend;
                half _WaveStrength;
                half _FlowSpeed;
                half _ShoreFoam;
                half _SurfaceShade;
            CBUFFER_END
            struct Attributes
            {
                float4 positionOS : POSITION;
                half4 color : COLOR;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };
            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                half2 depthAndFoam : TEXCOORD1;
                float4 shadowCoord : TEXCOORD2;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };
            Varyings Vert(Attributes input)
            {
                Varyings output;
                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_TRANSFER_INSTANCE_ID(input, output);
                VertexPositionInputs pos = GetVertexPositionInputs(input.positionOS.xyz);
                output.positionCS = pos.positionCS;
                output.positionWS = pos.positionWS;
                output.depthAndFoam = input.color.rg;
                output.shadowCoord = GetShadowCoord(pos);
                return output;
            }
            half4 Frag(Varyings input) : SV_Target
            {
                UNITY_SETUP_INSTANCE_ID(input);
                float2 p = input.positionWS.xz;
                float drift = _Time.y * _FlowSpeed;
                half crest = sin(p.x * 1.23 + p.y * .54 + drift + sin(p.y * .88 - drift * .47) * 1.47);
                half crossWave = sin(p.x * .42 - p.y * 1.98 - drift * .68 + sin(p.x * .71) * 1.23);
                half wave = crest * crossWave;
                half depth = saturate(lerp(_DepthBias, input.depthAndFoam.x, _VertexBlend) + wave * .022);
                half3 color = lerp(_BaseColor.rgb, _DeepColor.rgb, depth);
                half ripple = smoothstep(.48, .96, wave) * .14;
                color *= 1 + _WaveStrength * (wave * .072 + ripple);
                half foam = input.depthAndFoam.y * _VertexBlend * smoothstep(.01, .66, crest + crossWave * .28) * _ShoreFoam;
                color = lerp(color, _FoamColor.rgb, saturate(foam));
                Light sun = GetMainLight(input.shadowCoord);
                color *= lerp(1, .56 + .44 * sun.shadowAttenuation, _SurfaceShade);
                return half4(color, 1);
            }
            ENDHLSL
        }
    }
}
