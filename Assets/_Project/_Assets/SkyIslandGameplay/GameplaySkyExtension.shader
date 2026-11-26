Shader "SkyBlock/GameplaySkyExtension"
{
    Properties
    {
        [PerRendererData] _MainTex("Existing island artwork",2D)="white"{}
        _SkyBlendStart("Top sky feather start", Range(.90,.99)) = .955
        _MistBlendEnd("Bottom mist feather end", Range(.005,.04)) = .02
        _SkySampleUVs("Clean sky samples (top XY, lower ZW)", Vector) = (.5,.995,.5,.955)
        _MistPatch("Bottom cloud patch (XY origin, ZW size)", Vector) = (0,0,.30,.05)
        _SkyTint("Sky and mist tint", Color) = (1,1,1,1)
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" }
        Cull Off ZWrite Off Blend SrcAlpha OneMinusSrcAlpha
        Pass
        {
            Tags { "LightMode"="SRPDefaultUnlit" }
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            sampler2D _MainTex;
            float4 _ArtworkRect;
            float _SkyBlendStart, _MistBlendEnd;
            float4 _SkySampleUVs, _MistPatch;
            half4 _SkyTint;
            struct Input { float4 vertex:POSITION; };
            struct Output { float4 position:SV_POSITION; float4 screen:TEXCOORD0; };
            Output vert(Input input)
            {
                Output o; o.position=UnityObjectToClipPos(input.vertex);
                o.screen=ComputeScreenPos(o.position); return o;
            }
            half4 frag(Output input):SV_Target
            {
                float2 screen=input.screen.xy/input.screen.w;
                if (_ArtworkRect.z <= .001 || _ArtworkRect.w <= .001) return half4(0,0,0,0);
                float2 uv=(screen-_ArtworkRect.xy)/max(_ArtworkRect.zw,float2(.001,.001));
                // Feather over the artwork margin as well as the outer fill. A single
                // continuous color profile avoids repeating or stretching border pixels.
                if (uv.y >= _SkyBlendStart)
                {
                    half3 upper=tex2D(_MainTex,_SkySampleUVs.xy).rgb;
                    half3 lower=tex2D(_MainTex,_SkySampleUVs.zw).rgb;
                    float screenTop=(1-_ArtworkRect.y)/_ArtworkRect.w;
                    float profile=smoothstep(_SkyBlendStart,max(screenTop,_SkyBlendStart+.001),uv.y);
                    half alpha=smoothstep(_SkyBlendStart,1,uv.y);
                    return half4(lerp(lower,upper,profile)*_SkyTint.rgb,alpha*_SkyTint.a);
                }

                if (uv.y <= _MistBlendEnd)
                {
                    // Reuse a cloud-only patch of the artwork at a uniform UV scale.
                    // Keep its shape and detail instead of averaging it into a flat band.
                    float patchHeight=max(_MistPatch.w,.001);
                    float depth=(_MistBlendEnd-uv.y)*_MistPatch.z/patchHeight;
                    float sourceY=abs(frac(depth*.5)*2-1);
                    float2 cloudUV=_MistPatch.xy+float2(saturate(uv.x)*_MistPatch.z,sourceY*patchHeight);
                    half3 mist=tex2D(_MainTex,cloudUV).rgb;
                    half alpha=1-smoothstep(0,_MistBlendEnd,uv.y);
                    return half4(mist*_SkyTint.rgb,alpha*_SkyTint.a);
                }

                // Preserve the previous side fill on wider layouts. Inside the authored
                // rectangle, the original background and animated water render unchanged.
                if (uv.x < 0 || uv.x > 1) return tex2D(_MainTex,saturate(uv));
                return half4(0,0,0,0);
            }
            ENDHLSL
        }
    }
}
