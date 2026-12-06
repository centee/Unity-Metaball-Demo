
Shader "Custom/MetaballShader"
{
    SubShader
    {
        Tags
        {
            "RenderType"="Opaque"
            "Queue"="Geometry"
        }

        Pass
        {
            Cull Back
            ZWrite On
            ZTest LEqual

            CGPROGRAM

            #pragma target 3.0
            #pragma vertex vert
            #pragma fragment frag

            #include "UnityCG.cginc"

            #define MAX_BALLS 32

            float4 _Balls[MAX_BALLS];
            int _BallCount;

            struct appdata
            {
                float4 vertex : POSITION;
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
                float3 localPos : TEXCOORD0;
                float3 worldPos : TEXCOORD1;
            };

            // 顶点着色器
            v2f vert(appdata v)
            {
                v2f o;

                o.pos = UnityObjectToClipPos(v.vertex);

                o.localPos = v.vertex.xyz;

                o.worldPos = mul(
                    unity_ObjectToWorld,
                    v.vertex
                ).xyz;

                return o;
            }

            // 计算元球场函数
            float GetField(float3 p)
            {
                float field = 0.0;

                for (int i = 0; i < _BallCount; i++)
                {
                    float3 diff = p - _Balls[i].xyz;

                    float d2 = dot(diff, diff);

                    float radius = _Balls[i].w;

                    field += (radius * radius) /
                             max(d2, 0.00001);
                }

                return field;
            }

            // 计算元球表面法线
            float3 GetNormal(float3 p)
            {
                float e = 0.002;

                float3 n;

                n.x = GetField(p + float3(e,0,0))
                    - GetField(p - float3(e,0,0));

                n.y = GetField(p + float3(0,e,0))
                    - GetField(p - float3(0,e,0));

                n.z = GetField(p + float3(0,0,e))
                    - GetField(p - float3(0,0,e));

                return normalize(-n);
            }

            // 像素着色器
            fixed4 frag(v2f i) : SV_Target
            {
                // 计算射线方向
                float3 rayWorld = normalize(
                    i.worldPos - _WorldSpaceCameraPos
                );

                float3 rayDir = normalize(
                    mul(
                        (float3x3)unity_WorldToObject,
                        rayWorld
                    )
                );

                float3 p = i.localPos;

                bool hit = false;

                // 射线步进寻找元球表面
                for (int stepIndex = 0;
                     stepIndex < 240;
                     stepIndex++)
                {
                    float field = GetField(p);

                    if (field >= 1.0)
                    {
                        hit = true;
                        break;
                    }

                    p += rayDir * 0.008;
                }

                // 没有命中元球则不显示
                if (!hit)
                {
                    discard;
                }

                // 计算法线和光照
                float3 normal = GetNormal(p);

                float3 lightDir = normalize(
                    float3(-0.4, 0.7, -0.6)
                );

                float lighting = 0.3 +
                    0.7 * saturate(
                        dot(normal, lightDir)
                    );

                // 计算蓝色网格
                float3 grid = abs(
                    frac(p * 80.0) - 0.5
                );

                float gridLine = 1.0 - step(
                    0.045,
                    min(
                        grid.x,
                        min(grid.y, grid.z)
                    )
                );

                // 蓝色主体和深蓝色网格线
                float3 baseColor = float3(
                    0.0, 0.15, 1.0
                );

                float3 lineColor = float3(
                    0.0, 0.0, 0.35
                );

                float3 color = lerp(
                    baseColor,
                    lineColor,
                    gridLine
                );

                return fixed4(
                    color * lighting,
                    1.0
                );
            }

            ENDCG
        }
    }

    FallBack Off
}
