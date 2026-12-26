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
// Far things melt into the sky. SkyLook.cs sets it for each hour, around the place that the camera looks at, so what is close stays clear.
half4 _CozyHaze;        // a: how much thicker it is just above the ground, like morning mist.
float4 _CozyHazeFrom;   // x and y: that place, z and w: how it grows with the distance. All 0 before the game has started: no haze.

// The nearest lamps, four at a time, because a phone works out four numbers as fast as one. They go from west to east, so
// the lamps of one group lie together. The light of a group never leaves its box, and most of the picture is outside of it.
#define COZY_LAMPS 12
float4 _CozyBoxMiddle[COZY_LAMPS / 4];
float4 _CozyBoxSize[COZY_LAMPS / 4]; // From the middle to the sides, in metres. 0 for a group without any lamp.
float4 _CozyLampX[COZY_LAMPS / 4];
float4 _CozyLampY[COZY_LAMPS / 4];
float4 _CozyLampZ[COZY_LAMPS / 4];
half4 _CozyLampReach[COZY_LAMPS / 4]; // 1 / (metres * metres)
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
half3 CozyFourLamps(int four, float3 place, half3 normal)
{
    // Places need exact numbers. The way from a place to a lamp is short, so small and quick numbers are enough from here on.
    half4 x = half4(_CozyLampX[four] - place.x);
    half4 y = half4(_CozyLampY[four] - place.y);
    half4 z = half4(_CozyLampZ[four] - place.z);
    half4 squared = max(x * x + y * y + z * z, 0.01);
    half4 facing = (x * normal.x + y * normal.y + z * normal.z) * rsqrt(squared);
    half4 fade = saturate(1.0 - squared * _CozyLampReach[four]);
    half4 lit = saturate(facing * 0.75 + 0.25) * fade * fade;
    return half3(dot(lit, _CozyLampRed[four]), dot(lit, _CozyLampGreen[four]), dot(lit, _CozyLampBlue[four]));
}

half3 CozyLamps(float3 place, half3 normal)
{
    half3 light = half3(0.0, 0.0, 0.0);
    UNITY_UNROLL
    for (int four = 0; four < COZY_LAMPS / 4; four++)
    {
        float3 inside = _CozyBoxSize[four].xyz - abs(place - _CozyBoxMiddle[four].xyz);
        UNITY_BRANCH
        if (min(inside.x, min(inside.y, inside.z)) > 0.0) light += CozyFourLamps(four, place, normal);
    }
    return light;
}

// The soft lights of EveningLights.shader. SkyLook.cs and LampLights.cs set them.
half4 _CozyEvening;             // x: how brightly they shine, y: 1 until the neighbours go to bed.
float4 _CozyHalo[COZY_LAMPS];   // Where a lamp near the owner hangs. w: how wide its halo is, 0 for none.
half4 _CozyHaloLight[COZY_LAMPS];

/// The light of an old lamp, which is never quite still. Every place has its own.
half CozyFlicker(float3 place, float seconds)
{
    float own = place.x * 1.7 + place.z * 2.3;
    return half(1.0 + 0.03 * sin(seconds * 2.1 + own) + 0.018 * sin(seconds * 5.7 + own * 3.0));
}

/// How much light is here: 0 at the edge, 1 in the middle. "even" makes a patch lit evenly, such as in front of a window. A halo
/// ("kind" above 0) is bright in its middle and thin around it.
half CozyGlowShape(half2 fromMiddle, half even, half kind)
{
    half2 fade = max(abs(fromMiddle) - even, 0.0) / (1.0 - even);
    half light = saturate(1.0 - dot(fade, fade));
    light *= light;
    half middle = light * light;
    return kind > 0.5 ? 0.35 * light + 0.65 * middle * middle : light;
}

/// Where the picture with the soft marks lies on this surface: flat on the ground, upright on walls. One copy is 4 metres wide.
float2 CozySurfacePlace(float3 place, half3 normal)
{
    float2 spot = abs(normal.y) > 0.6 ? place.xz : float2(place.x + place.z, place.y);
    return spot * 0.25;
}

// Slow air, so nothing outside ever stands quite still. SkyLook.cs works out how far everything has moved, always between 0 and
// one full turn, so it stays exact on a phone after hours. x and y: the clouds, z: the wind, w: how dark the clouds' shadows are.
float4 _CozyAir;

/// 1 in the sun and less in the soft shadow of a cloud that passes. The shadows are about 20 metres wide.
half CozyCloudShadow(float3 place)
{
    half thick = half(sin(place.x * 0.15 + place.z * 0.05 + _CozyAir.x) + sin(place.z * 0.17 - place.x * 0.06 + _CozyAir.y));
    thick = saturate(thick * 0.7 - 0.05);
    return 1.0 - half(_CozyAir.w) * thick * thick * (3.0 - 2.0 * thick);
}

/// A wave of wind that goes over the grass and the rice: 0, and up to 1 where the leaves bend and show their light side.
half CozyGust(float3 place)
{
    half wave = half(sin(place.x * 0.62 + place.z * 0.28 - _CozyAir.z + 1.3 * sin(place.z * 0.37 - place.x * 0.11)));
    return saturate(wave) * saturate(wave);
}

/// Our own plants know how far the wind moves each point, so it also tells what is a thin leaf. Worked out for each corner.
/// The wind makes them lighter for a moment, and the sun shines a little through them.
half3 CozyLeafLight(half3 shade, float2 sway, float3 place, half3 normal, half3 toSun, half3 sunColour)
{
    half leaf = sway.y > 1.5 ? half(saturate(sway.x * 14.0)) : 0.0;
    half behind = saturate(0.35 - 0.65 * dot(normal, toSun)); // More on the side that looks away from the sun.
    return shade * (1.0 + 0.22 * leaf * CozyGust(place)) + sunColour * half3(0.95, 1.0, 0.55) * (0.34 * leaf * behind);
}

/// Soft marks of a hand-made surface, and slow waves of a few metres, so the marks never look like tiles.
half3 CozySurface(half3 colour, half4 marks, half4 amount, half waves, float3 place)
{
    half wave = sin(place.x * 0.53 + 1.7 * sin(place.z * 0.41 + place.x * 0.13)) * sin(place.z * 0.67 + place.x * 0.21);
    half change = dot(marks - 0.5, amount) + wave * waves;
    UNITY_BRANCH
    if (amount.y > 0.2) change += CozyGust(place) * 0.11 + half(sin(place.x * 0.19 + 2.0 * sin(place.z * 0.13)) * 0.07); // Grass: wind, and wide patches.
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

/// The last step: soft haze that grows with the distance.
half3 CozyFar(half3 colour, float3 place)
{
    float2 away = place.xz - _CozyHazeFrom.xy;
    float haze = (dot(away, away) * _CozyHazeFrom.z - _CozyHazeFrom.w) * (1.0 + _CozyHaze.a * saturate(1.0 - place.y * 0.22));
    return lerp(colour, _CozyHaze.rgb, half(saturate(haze)));
}

#endif
