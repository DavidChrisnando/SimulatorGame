// How people move in Hotel Juragan. Their models have no bones, so the phone swings the legs and arms itself, by the place of
// each point in the model. Only sums, without anything that belongs to Unity, like CozyLight.hlsl. CozyLit.shader uses it in
// every pass, so the shadow walks along. WalkMotion.cs works out the numbers.
#ifndef HOTEL_JURAGAN_COZY_WALK
#define HOTEL_JURAGAN_COZY_WALK

// Measured in Jiliani's models, in metres above the ground. All of them are built the same way.
#define WALK_HIP 0.55
#define WALK_KNEE 0.32
#define WALK_SHOULDER 0.9
#define WALK_ELBOW 0.72

// What someone wears, or does: the third number of "walk". Trousers are 0. The same list is in WalkMotion.cs.
#define WALK_SKIRT 1.0
#define WALK_BAG 2.0 // At the left hip, so the left hand stays there.
#define WALK_SITS 3.0

/// Turns a point or a direction forwards: what hangs down goes to the front.
void WalkSwing(inout float3 p, float height, float angle)
{
    float s = sin(angle), c = cos(angle), y = p.y - height;
    p = float3(p.x, height + y * c + p.z * s, p.z * c - y * s);
}

/// walk: where in the step (0 to 1), how far the legs swing (radians), what they wear, how much the arms carry (0 to 1).
/// body: how far it leans forwards and to its own right side (radians), then breathing and shifting weight (-1 to 1).
void CozyWalk(inout float3 p, inout float3 normal, float4 walk, float4 body)
{
    if (walk.z > 2.5)
    {
        // Sitting or asleep: only the breath. The seat and the mattress are at 0.
        p.y += 0.007 * body.z * saturate(p.y * 4.0);
        return;
    }

    float swing = walk.y;
    float stride = sin(walk.x * 6.2832);
    float passing = cos(walk.x * 6.2832); // 1 while the right foot passes the other in the air, -1 for the left one.
    float feet = saturate(p.y * 2.0);  // 0 at the ground, so the feet stay where they are.
    float side = p.x < 0.0 ? -1.0 : 1.0;

    // Everything outside a slanting line is an arm, but not a bag on the back. At the shoulder it starts softly, so the shirt
    // moves along a little instead of tearing.
    float edge = lerp(0.018, 0.055, smoothstep(0.7, 0.8, p.y));
    float arm = smoothstep(-edge, edge, side * p.x - max(0.155 + (0.82 - p.y) * 0.34, 0.205));
    arm *= (1.0 - smoothstep(0.9, 0.98, p.y)) * smoothstep(-0.14, -0.1, p.z);

    if (swing > 0.0)
    {
        // Close to the middle of a leg everything belongs to that leg. The hem of a shirt or skirt follows softly.
        float2 away = float2(side * p.x - 0.09, p.z);
        float leg = p.y < 0.085 ? 1.0 : 1.0 - smoothstep(0.012, 0.03, dot(away, away));
        float which = clamp(p.x / lerp(0.16, 0.02, leg), -1.0, 1.0);
        float down = (1.0 - smoothstep(WALK_HIP - 0.13, WALK_HIP + 0.02, p.y)) * (1.0 - arm);
        float loose = lerp(walk.z == WALK_SKIRT ? 0.3 : 0.55, 1.0, leg);

        // The foot that comes forward is lifted.
        float lift = saturate(which * passing) * leg * swing;
        float knee = -1.5 * lift * (1.0 - smoothstep(WALK_KNEE - 0.05, WALK_KNEE + 0.05, p.y));
        float hip = (which * swing * stride + 0.35 * lift) * loose * down;
        WalkSwing(p, WALK_KNEE, knee);
        WalkSwing(p, WALK_HIP, hip);
        WalkSwing(normal, 0.0, knee + hip);

        // The body sinks a little between two steps and rises over each foot.
        p.y -= 0.3 * WALK_HIP * (1.0 - cos(swing * stride));
        p.y += 0.03 * swing * abs(passing) * feet;
        // Soles stay flat on the ground.
        p.y = max(p.y, 0.0);
    }

    // Arms swing against the legs, more bent while hurrying. With something in both hands they are held to the front.
    float free = (1.0 - 0.9 * walk.w) * (walk.z == WALK_BAG && side < 0.0 ? 0.12 : 1.0);
    float fore = arm * ((0.5 - 0.3 * side * stride) * swing * free + 0.55 * walk.w) * (1.0 - smoothstep(WALK_ELBOW - 0.07, WALK_ELBOW + 0.07, p.y));
    float upper = arm * ((0.03 - side * stride * 0.75) * swing * free + 0.75 * walk.w);
    WalkSwing(p, WALK_ELBOW, fore);
    WalkSwing(p, WALK_SHOULDER, upper);
    WalkSwing(normal, 0.0, fore + upper);
    p.x -= side * 0.32 * arm * walk.w * max(p.z, 0.0); // The hands come closer together around it.

    // The body above the hips leans, waddles a little over the foot that stands, breathes and shifts its weight.
    float top = max(smoothstep(0.42, 0.62, p.y), arm);
    p.x += (0.018 * body.w - 0.035 * swing * passing) * feet;
    p.y += 0.008 * body.z * top;
    p.z *= 1.0 + 0.018 * body.z * top * (1.0 - smoothstep(0.85, 1.0, p.y));
    float bow = -body.x * top;
    WalkSwing(p, 0.5, bow);
    WalkSwing(normal, 0.0, bow);
    float roll = (body.y + 0.022 * body.w - 0.09 * swing * passing) * top;
    p.xy += float2(p.y - 0.5, -p.x) * roll;
    normal.xy += float2(normal.y, -normal.x) * roll;
}

#endif
