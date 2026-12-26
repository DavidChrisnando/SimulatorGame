// How the animals and the vehicles that pass by move. Only sums, without anything that belongs to Unity. The phone moves every
// point by itself from the time, and AnimalLife.cs only says when they are there. Include CozyLight.hlsl before this file.
#ifndef HOTEL_JURAGAN_LIVING_THINGS
#define HOTEL_JURAGAN_LIVING_THINGS

// AnimalLife.cs and TrafficLife.cs set these. In the scene view all are 0: the birds sit and the chickens walk.
// A flight goes from 0, where it sits, to 1, out of sight, and on to 2, which is its place again.
float4 _AnimalFlight; // The flights. x: doves, y: swallows, z: the egret. w: the gecko, from 0 to 1.
float4 _AnimalState;  // x: the chickens. 0 is on the grass, 1 is under a roof, and 2 is back. y: dragonflies, from 0 to 1.
float4 _AnimalFlock;  // x: how far the evening flock has come, from 0 to 1. y: its height. z: its place from south to north.
float4 _TrafficLamps; // x: the headlights, from 0 to 1.

// The same as in LivingShape.cs.
#define LIVING_DOVE 1.0
#define LIVING_SWALLOW 2.0
#define LIVING_EGRET 3.0
#define LIVING_FLOCK 4.0
#define LIVING_CHICKEN 5.0
#define LIVING_CHICK 6.0
#define LIVING_CAT 7.0
#define LIVING_GECKO 8.0
#define LIVING_DRAGONFLY 9.0
#define LIVING_VEHICLE 10.0

#define PART_HEAD 1.0
#define PART_WING 2.0
#define PART_LEG 3.0
#define PART_TAIL 4.0
#define PART_SPOT 5.0
#define PART_WHEEL 6.0
#define PART_LAMP 7.0
#define PART_GLOW 8.0

#define LIVING_PI 3.14159265

bool IsPart(float number, float which)
{
    return abs(number - which) < 0.5;
}

/// Looks random, from 0 to 1, but is always the same for the same number.
float LivingChance(float number)
{
    float v = frac(number * 0.1031);
    v *= v + 33.33;
    v *= v + v;
    return frac(v);
}

float2 LivingChance2(float number)
{
    return float2(LivingChance(number), LivingChance(number + 57.0)) - 0.5;
}

/// Turns something around the upright axis, so that its front looks this way.
float3 LivingFace(float3 v, float2 way)
{
    return float3(v.x * way.y + v.z * way.x, v.y, v.z * way.y - v.x * way.x);
}

/// Leans the front down (more than 0) or up around a level axis at this height (x) and place from back to front (y).
void LivingLean(inout float3 v, inout float3 normal, float2 axis, float angle)
{
    float s = sin(angle), c = cos(angle);
    float2 from = v.yz - axis;
    v.yz = axis + float2(from.x * c - from.y * s, from.y * c + from.x * s);
    normal.yz = float2(normal.y * c - normal.z * s, normal.z * c + normal.y * s);
}

void LivingTurn(inout float3 v, inout float3 normal, float2 axis, float angle)
{
    float2 way = float2(sin(angle), cos(angle));
    v = LivingFace(v - float3(axis.x, 0.0, axis.y), way) + float3(axis.x, 0.0, axis.y);
    normal = LivingFace(normal, way);
}

/// 1 between two moments, with soft ends.
float LivingWhile(float now, float from, float to, float soft)
{
    return smoothstep(from, from + soft, now) * (1.0 - smoothstep(to - soft, to, now));
}

/// From 0 to 1 and back again, each a little after the other. Returns whether it is still on the way out.
bool LivingAway(float journey, float own, out float gone)
{
    bool leaves = journey < 1.0;
    gone = leaves ? saturate(journey * 1.3 - own * 0.3) : 1.0 - saturate((journey - 1.0) * 1.3 - own * 0.3);
    return leaves;
}

