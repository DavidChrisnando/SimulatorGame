// How the small life around the hotel moves: petals, butterflies, sparrows, fireflies and steam. Only sums, without anything that
// belongs to Unity. The phone moves every point by itself from the time, so the game has almost nothing to do for it.
#ifndef HOTEL_JURAGAN_SMALL_LIFE
#define HOTEL_JURAGAN_SMALL_LIFE

// SmallLife.cs sets these. All are 0 while the game isn't running, and then nothing is shown.
float4 _LifeShown; // x: how many petals and butterflies there are, from 0 to 1. y: the same for fireflies.
float4 _LifeSpot;  // Where the sparrows are. w: their flight. 0 is on the ground, 1 is out of sight, just below 2 is almost back.
float4 _LifeWay;   // x and z: the direction in which they fly.

#define LIFE_BUTTERFLY 1.0
#define LIFE_SPARROW 2.0
#define LIFE_SHADOW 3.0

/// Looks random, from 0 to 1, but is always the same for the same number.
float LifeChance(float number)
{
    float p = frac(number * 0.1031);
    p *= p + 33.33;
    p *= p + p;
    return frac(p);
}

/// Each one comes and goes at its own moment, and grows and shrinks softly.
float LifeSize(float shown, float own)
{
    return smoothstep(0.0, 1.0, saturate(shown * 1.6 - own * 0.6));
}

/// Turns a point around the upright axis, so that its front looks this way.
float3 LifeFace(float3 p, float2 way)
{
    return float3(p.x * way.y + p.z * way.x, p.y, p.z * way.y - p.x * way.x);
}

// Fireflies ---------------------------------------------------------------------------------------------------------------

/// own: x is a number from 0 to 1 that differs for each, y is the speed and z is how far it wanders in metres.
float3 FireflyPlace(float3 home, float4 own, float time)
{
    float a = time * own.y + own.x * 40.0;
    return home + own.z * float3(sin(a) + 0.4 * sin(a * 2.3 + 1.0), 0.4 * sin(a * 1.7 + 2.0), 0.7 * sin(a * 0.83 + own.x * 9.0));
}

/// Swells, fades and rests in the dark for a moment.
float FireflyLight(float4 own, float time)
{
    float p = frac(time * (0.15 + own.x * 0.07) + own.x * 7.0);
    return smoothstep(0.0, 0.28, p) * (1.0 - smoothstep(0.42, 0.85, p));
}

// Steam -------------------------------------------------------------------------------------------------------------------

/// How far a puff has risen, from 0 to 1.
float SteamAge(float own, float time)
{
    return frac(time * 0.23 + own);
}

/// It rises, sways and drifts a little to the south, where the roof above it doesn't hide it.
float3 SteamPlace(float age, float own)
{
    return float3(0.09 * age * sin(age * 5.0 + own * 6.28), 0.8 * age, -0.22 * age * age);
}

float SteamRadius(float age)
{
    return 0.09 + 0.17 * age;
}

float SteamStrength(float age)
{
    float left = 1.0 - age;
    return smoothstep(0.0, 0.2, age) * left * sqrt(left);
}

// Petals and butterflies --------------------------------------------------------------------------------------------------

/// Falls slowly, then waits out of sight and starts again somewhere else.
void Petal(inout float3 p, inout float3 normal, float3 home, float own, float time)
{
    float t = time * (0.075 + 0.025 * LifeChance(own * 71.0)) + own * 10.0;
    float number = floor(t) + own * 173.0;
    float fall = saturate(frac(t) * 1.5);
    float size = LifeSize(_LifeShown.x, own) * smoothstep(0.0, 0.06, fall) * (1.0 - smoothstep(0.93, 1.0, fall));

    float roll = 1.1 * sin(fall * 13.0 + own * 6.28);
    float2 tilt = float2(sin(roll), cos(roll));
    float turn = own * 6.28 + fall * 5.0;
    float2 way = float2(sin(turn), cos(turn));
    p = LifeFace(float3(p.x * tilt.y, p.y + p.x * tilt.x, p.z) * size, way);
    normal = LifeFace(float3(-tilt.x, tilt.y, 0.0), way);

    float3 start = home + float3((LifeChance(number) - 0.5) * 4.0, 0.0, (LifeChance(number + 31.0) - 0.5) * 1.2);
    p += start + float3(1.5 * fall + 0.22 * sin(fall * 13.0 + own * 6.28), 0.06 - start.y * fall, 0.15 * sin(fall * 7.0));
}

