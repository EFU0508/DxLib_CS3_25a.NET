cbuffer CB : register(b4)
{
    float time;
    float2 resolution; // 画面サイズ (width, height)
    float areaMinX;
    float areaMaxX;
    float areaMinY;
    float areaMaxY;
    float distortPower; // ★ 追加：0.0 ～ 大きい値
};

Texture2D tex0 : register(t0);
SamplerState sam0 : register(s0);

struct PS_INPUT
{
    float4 pos : SV_POSITION;
    float4 color : COLOR0;
    float2 uv : TEXCOORD0;
};

float4 main(PS_INPUT input) : SV_TARGET
{
    if ((areaMinX < input.pos.x && input.pos.x < areaMaxX) &&
        (areaMinY < input.pos.y && input.pos.y < areaMaxY))
    {
        // ピクセルのY位置（画面ピクセル単位）
        float y = input.uv.y * resolution.y;
    
        // C#側のwave計算を移植
        float wave =
            sin((y * 0.15) + time * 6.0) * 8.0 +
            sin((y * 0.05) + time * 3.0) * 4.0;
    
        wave *= distortPower;
        
        // UVを歪ませる（ピクセル→UV換算）
        float2 uv = input.uv;
        uv.x += wave / resolution.x;
    
        return tex0.Sample(sam0, uv);
    }
    else
    {
        return tex0.Sample(sam0, input.uv);
    }
}