/// An open wing goes up and down from the body. The mesh has it folded, and "open" is where the point is in the air.
void LivingWing(inout float3 v, inout float3 normal, float3 open, float spread, float lift)
{
    float along = abs(open.x);
    float bent = lift * (0.6 + along * 1.1); // The tips move further.
    float3 flying = float3(open.x * cos(bent), open.y + along * sin(bent), open.z);
    v = lerp(v, flying, spread);
    normal = normalize(lerp(normal, float3(-sign(open.x) * sin(bent), cos(bent), 0.0), spread));
}

// Birds that sit, and the flock --------------------------------------------------------------------------------------------

/// They turn their heads. Then they leave in a curve over the street, and come back in another one from the other side.
void Percher(inout float3 v, inout float3 normal, float kind, float3 home, float own, float which, float3 rest, float time)
{
    bool isDove = IsPart(kind, LIVING_DOVE), isEgret = IsPart(kind, LIVING_EGRET);
    float gone;
    bool leaves = LivingAway(isDove ? _AnimalFlight.x : isEgret ? _AnimalFlight.z : _AnimalFlight.y, own, gone);
    float spread = smoothstep(0.0, 0.05, gone);
    float rests = 1.0 - spread;

    // The curve is a part of a circle. It starts slowly, sinks a little and then climbs.
    float side = isDove ? 1.0 : -1.0;
    if (!leaves) side = -side;
    float bend = 1.75 * gone * sqrt(gone);
    float reach = isEgret ? 13.0 : isDove ? 9.0 : 11.0;
    float forth = isEgret ? 1.0 : -1.0; // The egret goes away from the hotel, the others go out over the street.
    float2 curve = reach * float2(side * (1.0 - cos(bend)), forth * sin(bend));
    float2 flying = float2(side * sin(bend), forth * cos(bend));
    if (!leaves) flying = -flying;
    float height = (isEgret ? 3.6 : 2.4) * gone * gone - (isEgret ? 0.0 : 0.15) * sin(min(gone * 4.0, 1.0) * LIVING_PI);

    // Each looks a little elsewhere, and turns its head every few seconds.
    float t = time * 0.55 + own * 31.0;
    float look = lerp(LivingChance(floor(t) + own * 17.0), LivingChance(floor(t) + 1.0 + own * 17.0), smoothstep(0.86, 1.0, frac(t))) - 0.5;
    float angle = LIVING_PI + (LivingChance(own * 91.0 + kind) - 0.5) * 1.5;
    if (isEgret) angle = 2.2 + own;
    float2 way = normalize(lerp(float2(sin(angle), cos(angle)), flying, spread) + float2(0.0001, 0.0));

    if (IsPart(which, PART_HEAD))
    {
        if (isEgret)
        {
            // Stands still for a long time, and then strikes at something in the grass.
            float now = frac(time * 0.07 + own);
            LivingLean(v, normal, rest.xy, rests * 1.5 * LivingWhile(now, 0.7, 0.8, 0.02) + spread * 0.5);
        }
        LivingTurn(v, normal, float2(0.0, rest.y), rests * look * (isEgret ? 1.0 : 2.4));
    }
    else if (IsPart(which, PART_WING))
    {
        float pace = isEgret ? 7.0 : isDove ? 25.0 : 30.0;
        float beat = sin(time * pace + own * 6.28);
        // A swallow glides after some beats.
        float glides = isDove || isEgret ? 0.0 : smoothstep(0.1, 0.4, sin(time * 3.1 + own * 9.0));
        LivingWing(v, normal, rest, spread, lerp(0.15 + (isEgret ? 0.55 : 0.8) * beat, 0.25, glides));
    }
    else if (IsPart(which, PART_LEG)) LivingLean(v, normal, rest.xy, spread * 1.45);

    if (isDove) LivingLean(v, normal, float2(0.06, 0.0), 0.28 * rests * LivingWhile(frac(time * 0.09 + own * 0.5), 0.5, 0.56, 0.02)); // It bows and coos.
    float breath = isDove ? 1.0 + 0.02 * sin(time * 3.0 + own * 6.0) * rests : 1.0;
    float size = (isEgret ? 1.0 : 1.25) * (1.0 - smoothstep(0.88, 1.0, gone));
    float3 tilted = v * size * float3(breath, 1.0, breath);
    v = LivingFace(tilted, way) + home + float3(curve.x, height, curve.y);
    normal = LivingFace(normal, way);
}

