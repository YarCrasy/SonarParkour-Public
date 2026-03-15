Shader "Custom/UI_SonarReveal"
{
    Properties
    {
        _BaseMap ("Texture", 2D) = "white" {}
        _Color ("Color", Color) = (0,0,0,1)
        _Thickness ("Thickness", Float) = 0.02
        _MaxRadius ("Max Radius", Float) = 1.5
        _RectSize ("Rect Size", Vector) = (1,1,0,0)
    }

    SubShader
    {
        Tags
        {
            "Queue"="Transparent"
            "RenderType"="Transparent"
            "RenderPipeline"="UniversalPipeline"
        }

        Pass
        {
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            Cull Off

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            #define MAX_WAVES 8

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
                float2 uv : TEXCOORD0;
            };

            TEXTURE2D(_BaseMap);
            SAMPLER(sampler_BaseMap);

            float4 _BaseMap_ST;
            float4 _Color;
            float _Thickness;
            float _MaxRadius;
            float4 _RectSize;

            float4 _Centers[MAX_WAVES];
            float4 _Radii[MAX_WAVES];

            Varyings vert (Attributes IN)
            {
                Varyings OUT;
                OUT.positionHCS = TransformObjectToHClip(IN.positionOS.xyz);
                OUT.uv = TRANSFORM_TEX(IN.uv,_BaseMap);
                return OUT;
            }

            float RingMask(float dist,float radius,float thickness)
            {
                if(radius<=0.0001) return 0;

                float ring = abs(dist-radius);
                return smoothstep(thickness,0.0,ring);
            }

            half4 frag (Varyings IN) : SV_Target
            {
                float4 texColor = SAMPLE_TEXTURE2D(_BaseMap,sampler_BaseMap,IN.uv);

                float2 uv = IN.uv;

                float aspect = _RectSize.x/_RectSize.y;

                float combinedMask = 0;

                for(int i=0;i<MAX_WAVES;i++)
                {
                    float2 center = _Centers[i].xy;

                    float2 delta = uv-center;
                    delta.x *= aspect;

                    float dist = length(delta);

                    float radius = _Radii[i].x;

                    float thickness = _Thickness*(1-saturate(radius/_MaxRadius));

                    float mask = RingMask(dist,radius,thickness);

                    combinedMask = max(combinedMask,mask);
                }

                float alpha = 1-combinedMask;

                return float4(_Color.rgb,alpha*_Color.a)*texColor;
            }

            ENDHLSL
        }
    }
}