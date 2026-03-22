// Upgrade NOTE: upgraded instancing buffer 'Props' to new syntax.

Shader "Custom/VATShader" {
	Properties {
		_Color ("Color", Color) = (1,1,1,1)
		[HDR]_Emission ("Emission", Color) = (0,0,0,0)
		_MainTex ("Albedo", 2D) = "white" {}
		_Normal ("Normal", 2D) = "bump" {}
		_MetallicSmooth ("Metallic (RGB) Smooth (A)", 2D) = "white" {}
		_AO ("AO", 2D) = "white" {}
		[HDR]_EdgeColor1 ("Edge Color", Color) = (1,1,1,1)
		_Noise ("Noise", 2D) = "white" {}
		[Toggle] _Use_Gradient ("Use Gradient?", Float) = 1
		_Gradient ("Gradient", 2D) = "white" {}
		_Glossiness ("Smoothness", Range(0,1)) = 0.5
		_Metallic ("Metallic", Range(0,1)) = 0.0
		[PerRendererData]_Cutoff ("Cutoff", Range(0,1)) = 0.0
		_EdgeSize ("EdgeSize", Range(0,1)) = 0.2
		_NoiseStrength ("Noise Strength", Range(0,1)) = 0.4
		_DisplaceAmount ("Displace Amount", Range(0,1)) = 0.4

		[Header(VAT Animation)]
		[Toggle] _UseVAT ("Use VAT Animation", Float) = 0
		_VATTex ("VAT Position Texture", 2D) = "black" {}
		_BoundsMin ("Bounds Min", Vector) = (0, 0, 0, 0)
		_BoundsMax ("Bounds Max", Vector) = (1, 1, 1, 0)
		_TotalFrames ("Total Frames", Float) = 1
		_VertexCount ("Vertex Count", Float) = 1000
		_CurrentTime ("Current Time", Float) = 0
		_AnimationDuration ("Animation Duration", Float) = 1.0
		_TextureHeight ("Texture Height", Float) = 1024
		_TextureWidth ("Texture Width", Float) = 1024
	}
	SubShader {
		Tags { "Queue"="AlphaTest" "RenderType"="TransparentCutout" "IgnoreProjector"="True" }
		Cull Off

		LOD 200

		CGPROGRAM

		// Physically based Standard lighting model, and enable shadows on all light types
		#pragma surface surf Standard fullforwardshadows vertex:vert addshadow

		// Use shader model 3.0 target, to get nicer looking lighting
		#pragma target 3.0
		#pragma multi_compile __ _USE_GRADIENT_ON

		sampler2D _MainTex;
		sampler2D _Noise;
		sampler2D _Gradient;
		sampler2D _Normal;
		sampler2D _MetallicSmooth;
		sampler2D _AO;
		sampler2D _VATTex;

		struct Input {
			float2 uv_Noise;
			float2 uv_MainTex;
			fixed4 color : COLOR0;
			float3 worldPos;
			float frameLerpDebug;  // Debug용: frameLerp 값
		};


		half _Glossiness, _Metallic, _Cutoff, _EdgeSize, _NoiseStrength, _DisplaceAmount;
		half4 _Color, _EdgeColor1, _Emission;

		float3 _BoundsMin, _BoundsMax;
		float _UseVAT, _TotalFrames, _VertexCount, _CurrentTime, _AnimationDuration, _TextureHeight, _TextureWidth;


		float modulo(float a, float b)
		{
			return a - b * floor(a / b);
		}

		void vert (inout appdata_full v, out Input o) {
        	UNITY_INITIALIZE_OUTPUT(Input,o);

			// VAT 애니메이션 적용 (프레임 보간)
			if (_UseVAT > 0.5)
			{
				float currentTime = modulo(_CurrentTime, _AnimationDuration);
				float sampleRate = _TotalFrames / max(_AnimationDuration, 0.001);
				float frameIndexExact = min(currentTime * sampleRate, _TotalFrames - 1.0);

				// 프레임 보간
				float frameIndex0 = floor(frameIndexExact);
				float frameIndex1 = min(frameIndex0 + 1.0, _TotalFrames - 1.0);
				float frameLerp = frac(frameIndexExact);

				// Debug: frameLerp 값을 저장
				o.frameLerpDebug = frameLerp;

				float vertexIndex = v.texcoord1.x;
				float texU = (vertexIndex + 0.5) / _TextureWidth;  // 픽셀 중앙에 샘플링

				// 두 프레임 샘플링 후 보간
				float4 pos0 = tex2Dlod(_VATTex, float4(texU, (frameIndex0 + 0.5) / _TextureHeight, 0, 0));
				float4 pos1 = tex2Dlod(_VATTex, float4(texU, (frameIndex1 + 0.5) / _TextureHeight, 0, 0));
				float4 posInterp = lerp(pos0, pos1, frameLerp);

				float3 decodedPos = posInterp.rgb * (_BoundsMax - _BoundsMin) + _BoundsMin;
				v.vertex.xyz = decodedPos;
			}
			else
			{
				// 기존 Dissolve displacement 로직
				float3 pos = mul((float3x3)unity_ObjectToWorld, v.vertex.xyz);
				pos.x += _Time*30;
				float4 tex = tex2Dlod(_Noise, float4(pos, 0)*0.5);

				float4 Gradient = tex2Dlod (_Gradient, float4(v.texcoord.xy,0,0));
				float mask = smoothstep(_Cutoff, _Cutoff - 0.3, 1-Gradient);

				v.vertex.xyz += v.normal*tex*mask*_Cutoff*_DisplaceAmount;
			}
    	  }

		// Add instancing support for this shader. You need to check 'Enable Instancing' on materials that use the shader.
		// See https://docs.unity3d.com/Manual/GPUInstancing.html for more information about instancing.
		// #pragma instancing_options assumeuniformscaling
		UNITY_INSTANCING_BUFFER_START(Props)
			// put more per-instance properties here
		UNITY_INSTANCING_BUFFER_END(Props)

		void surf (Input IN, inout SurfaceOutputStandard o) {
			// Debug: Normal 무시 (라이팅 고정)
			if (_UseVAT > 0.5)
			{
				fixed4 c = tex2D (_MainTex, IN.uv_MainTex);
				o.Albedo = c * _Color;
				o.Normal = float3(0, 0, 1);  // 항상 위쪽 향함 - Normal 변화 무시
				o.Metallic = 0;
				o.Smoothness = 0.5;
				return;
			}

			half3 Noise = tex2D (_Noise, IN.uv_Noise);
			half4 MetallicSmooth = tex2D (_MetallicSmooth, IN.uv_MainTex);

			#if _USE_GRADIENT_ON
			half3 Gradient = tex2D (_Gradient, IN.uv_MainTex);
			half Edge = smoothstep(_Cutoff, _Cutoff - _EdgeSize, 1-(Gradient + Noise.r*(1-Gradient)*_NoiseStrength));
			#else
			half Edge = smoothstep(_Cutoff, _Cutoff - _EdgeSize, 1-Noise.r);
			#endif

			fixed4 c = tex2D (_MainTex, IN.uv_MainTex);
			fixed3 EmissiveCol = c.a * _Emission;

			o.Albedo = c * _Color;
			o.Occlusion = tex2D (_AO, IN.uv_MainTex);
			o.Emission = EmissiveCol + _EdgeColor1 * Edge;
			o.Normal = UnpackNormal (tex2D (_Normal, IN.uv_MainTex));
			o.Metallic = MetallicSmooth.r * _Metallic;
			o.Smoothness = MetallicSmooth.a * _Glossiness;
			clip(1-Edge - _Cutoff);
		}
		ENDCG
	}
	FallBack "Diffuse"
}