/// A few birds that cross high over the street before sunset, on their way to where they sleep.
void Flock(inout float3 v, inout float3 normal, float3 home, float own, float which, float3 rest, float time)
{
    float beat = sin(time * 10.0 + own * 20.0);
    if (IsPart(which, PART_WING)) LivingWing(v, normal, rest, 1.0, 0.1 + 0.6 * beat * (0.35 + 0.65 * smoothstep(-0.4, 0.3, sin(time * 1.3 + own * 9.0))));
    float along = _AnimalFlock.x;
    float2 way = normalize(float2(-1.0, 0.22 * cos(along * 5.0)));
    float size = _AnimalFlock.x > 0.0 && _AnimalFlock.x < 1.0 ? 1.0 : 0.0;
    float3 drift = float3(0.25 * sin(time * 0.7 + own * 9.0), 0.12 * sin(time * 1.1 + own * 14.0) - 0.03 * beat, 0.2 * sin(time * 0.9 + own * 5.0));
    v = LivingFace(v * size, way) + home + drift + float3(lerp(27.0, -27.0, along), _AnimalFlock.y, _AnimalFlock.z + 2.2 * sin(along * 5.0));
    normal = LivingFace(normal, way);
}

// Chickens -----------------------------------------------------------------------------------------------------------------

struct ChickenPose
{
    float2 spot;
    float2 way;
    float nod;     // More than 0: the head goes down.
    float stride;  // Where the legs are in their step.
    float walks;   // From 0 to 1.
    float scratch; // The same.
    float sits;    // The same.
};

/// Walks a little, pecks, scratches or looks around, and walks on. At night and in the rain it runs to its roof and sits down.
/// rest: x and y is the place under the roof, z is how far it walks around its home.
ChickenPose Chicken(float3 home, float own, float3 rest, float time)
{
    ChickenPose pose;
    float t = time * (0.1 + 0.03 * own) + own * 37.0;
    float number = floor(t) + own * 211.0;
    float part = frac(t);
    float2 here = LivingChance2(number) * rest.z;
    float2 there = LivingChance2(number + 1.0) * rest.z;
    float2 next = LivingChance2(number + 2.0) * rest.z;
    float walked = smoothstep(0.0, 0.4, part);
    pose.spot = home.xz + lerp(here, there, walked);
    pose.way = normalize(lerp(there - here, next - there, smoothstep(0.9, 1.0, part)) + float2(0.0001, 0.0));
    pose.walks = LivingWhile(part, 0.0, 0.4, 0.05);
    pose.stride = walked * length(there - here) * 21.0;

    float mood = LivingChance(number + 5.0);
    float busy = LivingWhile(part, 0.44, 0.88, 0.03);
    float pecks = 0.75 + 0.3 * sin(part * 190.0);
    pose.scratch = mood > 0.5 && mood < 0.8 ? LivingWhile(part, 0.44, 0.62, 0.02) : 0.0;
    pose.nod = busy * (mood < 0.5 ? pecks : mood < 0.8 ? lerp(pecks, 0.35, pose.scratch) : -0.3);

    float gone;
    bool leaves = LivingAway(_AnimalState.x, own, gone);
    gone = smoothstep(0.0, 1.0, gone);
    float runs = smoothstep(0.0, 0.04, gone) * (1.0 - smoothstep(0.96, 1.0, gone));
    float2 road = rest.xy - pose.spot;
    pose.stride = lerp(pose.stride, gone * length(road) * 17.0, runs);
    pose.spot = lerp(pose.spot, rest.xy, gone);
    pose.way = normalize(lerp(pose.way, normalize(leaves ? road : -road), smoothstep(0.0, 0.04, gone)) + float2(0.0001, 0.0));
    pose.walks = max(pose.walks * (1.0 - step(0.0001, gone)), runs);
    pose.sits = smoothstep(0.97, 1.0, gone);
    pose.nod *= 1.0 - smoothstep(0.0, 0.03, gone);
    pose.scratch *= 1.0 - smoothstep(0.0, 0.03, gone);
    return pose;
}

