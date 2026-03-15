Shader "Custom/SonarObject"
{
    Properties
    {
        _EdgeColor ("Edge Color", Color) = (0.0, 1.0, 1.0, 1.0)
        _FillColor ("Fill Color", Color) = (0.0, 0.25, 0.35, 1.0)
        _EdgeStrength ("Edge Strength", Range(0.0, 8.0)) = 2.0
    }

    SubShader
    {
        Tags
        {
            "RenderType" = "Opaque"
            "Queue" = "Geometry"
            "RenderPipeline" = "UniversalPipeline"
        }

        Pass
        {
            Name "UniversalForward"
            Tags { "LightMode" = "UniversalForward" }

            ZWrite On
            Cull Back

            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex vert
            #pragma fragment frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            #define SONAR_MAX_PULSES 8

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                float3 normalWS : TEXCOORD1;
            };

            CBUFFER_START(UnityPerMaterial)
                float4 _EdgeColor;
                float4 _FillColor;
                float _EdgeStrength;
            CBUFFER_END

            float4 _SonarOrigins[SONAR_MAX_PULSES];
            float _SonarStartTimes[SONAR_MAX_PULSES];
            float4 _SonarParams[SONAR_MAX_PULSES]; // x = speed, y = thickness, z = maxRadius, w = fadePower
            int _SonarCount;

            Varyings vert(Attributes IN)
            {
                Varyings OUT;
                VertexPositionInputs vertexInput = GetVertexPositionInputs(IN.positionOS.xyz);
                OUT.positionCS = vertexInput.positionCS;
                OUT.positionWS = vertexInput.positionWS;
                OUT.normalWS = TransformObjectToWorldNormal(IN.normalOS);
                return OUT;
            }

            half4 frag(Varyings IN) : SV_Target
            {
                float3 normalWS = normalize(IN.normalWS);
                float3 viewDirWS = normalize(GetWorldSpaceViewDir(IN.positionWS));

                float reveal = 0.0;
                int pulseCount = clamp(_SonarCount, 0, SONAR_MAX_PULSES);

                UNITY_LOOP
                for (int i = 0; i < SONAR_MAX_PULSES; i++)
                {
                    if (i >= pulseCount)
                    {
                        break;
                    }

                    float startTime = _SonarStartTimes[i];
                    float age = _Time.y - startTime;
                    if (age <= 0.0)
                    {
                        continue;
                    }

                    float speed = _SonarParams[i].x;
                    float thickness = max(_SonarParams[i].y, 1e-4);
                    float maxRadius = _SonarParams[i].z;
                    float fadePower = max(_SonarParams[i].w, 1e-4);

                    float radius = age * speed;
                    if (radius < 0.0 || radius > maxRadius)
                    {
                        continue;
                    }

                    float distanceToOrigin = length(IN.positionWS - _SonarOrigins[i].xyz);
                    float ringDelta = abs(distanceToOrigin - radius);

                    float edgeSoftness = max(thickness * 0.5, 1e-4);
                    float inner = max(0.0, thickness - edgeSoftness);
                    float outer = thickness + edgeSoftness;
                    float pulseMask = 1.0 - smoothstep(inner, outer, ringDelta);

                    float life01 = saturate(1.0 - (radius / max(maxRadius, 1e-4)));
                    float fade = pow(life01, fadePower);
                    pulseMask *= fade;

                    reveal = max(reveal, pulseMask);
                }

                float silhouette = saturate(1.0 - dot(normalWS, viewDirWS));
                float edge = saturate(pow(silhouette, _EdgeStrength));

                float3 color = 0.0.xxx;
                color += _EdgeColor.rgb * reveal * edge;
                color += _FillColor.rgb * reveal * 0.1;

                return half4(color, 1.0);
            }
            ENDHLSL
        }
    }
}
