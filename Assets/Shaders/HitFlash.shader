Shader "Arena/HitFlash"
{
    Properties
{
    [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
    _Color ("Tint", Color) = (1, 1, 1, 1)
    [HideInInspector] _RendererColor ("Renderer Color", Color) = (1, 1, 1, 1)
    [HideInInspector] _Flip ("Flip", Vector) = (1, 1, 1, 1)
}

    SubShader
    {
        Tags
        {
            "Queue" = "Transparent"
            "RenderType" = "Transparent"
            "CanUseSpriteAtlas" = "True"
        }

        Cull Off
        ZWrite Off
        Blend SrcAlpha OneMinusSrcAlpha

        Pass
        {
            CGPROGRAM
            #pragma vertex SpriteVert
            #pragma fragment FlashFragment
            #pragma multi_compile_instancing
            #pragma multi_compile _ ETC1_EXTERNAL_ALPHA

            #include "UnitySprites.cginc"

            fixed4 FlashFragment(v2f input) : SV_Target
            {
                fixed alpha = SampleSpriteTexture(input.texcoord).a;
                return fixed4(1, 1, 1, alpha * input.color.a);
            }
            ENDCG
        }
    }
}