// The light of Hotel Juragan, without anything that belongs to Unity: only numbers in and a colour out.
// CozyLit.shader uses it. DayLight.cs and LampLights.cs set the values that start with _Cozy, once for the whole picture.
#ifndef HOTEL_JURAGAN_COZY_LIGHT
#define HOTEL_JURAGAN_COZY_LIGHT

// Light in the shade: from the sky, from the sides, and thrown back by the ground.
half4 _CozySky;     // a: 1 as soon as the game has set these. Before that, for example in the scene view, it is 0.
half4 _CozySide;    // a: how much brighter the side towards the sun is, also in the shade.
half4 _CozyGround;  // a: how much the lower part of things is darkened.
float4 _CozyUpstairs; // Where the hotel has floors above each other: x is its east side, y its south side, z from floor to floor, w is 1 / z.
// Colours at the end: dark parts lean to the first one and bright parts to the second one.
half4 _CozyDark;    // a: how rich the colours are. 0 changes nothing.
half4 _CozyBright;

// The nearest lamps, four at a time, because a phone works out four numbers as fast as one.
#define COZY_LAMPS 8
float4 _CozyLampX[COZY_LAMPS / 4];
float4 _CozyLampY[COZY_LAMPS / 4];
float4 _CozyLampZ[COZY_LAMPS / 4];
float4 _CozyLampReach[COZY_LAMPS / 4]; // 1 / (metres * metres)
half4 _CozyLampRed[COZY_LAMPS / 4];
half4 _CozyLampGreen[COZY_LAMPS / 4];
half4 _CozyLampBlue[COZY_LAMPS / 4];
half _CozyLampsOn; // 0 while no lamp shines, so the phone skips them all.

/// Light in the shade for a surface that faces this way. Worked out for each corner of a shape, not for each pixel.
half3 CozyShadeLight(half3 normal, half3 toSun)
{
    half3 light = lerp(_CozySide.rgb, _CozySky.rgb, saturate(normal.y));
    light = lerp(light, _CozyGround.rgb, saturate(-normal.y));
    return light * (1.0 + _CozySide.a * dot(normal, toSun));
}

/// 1 where things are bright, and less towards the floor they stand on. Flat ground, carpets and tables keep their light.
half CozyFoot(float3 place, half up)
{
    // Upstairs it starts again at every floor. Elsewhere, such as at the sign and the neighbours, only the ground counts.
    bool isUpstairs = place.x < _CozyUpstairs.x && place.z > _CozyUpstairs.y;
    float height = isUpstairs ? frac((place.y + 0.06) * _CozyUpstairs.w) * _CozyUpstairs.z : place.y;
    half low = saturate(1.0 - height * 1.35);
    return 1.0 - _CozyGround.a * low * low * saturate(1.2 - abs(up) * 1.6);
}

/// Four lamps at once. They light what faces them and a little of what doesn't, and end softly.
half4 CozyFourLamps(float4 x, float4 y, float4 z, float4 reach, half3 normal)
{
    float4 squared = max(x * x + y * y + z * z, 0.01);
    half4 facing = (x * normal.x + y * normal.y + z * normal.z) * rsqrt(squared);
    half4 fade = saturate(1.0 - squared * reach);
    return saturate(facing * 0.75 + 0.25) * fade * fade;
}

half3 CozyLamps(float3 place, half3 normal)
{
    half4 firstFour = CozyFourLamps(_CozyLampX[0] - place.x, _CozyLampY[0] - place.y, _CozyLampZ[0] - place.z, _CozyLampReach[0], normal);
    half4 lastFour = CozyFourLamps(_CozyLampX[1] - place.x, _CozyLampY[1] - place.y, _CozyLampZ[1] - place.z, _CozyLampReach[1], normal);
    return half3(dot(firstFour, _CozyLampRed[0]) + dot(lastFour, _CozyLampRed[1]),
                 dot(firstFour, _CozyLampGreen[0]) + dot(lastFour, _CozyLampGreen[1]),
                 dot(firstFour, _CozyLampBlue[0]) + dot(lastFour, _CozyLampBlue[1]));
}

/// Where the picture with the soft marks lies on this surface: flat on the ground, upright on walls. One copy is 4 metres wide.
float2 CozySurfacePlace(float3 place, half3 normal)
{
    float2 spot = abs(normal.y) > 0.6 ? place.xz : float2(place.x + place.z, place.y);
    return spot * 0.25;
}

/// Soft marks of a hand-made surface, and slow waves of a few metres, so the marks never look like tiles.
half3 CozySurface(half3 colour, half4 marks, half4 amount, half waves, float3 place)
{
    half wave = sin(place.x * 0.53 + 1.7 * sin(place.z * 0.41 + place.x * 0.13)) * sin(place.z * 0.67 + place.x * 0.21);
    half change = dot(marks - 0.5, amount) + wave * waves;
    // Lighter marks are a little warmer, darker ones a little cooler.
    return colour * (1.0 + change * half3(1.15, 1.0, 0.7));
}

/// Slightly richer colours, cool shade and warm light, and a soft end so white things keep their shape.
half3 CozyGrade(half3 colour)
{
    half bright = dot(colour, half3(0.2126, 0.7152, 0.0722));
    colour = max(lerp(half3(bright, bright, bright), colour, 1.0 + _CozyDark.a), 0.0);
    colour *= 1.0 + lerp(_CozyDark.rgb, _CozyBright.rgb, saturate(bright * 2.2));
    half3 over = max(colour - 0.6, 0.0);
    return colour - over + over / (1.0 + over * 1.6);
}

#endif