/// Flutters around its flowers. The wings are flat in the mesh and turn around the body here.
void Butterfly(inout float3 p, inout float3 normal, float3 home, float own, float side, float time)
{
    float a = time * (0.5 + 0.15 * own) + own * 20.0;
    float3 place = home + float3(0.55 * (sin(a) + 0.45 * sin(2.3 * a)), 0.14 * sin(1.9 * a) + 0.05 * sin(7.0 * a), 0.32 * sin(1.31 * a + 1.0));
    float2 way = normalize(float2(0.55 * (cos(a) + 1.035 * cos(2.3 * a)), 0.419 * cos(1.31 * a + 1.0)) + float2(0.0001, 0.0));

    float lift = 0.55 + 0.75 * sin(time * 15.0 + own * 6.28);
    float2 wing = float2(sin(lift), cos(lift));
    if (side != 0.0)
    {
        normal = float3(-side * wing.x, wing.y, 0.0);
        p = float3(p.x * wing.y, p.y + abs(p.x) * wing.x, p.z);
    }
    p = LifeFace(p * LifeSize(_LifeShown.x, own), way) + place;
    normal = LifeFace(normal, way);
}

// Sparrows ----------------------------------------------------------------------------------------------------------------

/// Where one stands after so many hops, seen from the middle of its own small circle.
float2 SparrowStep(float number)
{
    return (float2(LifeChance(number), LifeChance(number + 57.0)) - 0.5) * 0.34;
}

/// home is its place in the group. spread is 0 on the ground and 1 with open wings.
void SparrowPose(float3 home, float own, float time, out float3 place, out float2 way, out float nod, out float spread, out float size)
{
    // On the ground: a hop, a rest with some pecking, and the next hop.
    float t = time * (0.42 + 0.16 * own) + own * 30.0;
    float number = floor(t) + own * 211.0;
    float part = frac(t);
    float2 here = SparrowStep(number);
    float2 there = SparrowStep(number + 1.0);
    float2 after = SparrowStep(number + 2.0);
    float hop = saturate(part * 5.0);
    float2 spot = lerp(here, there, hop);
    way = lerp(there - here, after - there, smoothstep(0.86, 1.0, part)); // Turns before it hops.
    way = normalize(way + float2(0.0001, 0.0));
    float hungry = step(0.35, LifeChance(number + 5.0));
    nod = hungry * smoothstep(0.3, 0.36, part) * (1.0 - smoothstep(0.7, 0.76, part)) * (0.55 + 0.45 * sin(part * 70.0));
    float height = 0.06 * sin(saturate(part * 5.0) * 3.14159);

    // In the air: one after the other, away in one direction, and back later from the other side.
    bool leaves = _LifeSpot.w < 1.0;
    float gone = leaves ? saturate(_LifeSpot.w * 1.25 - own * 0.25) : 1.0 - saturate((_LifeSpot.w - 1.0) * 1.25 - own * 0.25);
    spread = smoothstep(0.0, 0.08, gone);
    float turn = (own - 0.5) * 0.5;
    float2 flight = float2(_LifeWay.x * cos(turn) - _LifeWay.z * sin(turn), _LifeWay.x * sin(turn) + _LifeWay.z * cos(turn));
    way = normalize(lerp(way, flight, spread) + float2(0.0001, 0.0));
    nod *= 1.0 - spread;
    float2 flown = flight * ((leaves ? 9.0 : -9.0) * gone * sqrt(gone));
    place = _LifeSpot.xyz + home + float3(spot.x + flown.x, height + 3.6 * gone, spot.y + flown.y);
    // Too small to see before it is out of the picture. Without a place, as in the scene view, there are none.
    size = _LifeSpot.y > 0.0 ? 1.0 - smoothstep(0.8, 1.0, gone) : 0.0;
}

/// wing: 1 or -1 at the tip of the right or left wing, which lies along the body until it flies.
void Sparrow(inout float3 p, inout float3 normal, float3 home, float own, float wing, float time)
{
    float3 place;
    float2 way;
    float nod, spread, size;
    SparrowPose(home, own, time, place, way, nod, spread, size);
    if (wing != 0.0) p = lerp(p, float3(wing * 0.2, 0.09 + 0.11 * sin(time * 50.0 + own * 6.28), 0.0), spread);
    // Bows down around its feet to peck.
    float2 bow = float2(sin(nod * 0.75), cos(nod * 0.75));
    p = float3(p.x, p.y * bow.y - p.z * bow.x, p.z * bow.y + p.y * bow.x);
    normal = float3(normal.x, normal.y * bow.y - normal.z * bow.x, normal.z * bow.y + normal.y * bow.x);
    p = LifeFace(p * size, way) + place;
    normal = LifeFace(normal, way);
}

/// The soft dark spot under a sparrow, which stays on the ground. Returns how dark it is.
float SparrowShadow(inout float3 p, float3 home, float own, float time)
{
    float3 place;
    float2 way;
    float nod, spread, size;
    SparrowPose(home, own, time, place, way, nod, spread, size);
    float height = place.y - _LifeSpot.y;
    p = LifeFace(p, way) + float3(place.x, _LifeSpot.y + 0.012, place.z);
    return saturate(1.0 - height * 1.4) * size;
}

#endif
