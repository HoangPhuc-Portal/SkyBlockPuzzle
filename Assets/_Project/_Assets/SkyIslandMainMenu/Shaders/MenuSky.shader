Shader "SkyBlock/MenuSky"
{
 Properties { [PerRendererData] _MainTex("Sky artwork",2D)="white"{} }
 SubShader { Tags {"Queue"="Transparent" "RenderType"="Transparent"}
 Cull Off ZWrite Off ZTest [unity_GUIZTestMode]
 Pass { HLSLPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "UnityCG.cginc"
 sampler2D _MainTex;
 struct a {float4 vertex:POSITION;float2 uv:TEXCOORD0;float4 screen:TEXCOORD1;};struct v {float4 pos:SV_POSITION;float2 uv:TEXCOORD0;float4 screen:TEXCOORD1;};
 v vert(a i){v o;o.pos=UnityObjectToClipPos(i.vertex);o.uv=i.uv;o.screen=ComputeScreenPos(o.pos);return o;}
 half4 frag(v i):SV_Target
 {
     if (i.uv.y > .5)
     {
         // Clean sky samples avoid magnifying the logo and Settings baked into the new art.
         // Sample the imported texture so sRGB conversion matches the artwork.
         half3 left=tex2D(_MainTex,float2(.2,.998)).rgb;
         half3 right=tex2D(_MainTex,float2(.8,.998)).rgb;
         half3 sky=lerp(left,right,smoothstep(0,1,i.uv.x));
         return half4(sky,1);
     }

     // A cloud-only corner avoids stretching the central waterfall into vertical stripes.
     float y = .005 + abs(frac(i.uv.y * 4) * 2 - 1) * .035;
     return tex2D(_MainTex, float2(i.uv.x * .28, y));
 }
 ENDHLSL } }
}
