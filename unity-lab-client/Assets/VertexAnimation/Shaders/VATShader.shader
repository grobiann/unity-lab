Shader "VAT/VertexAnimationShader"
{
    Properties
    {
        _MainTex ("Albedo", 2D) = "white" {}
        _Color ("Color", Color) = (1, 1, 1, 1)
        _VATTex ("VAT Position Texture", 2D) = "black" {}
        _BoundsMin ("Bounds Min", Vector) = (0, 0, 0, 0)
        _BoundsMax ("Bounds Max", Vector) = (1, 1, 1, 0)
        _TotalFrames ("Total Frames", Float) = 1
        _VertexCount ("Vertex Count", Float) = 1000
        _CurrentTime ("Current Time", Float) = 0
        _Smoothness ("Smoothness", Range(0,1)) = 0.5
        _Metallic ("Metallic", Range(0,1)) = 0.0
    }

    SubShader
    {
        Tags { "RenderType" = "Opaque" }
        LOD 200

        CGPROGRAM
        #pragma surface surf Standard fullforwardshadows vertex:vert
        #pragma target 3.0

        sampler2D _MainTex;
        sampler2D _VATTex;

        float4 _Color;
        float3 _BoundsMin;
        float3 _BoundsMax;
        float _TotalFrames;
        float _VertexCount;
        float _CurrentTime;
        float _Smoothness;
        float _Metallic;

        struct Input
        {
            float2 uv_MainTex;
            float3 worldNormal;
        };

        void vert(inout appdata_full v)
        {
            // 현재 프레임 계산
            float animationDuration = _TotalFrames / 30.0; // assuming 30 fps playback
            float normalizedTime = fmod(_CurrentTime, animationDuration) / animationDuration;
            float currentFrame = normalizedTime * (_TotalFrames - 1);

            float frameFloor = floor(currentFrame);
            float frameFraction = fract(currentFrame);

            // 버텍스 인덱스 계산 (버텍스 ID 사용)
            // 참고: Unity에서 SV_VertexID는 항상 사용 가능하지 않으므로,
            // 베이킹 시 vertex color나 uv2를 사용하여 인덱스를 전달해야 함
            // 여기서는 간단히 position.x를 프록시로 사용 (테스트용)
            float vertexIndex = fmod(v.vertex.x * 1000.0, _VertexCount);

            // VAT 텍스처에서 위치 샘플링
            // UV: (vertexIndex / vertexCount, frame / totalFrames)
            float texU = vertexIndex / _VertexCount;

            // 두 프레임 사이 보간
            float texV1 = frameFloor / _TotalFrames;
            float texV2 = min(frameFloor + 1.0, _TotalFrames - 1.0) / _TotalFrames;

            float4 posFrame1 = tex2Dlod(_VATTex, float4(texU, texV1, 0, 0));
            float4 posFrame2 = tex2Dlod(_VATTex, float4(texU, texV2, 0, 0));

            // 선형 보간
            float4 posInterp = lerp(posFrame1, posFrame2, frameFraction);

            // 정규화된 위치 [0, 1]을 원래 범위로 디코딩
            float3 decodedPos = posInterp.rgb * (_BoundsMax - _BoundsMin) + _BoundsMin;

            // 버텍스 위치 업데이트
            v.vertex.xyz = decodedPos;
        }

        void surf(Input IN, inout SurfaceOutputStandard o)
        {
            float4 mainTex = tex2D(_MainTex, IN.uv_MainTex);
            o.Albedo = mainTex.rgb * _Color.rgb;
            o.Metallic = _Metallic;
            o.Smoothness = _Smoothness;
            o.Alpha = _Color.a * mainTex.a;
        }

        ENDCG
    }

    FallBack "Standard"
}
