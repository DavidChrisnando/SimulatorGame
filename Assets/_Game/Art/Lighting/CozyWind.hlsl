// The wind in Hotel Juragan: leaves, flags and cloth move a few centimetres. Only sums, like CozyWalk.hlsl, and CozyLit.shader
// uses them in every pass, so the shadows move along.
// Our own models keep in their fourth picture place how far each point moves (SolidShape.WriteSway in the Editor scripts).
#ifndef HOTEL_JURAGAN_COZY_WIND
#define HOTEL_JURAGAN_COZY_WIND

// Shared with CozyRain.hlsl, because not every pass needs all of the rain. x: how much rain falls.
#ifndef COZY_RAIN_FALLS
#define COZY_RAIN_FALLS
float4 _CozyRain;
#endif

/// How far this point moves, in metres. "sway" is what the model keeps: the distance, and 2 as a mark, which no other model has
/// there. "bend" is for a material that moves without it: metres for each metre above the foot of the object, up to one.
float CozySway(float2 sway, float bend, float height)
{
    return (sway.y > 1.5 ? sway.x : 0.0) + bend * saturate(height);
}

/// Where the wind pushes at this moment, about -1 to 1. It depends on the place in the world, because joined models have no own
/// place any more, and so neighbours move one after the other. Rain makes it stronger, but not faster, or it would jump.
float3 CozyWind(float3 place, float seconds)
{
    float gust = 0.6 + 0.4 * sin(seconds * 0.31 + place.x * 0.17 + 1.3 * sin(seconds * 0.13));
    float slow = sin(seconds * 1.3 - place.x * 1.1 + place.z * 0.7);
    float other = sin(seconds * 2.1 + place.x * 2.3 + place.z * 1.9);
    float quick = sin(seconds * 4.3 - place.x * 7.0 + place.y * 3.0 + place.z * 5.0);
    float3 way = float3(0.2 + 0.5 * slow + 0.2 * quick, 0.35 * other, 0.4 * other + 0.35 * quick);
    return way * (gust * (1.0 + 0.7 * saturate(_CozyRain.x)));
}

#endif
