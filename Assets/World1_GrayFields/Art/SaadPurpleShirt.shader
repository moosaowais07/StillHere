Shader "Gray Fields/Saad Purple Shirt"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
    }

    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" "Queue" = "Transparent" "RenderType" = "Transparent" }
        Pass
        {
            Tags { "LightMode" = "SRPDefaultUnlit" }
            Blend SrcAlpha OneMinusSrcAlpha, One OneMinusSrcAlpha
            Cull Off
            ZWrite Off

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_instancing
            #include "Packages/com.unity.render-pipelines.universal/Shaders/2D/Include/Core2D.hlsl"
            #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Color.hlsl"

            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);

            struct Attributes
            {
                COMMON_2D_INPUTS
                half4 color : COLOR;
            };

            struct Varyings
            {
                COMMON_2D_OUTPUTS
                half4 color : COLOR;
            };

            Varyings Vert(Attributes input)
            {
                Varyings output = (Varyings)0;
                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);
                SetUpSpriteInstanceProperties();
                output.positionCS = TransformObjectToHClip(UnityFlipSprite(input.positionOS, unity_SpriteProps.xy));
                output.uv = input.uv;
                output.color = input.color * unity_SpriteColor;
                return output;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                half4 pixel = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, input.uv);
                half3 source = pixel.rgb;
                #ifndef UNITY_COLORSPACE_GAMMA
                    source = LinearToSRGB(source);
                #endif

                // The two green palette entries on Saad's frames are the shirt's shadow and highlight.
                if (source.g - max(source.r, source.b) > 0.18h)
                {
                    half shade = saturate((source.g - 152.0h / 255.0h) / (45.0h / 255.0h));
                    half3 purple = lerp(half3(0.52h, 0.26h, 0.76h), half3(0.75h, 0.46h, 0.97h), shade);
                    #ifndef UNITY_COLORSPACE_GAMMA
                        purple = SRGBToLinear(purple);
                    #endif
                    pixel.rgb = purple;
                }
                return pixel * input.color;
            }
            ENDHLSL
        }
    }
}
