// ---------- VS: OceanReflectVS.hlsl ----------
struct DX_D3D11_VS_CONST_BUFFER_BASE
{
    float4 AntiViewportMatrix[4];
    float4 ProjectionMatrix[4];
    float4 ViewMatrix[3];
    float4 LocalWorldMatrix[3];

    float4 ToonOutLineSize;
    float DiffuseSource;
    float SpecularSource;
    float MulSpecularColor;
    float Padding;
};
cbuffer cbD3D11_CONST_BUFFER_VS_BASE : register(b1)
{
    DX_D3D11_VS_CONST_BUFFER_BASE g_Base;
};

struct VS_INPUT
{
    float3 Position : POSITION0;
    float4 SubPosition : POSITION1;
    float3 Normal : NORMAL0;
    float3 Tangent : TANGENT;
    float3 Binormal : BINORMAL0;
    float4 DiffuseColor : COLOR0;
    float4 SpecularColor : COLOR1;
    float2 TextureCoord0 : TEXCOORD0;
    float2 TextureCoord1 : TEXCOORD1;
};

struct VS_OUTPUT
{
    float4 pos : SV_POSITION;
    float4 color : COLOR0;
    float2 uv : TEXCOORD0;
};

VS_OUTPUT main(VS_INPUT input)
{
    // u,v は TexCoord0
    float u = input.TextureCoord0.x;
    float v = input.TextureCoord0.y;

    // 元のローカル位置（grid を cellSize でスケールしている前提）
    float3 pos = input.Position;

    float4 lLocalPosition;
    float4 lWorldPosition;
    float4 lViewPosition;
    float3 lWorldNrm;
    float3 lViewNrm;

    lLocalPosition.xyz = pos;
    lLocalPosition.w = 1.0f;

    	// 座標計算( ローカル→ビュー→プロジェクション )
    lWorldPosition.x = dot(lLocalPosition, g_Base.LocalWorldMatrix[0]);
    lWorldPosition.y = dot(lLocalPosition, g_Base.LocalWorldMatrix[1]);
    lWorldPosition.z = dot(lLocalPosition, g_Base.LocalWorldMatrix[2]);
    lWorldPosition.w = 1.0f;

    lViewPosition.x = dot(lWorldPosition, g_Base.ViewMatrix[0]);
    lViewPosition.y = dot(lWorldPosition, g_Base.ViewMatrix[1]);
    lViewPosition.z = dot(lWorldPosition, g_Base.ViewMatrix[2]);
    lViewPosition.w = 1.0f;

    VS_OUTPUT o;
    
    o.pos.x = dot(lViewPosition, g_Base.ProjectionMatrix[0]);
    o.pos.y = dot(lViewPosition, g_Base.ProjectionMatrix[1]);
    o.pos.z = dot(lViewPosition, g_Base.ProjectionMatrix[2]);
    o.pos.w = dot(lViewPosition, g_Base.ProjectionMatrix[3]);

    o.color = input.DiffuseColor;

    o.uv = input.TextureCoord0;
    
    return o;
}
