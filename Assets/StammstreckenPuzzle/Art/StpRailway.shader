Shader "Stammstrecke/Railway"
{
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" }
        Pass
        {
            Tags { "LightMode"="UniversalForward" }
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_instancing
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
            #pragma multi_compile_fragment _ _SHADOWS_SOFT
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            struct Input
            {
                float4 position : POSITION;
                float3 normal : NORMAL;
                half4 color : COLOR;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };
            struct Varyings
            {
                float4 position : SV_POSITION;
                half3 ambient : COLOR0;
                half3 sunlight : TEXCOORD0;
                #if defined(REQUIRES_VERTEX_SHADOW_COORD_INTERPOLATOR)
                    float4 shadowCoord : TEXCOORD1;
                #elif defined(MAIN_LIGHT_CALCULATE_SHADOWS)
                    float3 world : TEXCOORD1;
                #endif
            };
            Varyings Vert(Input v)
            {
                UNITY_SETUP_INSTANCE_ID(v);
                Varyings o;
                float3 world = TransformObjectToWorld(v.position.xyz);
                o.position = TransformWorldToHClip(world);
                half3 normal = TransformObjectToWorldNormal(v.normal);
                Light sun = GetMainLight();
                half diffuse = smoothstep(-0.25h, 0.8h, dot(normal, sun.direction));
                half edge = 1.0h - saturate(dot(normal, GetWorldSpaceNormalizeViewDir(world)));
                o.ambient = v.color.rgb * 0.47h + edge * edge * edge * 0.065h;
                o.sunlight = v.color.rgb * (0.6h * diffuse) * sun.color;
                #if defined(REQUIRES_VERTEX_SHADOW_COORD_INTERPOLATOR)
                    o.shadowCoord = TransformWorldToShadowCoord(world);
                #elif defined(MAIN_LIGHT_CALCULATE_SHADOWS)
                    o.world = world;
                #endif
                return o;
            }
            half4 Frag(Varyings i) : SV_Target
            {
                half shadow = 1.0h;
                #if defined(REQUIRES_VERTEX_SHADOW_COORD_INTERPOLATOR)
                    shadow = MainLightRealtimeShadow(i.shadowCoord);
                #elif defined(MAIN_LIGHT_CALCULATE_SHADOWS)
                    shadow = MainLightRealtimeShadow(TransformWorldToShadowCoord(i.world));
                #endif
                return half4(i.ambient + i.sunlight * shadow, 1);
            }
            ENDHLSL
        }
        UsePass "Universal Render Pipeline/Lit/ShadowCaster"
    }
}
