Shader "Robot/Surface" {Properties {_Color("Color",Color)=(1,1,1,1)} SubShader {Tags {"RenderType"="Opaque"} Pass {CGPROGRAM
#pragma vertex vert
#pragma fragment frag
#include "UnityCG.cginc"
float4 _Color;
struct v2f {float4 pos:SV_POSITION;float3 normal:TEXCOORD0;};
v2f vert(float4 p:POSITION,float3 n:NORMAL){v2f o;o.pos=UnityObjectToClipPos(p);o.normal=UnityObjectToWorldNormal(n);return o;}
float4 frag(v2f i):SV_Target {float light=.35+.65*saturate(dot(normalize(i.normal),normalize(float3(.4,1,-.3))));return float4(_Color.rgb*light,1);}
ENDCG
}}}