/// chick: 0 for a grown one. Each chick has a number and follows the way that its mother went a moment ago.
void ChickenMoves(inout float3 v, inout float3 normal, float3 home, float own, float which, float3 rest, float chick, float time)
{
    ChickenPose pose = Chicken(home, own, rest, time - chick * 0.45);
    float size = chick > 0.0 ? 0.5 : 1.2;
    if (chick > 0.0)
    {
        float2 beside = LivingChance2(chick * 13.0 + floor(time * 0.4 + chick * 0.3)) * 0.36;
        float2 later = LivingChance2(chick * 13.0 + floor(time * 0.4 + chick * 0.3) + 1.0) * 0.36;
        float runs = smoothstep(0.75, 1.0, frac(time * 0.4 + chick * 0.3));
        pose.spot += lerp(beside, later, runs) * (1.0 - 0.45 * pose.sits) - pose.way * (0.2 + 0.05 * chick);
        pose.walks = max(pose.walks, LivingWhile(runs, 0.0, 1.0, 0.1) * (1.0 - pose.sits));
        pose.stride = pose.stride * 2.2 + runs * 9.0;
        pose.nod = max(pose.nod, 0.0) * (0.75 + 0.35 * sin(time * 17.0 + chick * 2.0));
    }
    if (IsPart(which, PART_SPOT))
    {
        v = LivingFace(v * size, pose.way) + float3(pose.spot.x, home.y + 0.008, pose.spot.y);
        return;
    }

    float hip = 0.17;
    float swing = sin(pose.stride);
    if (IsPart(which, PART_LEG))
    {
        float mine = v.x > 0.0 ? 1.0 : -1.0;
        float back = v.x > 0.0 ? pose.scratch * (0.5 + 0.5 * sin(time * 16.0)) : 0.0;
        LivingLean(v, normal, float2(hip, 0.0), 0.6 * swing * mine * pose.walks + 0.9 * back);
        v.y = lerp(v.y, hip - 0.02, pose.sits);
    }
    else
    {
        if (IsPart(which, PART_HEAD))
        {
            // A chicken's head jumps forward with each step, and looks to the side in between.
            v.z += 0.028 * sin(pose.stride * 2.0) * pose.walks;
            float look = LivingChance(floor(time * 1.1 + own * 9.0)) - 0.5;
            LivingTurn(v, normal, float2(0.0, 0.14), look * 1.6 * (1.0 - pose.walks) * (1.0 - saturate(abs(pose.nod) * 3.0)) * (1.0 - pose.sits));
            v.y -= 0.1 * pose.sits;
            v.z -= 0.05 * pose.sits;
        }
        LivingLean(v, normal, float2(hip, 0.0), pose.nod * 1.15);
        v.y += 0.012 * abs(swing) * pose.walks + 0.004 * sin(time * 2.4 + own * 6.0) * pose.sits;
    }
    v.y -= pose.sits * (hip - 0.045);
    v = LivingFace(v * size, pose.way) + float3(pose.spot.x, home.y, pose.spot.y);
    normal = LivingFace(normal, pose.way);
}

// A cat, a gecko and dragonflies ---------------------------------------------------------------------------------------------

