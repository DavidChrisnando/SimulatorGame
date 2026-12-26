// The sky of Hotel Juragan: a soft gradient that ends in the haze of the ground, a few slow clouds, the sun or the moon, and stars.
// Without anything that belongs to Unity, like CozyLight.hlsl. Sky.shader draws it, only where nothing else is.
#ifndef HOTEL_JURAGAN_COZY_SKY
#define HOTEL_JURAGAN_COZY_SKY

half4 _CozySkyTop;   // The colour high up. a: how many stars there are, 0 by day.
half4 _CozyShine;    // The sun or the moon and the light around it. a: 0 for the sun and 1 for the moon.
half4 _CozyClouds;   // The colour of the clouds. a: how thick they are.
float4 _CozyShineWay; // xyz: where the sun or the moon stands. w: how far the clouds have moved, from 0 to 64.

/// A number from 0 to 1 that belongs to this square. The squares repeat after 64, so the numbers stay small and exact.
float CozyChance(float2 square)
{
    square = frac(square / 64.0) * 64.0;
    float3 mixed = frac(square.xyx * float3(0.1031, 0.1030, 0.0973));
    mixed += dot(mixed, mixed.yzx + 33.33);
    return frac((mixed.x + mixed.y) * mixed.z);
}

/// Soft hills between 0 and 1.
float CozyHills(float2 spot)
{
    float2 square = floor(spot);
    float2 part = spot - square;
    part = part * part * (3.0 - 2.0 * part);
    float south = lerp(CozyChance(square), CozyChance(square + float2(1.0, 0.0)), part.x);
    float north = lerp(CozyChance(square + float2(0.0, 1.0)), CozyChance(square + float2(1.0, 1.0)), part.x);
    return lerp(south, north, part.y);
}

/// The colour of the sky in this direction. "haze" is the colour that far things on the ground get too.
half3 CozySkyColour(float3 way, half3 haze)
{
    half up = half(saturate(way.y));
    half3 colour = lerp(haze, _CozySkyTop.rgb, 1.0 - (1.0 - up) * (1.0 - up) * (1.0 - up));

    half toShine = half(saturate(dot(way, _CozyShineWay.xyz)));
    half wide = toShine * toShine;
    wide *= wide;
    colour += _CozyShine.rgb * (0.3 * wide * wide * (1.0 - 0.75 * _CozyShine.a));

    float2 spot = way.xz / (way.y + 0.16);
    UNITY_BRANCH
    if (_CozySkyTop.a > 0.0)
    {
        float2 place = way.xz / (1.0 + way.y) * 34.0 + 100.0;
        float2 square = floor(place);
        float chance = CozyChance(square);
        float2 middle = 0.25 + 0.5 * frac(chance * float2(57.0, 131.0));
        half star = half(saturate(1.0 - length(place - square - middle) * (9.0 + 12.0 * frac(chance * 23.0))));
        colour += _CozySkyTop.a * star * (chance > 0.62 ? 1.0 : 0.0) * saturate(up * 6.0) * half3(0.8, 0.85, 1.0);
    }

    // A soft disc. The moon is smaller, and has a clearer edge.
    half disc = smoothstep(0.9975, 0.9982 + 0.001 * (1.0 - _CozyShine.a), toShine);
    colour = lerp(colour, saturate(_CozyShine.rgb * 1.4 + 0.25), disc * saturate(dot(_CozyShine.rgb, half3(1.5, 1.5, 1.5))));

    float2 drift = spot * float2(0.75, 1.15) + float2(_CozyShineWay.w, 20.0);
    float hills = CozyHills(drift) * 0.62 + CozyHills(drift * 2.0 + 11.0) * 0.27 + CozyHills(drift * 4.0 + 5.0) * 0.11;
    half cloud = half(smoothstep(0.45, 0.72, hills)) * smoothstep(0.015, 0.16, up) * _CozyClouds.a;
    return lerp(colour, _CozyClouds.rgb, cloud);
}

#endif
