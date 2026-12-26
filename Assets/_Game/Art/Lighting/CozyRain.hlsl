// Rain in Hotel Juragan, without anything that belongs to Unity: only numbers in and out, like CozyLight.hlsl.
// Rain.shader draws the drops and CozyLit.shader makes things wet. RainLook.cs sets the values once for the whole picture.
#ifndef HOTEL_JURAGAN_COZY_RAIN
#define HOTEL_JURAGAN_COZY_RAIN

half _CozyWet;          // 0 while everything is dry, so the phone skips all of it, and 1 for shining wet.
#ifndef COZY_RAIN_FALLS // CozyWind.hlsl needs it too.
#define COZY_RAIN_FALLS
float4 _CozyRain;       // x: how much rain falls, y: how much the middle of the picture stays free, z: seconds, w: half as wide as a drop, for each metre away.
#endif
float4 _CozyRainFrom;   // The corner in the south-west, on the ground, of the box in front of the camera that the drops fall through. w: how often a drop of 1 metre a second has fallen through it.
float4 _CozyRainSize;   // How large that box is, in metres.
float4 _CozyCoverPlace; // The picture with the heights of all roofs: x and y are its corner, z and w are 1 / its size.
#define COZY_HIGHEST_COVER 8.0

/// Where this place is in the picture with the roofs.
float2 CozyCoverSpot(float3 place)
{
    return (place.xz - _CozyCoverPlace.xy) * _CozyCoverPlace.zw;
}

/// 1 in the open air and 0 below a roof. "cover" is what the picture has there.
half CozyOpenAir(half cover, float height)
{
    return saturate(1.0 - half(cover * COZY_HIGHEST_COVER - height) * 1.6);
}

/// x: how wet this surface is, y: how much of it is a puddle, z: how much it shines. Walls stay dry, grass doesn't shine, and
/// puddles lie only on the soil and the street. "amount" is what the material shows of the marks.
half3 CozyWetness(half4 marks, half4 amount, half up, half openAir, float3 place)
{
    half wet = _CozyWet * openAir * saturate(up * 2.5 - 1.2);
    // Small shapes of half a metre to a metre, not in rows, with a rough edge.
    half hollow = half(sin(place.x * 1.31 + 1.9 * sin(place.z * 0.83 + 0.4)) * sin(place.z * 2.3 + 1.7 * sin(place.x * 0.71)) + 0.22 * sin(place.x * 0.37 + place.z * 0.9)) + 0.5 * marks.r - 0.25;
    // They start in the deepest places, grow while it gets wetter, and are the last to dry.
    half puddle = smoothstep(0.0, 0.2, hollow - 0.9 + 0.3 * _CozyWet) * saturate(amount.a * 12.0) * saturate(up * 20.0 - 18.6) * (place.y < 0.15 ? 1.0 : 0.0);
    return half3(wet, puddle * openAir * saturate(_CozyWet * 3.0), wet * saturate(1.0 - amount.y * 2.0));
}

/// Water makes things darker and their colour richer.
half3 CozyWetColour(half3 colour, half3 wet)
{
    half bright = dot(colour, half3(0.2126, 0.7152, 0.0722));
    half3 rich = max(lerp(half3(bright, bright, bright), colour, 1.35), 0.0);
    return lerp(colour, rich * 0.75, wet.x) * (1.0 - 0.4 * wet.y);
}

/// The mirror image of four lamps on a wet surface. "way" is where the view goes after it is thrown back.
half3 CozyFourGlints(int four, float3 place, half3 way, half3 wet)
{
    half4 x = half4(_CozyLampX[four] - place.x);
    half4 y = half4(_CozyLampY[four] - place.y);
    half4 z = half4(_CozyLampZ[four] - place.z);
    half4 squared = max(x * x + y * y + z * z, 0.01);
    half4 close = saturate((x * way.x + y * way.y + z * way.z) * rsqrt(squared));
    half4 fade = saturate(1.0 - squared * _CozyLampReach[four]);
    close *= close;
    close *= close;
    half4 soft = close * close;    // Power 8: a wide shine on everything wet,
    half4 sharp = soft * soft;
    sharp *= sharp;                // power 32: and a clear one in puddles.
    half4 lit = (soft * (0.14 * wet.z) + sharp * (0.55 * wet.y + 0.12 * wet.z)) * fade;
    // The pale light around the owner isn't a lamp, so nothing mirrors it. Real lamps have more red than blue.
    lit *= step(_CozyLampBlue[four], _CozyLampRed[four]);
    return half3(dot(lit, _CozyLampRed[four]), dot(lit, _CozyLampGreen[four]), dot(lit, _CozyLampBlue[four]));
}