/// Sleeps on the porch: breathes, flicks an ear or the end of its tail, and now and then lifts its head for a moment.
void SleepingCat(inout float3 v, inout float3 normal, float3 home, float which, float3 rest, float time)
{
    float breath = sin(time * 1.7);
    float t = time * 0.55;
    float flick = step(0.6, LivingChance(floor(t))) * sin(frac(t) * LIVING_PI * 6.0) * (1.0 - frac(t));
    float now = frac(time * 0.021 + 0.4);
    float awake = LivingWhile(now, 0.5, 0.62, 0.02);
    if (IsPart(which, PART_TAIL))
    {
        // Only the end moves. rest.z grows from 0 to 1 along the tail.
        float bend = rest.z * rest.z * (0.5 * flick + 0.25 * sin(time * 0.9));
        LivingTurn(v, normal, rest.xy, bend);
        v.y += rest.z * rest.z * 0.05 * abs(flick);
    }
    else if (IsPart(which, PART_HEAD) || IsPart(which, PART_WING))
    {
        // The two ears count as wings here.
        if (IsPart(which, PART_WING)) v.xz += (rest.z * 0.022) * float2(flick * sign(rest.x), -abs(flick));
        v.y += 0.075 * awake + 0.004 * breath;
        LivingTurn(v, normal, float2(0.12, 0.1), awake * 0.7 * sin(now * 260.0));
    }
    else
    {
        v.y *= 1.0 + 0.045 * breath;
        v.xz *= 1.0 + 0.012 * breath;
    }
    // In the mesh it looks north, and on the porch it looks at the street.
    v = float3(-v.x, v.y, -v.z) * 1.15 + home;
    normal.xz = -normal.xz;
}

/// Waits on the wall beside the lamp, and then runs a hand further.
void Gecko(inout float3 v, inout float3 normal, float3 home, float own, float which, float time)
{
    float t = time * 0.17 + own * 11.0;
    float number = floor(t) + own * 77.0;
    float part = frac(t);
    float2 here = LivingChance2(number) * float2(0.8, 0.45);
    float2 there = LivingChance2(number + 1.0) * float2(0.8, 0.45);
    float2 next = LivingChance2(number + 2.0) * float2(0.8, 0.45);
    float runs = smoothstep(0.0, 0.1, part);
    float hurry = LivingWhile(part, 0.0, 0.1, 0.02);
    float wave = v.z < 0.0 ? 1.0 : 0.35;
    v.x += wave * 0.022 * sin(v.z * 26.0 + time * 26.0) * hurry + (IsPart(which, PART_TAIL) ? 0.012 * sin(time * 2.0 + v.z * 14.0) : 0.0);
    float2 way = normalize(lerp(there - here, next - there, smoothstep(0.94, 1.0, part)) + float2(0.0001, 0.0));
    v = LivingFace(v * (1.3 * smoothstep(0.0, 1.0, _AnimalFlight.w)), way);
    normal = LivingFace(normal, way);
    // From lying on the ground to hanging on a wall that faces south.
    float2 spot = lerp(here, there, runs);
    v = float3(v.x, v.z, -v.y) + home + float3(spot, 0.0);
    normal = float3(normal.x, normal.z, -normal.y);
}

/// Stands in the air, and then it is suddenly somewhere else.
void Dragonfly(inout float3 v, inout float3 normal, float3 home, float own, float which, float time)
{
    float t = time * (0.4 + 0.12 * own) + own * 19.0;
    float number = floor(t) + own * 131.0;
    float part = frac(t);
    float3 room = float3(2.4, 0.5, 0.7);
    float3 here = room * float3(LivingChance2(number), LivingChance(number + 23.0) - 0.5).xzy;
    float3 there = room * float3(LivingChance2(number + 1.0), LivingChance(number + 24.0) - 0.5).xzy;
    float3 next = room * float3(LivingChance2(number + 2.0), LivingChance(number + 25.0) - 0.5).xzy;
    if (IsPart(which, PART_WING)) v.y += abs(v.x) * 0.35 * sin(time * 80.0 + (v.z > 0.0 ? 0.0 : 2.0));
    float2 way = normalize(lerp(there - here, next - there, smoothstep(0.85, 1.0, part)).xz + float2(0.0001, 0.0));
    float shown = smoothstep(0.0, 1.0, saturate(_AnimalState.y * 1.6 - own * 0.6));
    v = LivingFace(v * shown, way) + home + lerp(here, there, smoothstep(0.0, 0.16, part)) + 0.02 * float3(sin(time * 2.3 + own * 9.0), sin(time * 3.1), 0.0);
    normal = LivingFace(normal, way);
}