/// What a wet surface mirrors: the grey sky, more towards the horizon, and the lamps.
half3 CozyWetShine(half3 wet, float3 place, half3 normal, half3 toEye)
{
    half edge = 1.0 - saturate(dot(normal, toEye));
    // Clouds, so a puddle isn't one flat colour.
    half clouds = half(0.8 + 0.5 * sin(place.x * 1.7 + place.z * 2.9 + 1.4 * sin(place.z * 1.9 - place.x * 0.8)));
    half mirror = wet.z * (0.02 + 0.3 * edge * edge) + wet.y * clouds * (0.02 + 0.36 * edge);
    // The light of the shade stays rather bright at night, so everybody can see. The sky that a puddle mirrors is dark by then,
    // or the puddles look like snow.
    half byDay = smoothstep(0.22, 0.36, dot(_CozySky.rgb, half3(0.2126, 0.7152, 0.0722)));
    half3 light = _CozySky.rgb * (mirror * lerp(0.42, 1.0, byDay));
    UNITY_BRANCH
    if (_CozyLampsOn > 0.0)
    {
        half3 way = 2.0 * dot(normal, toEye) * normal - toEye;
        UNITY_UNROLL
        for (int four = 0; four < COZY_LAMPS / 4; four++)
        {
            float3 inside = _CozyBoxSize[four].xyz - abs(place - _CozyBoxMiddle[four].xyz);
            UNITY_BRANCH
            if (min(inside.x, min(inside.y, inside.z)) > 0.0) light += CozyFourGlints(four, place, way, wet);
        }
    }
    return light;
}

/// Where one drop or splash is now. "seed" is its place in the box from 0 to 1, "corner" is a corner of its little square from
/// -1 to 1, and "kind" is 0 for a drop and 1 for a splash. Drops stay in their place in the world while the camera moves.
/// They are drawn more upright than they fall, or they would point in all directions in a picture from above.
/// "middle" is where it is looked up below which roof it is. "shown" is how visible it is, "age" is how far a splash has spread.
float3 CozyDrop(float3 seed, float2 corner, float kind, float chance, float3 eye, float3 screenUp, out float3 middle, out half shown, out half age)
{
    float speed = 8.5 + 2.5 * chance;
    bool isSplash = kind > 0.5;
    // After each fall it comes back at another place, or everyone would see the same drops again.
    float falls = isSplash ? _CozyRain.z * 1.7 + chance : _CozyRainFrom.w * speed - seed.y;
    float cycle = floor(falls);
    float part = falls - cycle;
    float3 way = normalize(float3(0.1, -1.0, 0.05)); // A little wind.

    middle.y = isSplash ? 0.065 : (1.0 - part) * _CozyRainSize.y;
    float2 spot = frac(seed.xz + cycle * float2(0.618, 0.414) + way.xz * (_CozyRainSize.y - middle.y) / _CozyRainSize.xz - _CozyRainFrom.xz / _CozyRainSize.xz);
    middle.xz = _CozyRainFrom.xz + spot * _CozyRainSize.xz;

    float away = distance(middle, eye);
    // Softly in and out at the sides of the box, and nothing right in front of the camera.
    float2 side = min(spot, 1.0 - spot);
    shown = half(saturate(min(side.x, side.y) * 8.0) * saturate(away * 0.4 - 0.8) * saturate(_CozyRain.x * 7.0 - chance * 6.0) * (1.0 - 0.5 * seed.x));

    float3 place;
    if (isSplash)
    {
        age = half(saturate(part * 1.5));
        shown *= (1.0 - age);
        float size = (0.02 + 0.07 * age) * (0.6 + away * 0.05);
        place = middle + float3(corner.x, 0.0, corner.y) * size;
    }
    else
    {
        age = 0.0;
        way = normalize(way * 0.4 - screenUp);
        float3 across = normalize(cross(way, eye - middle));
        place = middle + across * (corner.x * _CozyRain.w * away) + way * (corner.y * (0.16 + 0.12 * chance) * (0.7 + away * 0.03));
    }
    return place;
}

/// The middle of the picture, 0, to its edge, 1. While the owner is inside, the rain is only seen around their room.
half CozyAroundRoom(float2 screen)
{
    return lerp(1.0, smoothstep(0.35, 1.0, half(length(screen * float2(1.1, 0.95)))), _CozyRain.y);
}

/// How much of the drop's colour is here. Drops are thin lines that end softly, and splashes are rings.
half CozyDropShape(half2 fromMiddle, half kind, half age)
{
    half drop = saturate(1.0 - fromMiddle.x * fromMiddle.x) * saturate(1.0 - fromMiddle.y * fromMiddle.y);
    half ring = 1.0 - abs(length(fromMiddle) - 0.78) * 4.8;
    return kind > 0.5 ? saturate(ring) : drop;
}

/// The colour of the sky, and of the lamps around it.
half3 CozyDropColour(float3 middle)
{
    half3 light = _CozySky.rgb * 1.15 + half3(0.05, 0.05, 0.05);
    UNITY_BRANCH
    if (_CozyLampsOn > 0.0) light += CozyLamps(middle, half3(0.0, 0.0, 0.0)) * 2.4; // Without a side, so from everywhere the same.
    return light;
}

#endif