// Vehicles -----------------------------------------------------------------------------------------------------------------

/// They drive along the street, so their place on it says how far the wheels and pedals have turned.
/// home is the middle of a wheel. pull: how much a point of a leg goes with the knee (x) and with the foot (y).
/// rest: x is the radius of the wheel, or the metres in which a leg goes round. y is the size of the step. z is 1 for walking.
void Vehicle(inout float3 v, inout float3 normal, float3 home, float own, float which, float2 pull, float3 rest, float along)
{
    if (IsPart(which, PART_SPOT) || IsPart(which, PART_GLOW)) return;
    float turned = -along / max(rest.x, 0.01);
    if (IsPart(which, PART_WHEEL))
    {
        float s = sin(turned), c = cos(turned);
        v.xy = home.xy + float2(v.x * c - v.y * s, v.y * c + v.x * s);
        v.z += home.z;
        normal.xy = float2(normal.x * c - normal.y * s, normal.y * c + normal.x * s);
        return;
    }
    if (IsPart(which, PART_LEG))
    {
        float angle = turned + own * LIVING_PI;
        float2 circle = float2(cos(angle), sin(angle));
        if (rest.z > 0.5) circle.y = max(circle.y, 0.0) * 0.45; // A foot on the ground stays on it.
        v.xy += rest.y * (circle * pull.y + circle * float2(0.55, 0.6) * pull.x);
        if (rest.z > 0.5) return;
    }
    // Small bumps in the road, a little later at the back.
    v.y += 0.011 * sin(along * 5.1 + v.x * 0.9) + 0.006 * sin(along * 11.7 + v.x * 1.4);
}

/// Moves a point of whatever this is. along: the place of the object along the street, for a vehicle.
void LivingThing(inout float3 v, inout float3 normal, float4 home, float4 own, float4 rest, float along, float time)
{
    float kind = home.w;
    if (kind < LIVING_EGRET + 0.5) Percher(v, normal, kind, home.xyz, own.x, own.y, rest.xyz, time);
    else if (kind < LIVING_FLOCK + 0.5) Flock(v, normal, home.xyz, own.x, own.y, rest.xyz, time);
    else if (kind < LIVING_CHICK + 0.5) ChickenMoves(v, normal, home.xyz, own.x, own.y, rest.xyz, rest.w, time);
    else if (kind < LIVING_CAT + 0.5) SleepingCat(v, normal, home.xyz, own.y, rest.xyz, time);
    else if (kind < LIVING_GECKO + 0.5) Gecko(v, normal, home.xyz, own.x, own.y, time);
    else if (kind < LIVING_DRAGONFLY + 0.5) Dragonfly(v, normal, home.xyz, own.x, own.y, time);
    else Vehicle(v, normal, home.xyz, own.x, own.y, own.zw, rest.xyz, along);
}

/// The colour of a point, already with its light. lit: its colour. sun: the sun and the shade that it gets.
/// The soft dark spot darkens what is under it, and the glow of a headlight only makes it brighter.
half4 LivingLook(half3 lit, half cover, float which, half3 light)
{
    if (IsPart(which, PART_SPOT)) return half4(0.0, 0.0, 0.0, cover);
    if (IsPart(which, PART_GLOW)) return half4(lit * (cover * half(_TrafficLamps.x)), 0.0);
    half3 seen = CozyGrade(lit * light);
    if (IsPart(which, PART_LAMP)) seen = lerp(seen, lit * 1.5, half(_TrafficLamps.x));
    return half4(seen, 1.0);
}

#endif
