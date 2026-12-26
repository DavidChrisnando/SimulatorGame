// What people do while they stand: pet a cat, wash hands, sit, dance and so on. Like CozyWalk.hlsl, which has to come first,
// these are only sums that bend the model by the place of each point. For every move they say where the hands, the feet and the
// body are now, and CozyLimb finds the elbows and knees. WalkMotion.cs chooses the move and has the same list of numbers.
#ifndef HOTEL_JURAGAN_COZY_MOVES
#define HOTEL_JURAGAN_COZY_MOVES

#define MOVE_PET 1.0
#define MOVE_WASH 2.0
#define MOVE_SIT 3.0
#define MOVE_SLEEP 4.0
#define MOVE_DANCE 5.0
#define MOVE_SING 6.0
#define MOVE_EXERCISE 7.0
#define MOVE_STRETCH 8.0
#define MOVE_WAVE 9.0
#define MOVE_CLAP 10.0
#define MOVE_SWEEP 11.0
#define MOVE_DRINK 12.0
#define MOVE_LOOK 13.0
#define MOVE_GUITAR 14.0

// All moves repeat after this many seconds, so every rhythm in them has to fit into it a whole number of times.
#define MOVE_SECONDS 12.8

// The right half of a body at rest. The left half is its mirror image.
#define MOVE_SHOULDER float3(0.2, 0.9, 0.01)
#define MOVE_HAND float3(0.355, 0.51, 0.05)
#define MOVE_HIP float3(0.09, 0.5, 0.0)
#define MOVE_FOOT float3(0.09, 0.08, 0.0)

/// A turn from one direction to another, the shortest way. Both have the length 1.
float4 CozyArc(float3 from, float3 to)
{
    return normalize(float4(cross(from, to), 1.0001 + dot(from, to)));
}

float3 CozyTurn(float3 v, float4 turn)
{
    return v + 2.0 * cross(turn.xyz, cross(turn.xyz, v) + turn.w * v);
}

/// Only a part of a turn, for the points around a joint.
float4 CozyPart(float4 turn, float part)
{
    return normalize(float4(turn.xyz * part, lerp(1.0, turn.w, part)));
}

/// Moves an arm or a leg, so its end comes to "goal". It bends in the middle, towards "bend". Longer ways stretch it a little.
/// Gives back how far the upper part points forwards.
float CozyLimb(inout float3 p, inout float3 normal, float3 top, float3 end, float3 goal, float3 bend, float weight, float low, float stretch)
{
    float3 straight = end - top;
    float whole = length(straight);
    straight /= whole;
    float3 way = goal - top;
    float reach = max(length(way), 0.04);
    way /= reach;
    float longer = max(stretch, reach / whole);
    float part = whole * 0.5 * longer;
    float along = min(reach * 0.5 / part, 1.0);
    float3 aside = normalize(bend - way * dot(bend, way));
    float3 upper = way * along + aside * sqrt(1.0 - along * along);
    float3 lower = way * along - aside * sqrt(1.0 - along * along);

    float4 turn = CozyPart(CozyArc(straight, upper), weight);
    p += straight * max(dot(p - top, straight), 0.0) * (longer - 1.0) * weight;
    p = top + CozyTurn(p - top, turn);
    normal = CozyTurn(normal, turn);
    turn = CozyPart(CozyArc(upper, lower), weight * low);
    float3 joint = top + upper * part;
    p = joint + CozyTurn(p - joint, turn);
    normal = CozyTurn(normal, turn);
    return saturate(upper.z);
}

/// 1 between two moments, with a soft start and end.
float CozyHold(float t, float from, float to, float soft)
{
    return smoothstep(from, from + soft, t) - smoothstep(to - soft, to, t);
}

/// Goes up and down between -1 and 1 this often in the whole time.
float CozyBeat(float t, float often)
{
    return sin(t * often * 6.28318 / MOVE_SECONDS);
}

/// rest: the point before anything moved it. p: the same point with the breath of CozyWalk.
/// move: which one, how much of it (0 to 1), the seconds in it (0 to 12.8), and only for sleep the height of the eyes.
/// walk: the same as for CozyWalk, but the last number tells how broad the body is, so no part of it moves along with the arms:
/// 0 slim, 1 broad below the sleeves, 2 broad, 3 broad with tools at the belt. WalkMotion.cs knows who is who.
void CozyMove(float3 rest, inout float3 p, inout float3 normal, float4 walk, float4 move)
{
    float which = move.x, t = move.z;
    float much = move.y * move.y * (3.0 - 2.0 * move.y);
    float side = rest.x < 0.0 ? -1.0 : 1.0;
    float right = side > 0.0 ? 1.0 : 0.0;

    // Where the right or left half goes. Across the body x is below 0. The hands move along with the body, the feet don't.
    float3 hand = MOVE_HAND, elbow = float3(0.6, -0.3, -0.6);
    float3 foot = MOVE_FOOT, knee = float3(0.25, 0.0, 1.0);
    float3 body = float3(0.0, 0.0, 0.0);  // How far the hips move.
    float3 lean = float3(0.0, 0.0, 0.0);  // Of the back: forwards, turned to its left, to its right.
    float3 head = float3(0.0, 0.0, 0.0);  // The same for the head.
    float tall = 0.0;                     // Longer legs, for seats that are high for these short people.

    if (which == MOVE_PET)
    {
        // Squats with one hand on the knee. The other strokes from the head of the cat to its back, a bit higher on the way back.
        float stroke = CozyBeat(t, 8.0), back = CozyBeat(t + 0.4, 8.0);
        body = float3(0.0, -0.21, -0.05);
        lean = float3(0.42 + 0.03 * stroke, 0.12, 0.06);
        head = float3(0.05, 0.05 * stroke, 0.14 + 0.05 * CozyBeat(t, 2.0));
        foot += float3(0.045, 0.0, right > 0.5 ? -0.06 : 0.04);
        knee = float3(0.55, 0.0, 1.0);
        hand = right > 0.5 ? float3(0.12 + 0.07 * stroke, 0.58 + 0.04 * back, 0.36 + 0.09 * stroke) : float3(0.2, 0.62, 0.24);
    }
    else if (which == MOVE_WASH)
    {
        // The hands rub each other, and turn around each other now and then.
        float rub = side * CozyBeat(t, 16.0), around = side * CozyBeat(t + 0.2, 16.0);
        float more = CozyHold(frac(t / 6.4) * 6.4, 3.0, 5.6, 0.5);
        lean = float3(0.16, 0.03 * CozyBeat(t, 4.0), 0.03 * CozyBeat(t, 2.0));
        head = float3(0.2, 0.0, 0.05 * CozyBeat(t, 2.0));
        hand = float3(0.045, 0.85 + 0.035 * around * more + side * 0.012, 0.31 + 0.045 * rub);
    }
    else if (which == MOVE_SIT)
    {
        // The seat is 0.45 high. The hands lie on the knees, the feet swing to and fro in turn, and the head looks around.
        float swings = side * CozyBeat(t, 8.0);
        body = float3(0.0, 0.03, 0.0);
        lean = float3(0.03 * CozyBeat(t, 2.0), 0.0, 0.03 * CozyBeat(t, 1.0));
        head = float3(0.07 * CozyBeat(t, 4.0), 0.4 * CozyBeat(t, 2.0), 0.13 * CozyBeat(t + 0.8, 4.0));
        foot = float3(0.095, 0.14 + 0.05 * swings * swings, 0.27 + 0.12 * swings);
        knee = float3(0.1, 0.8, 1.0);
        tall = 0.45;
        hand = float3(0.13, 0.62, 0.29);
    }
    else if (which == MOVE_SLEEP)
    {
        // On the back with both hands on the belly, which goes up and down slowly.
        float breath = CozyBeat(t, 3.0);
        hand = float3(0.07, 0.68 + side * 0.035, 0.225 + 0.012 * breath);
        elbow = float3(1.0, -0.2, 0.1);
        foot += float3(0.03, 0.0, 0.0);
        head = float3(0.02 * breath, 0.0, 0.16);
        p.z += 0.022 * breath * smoothstep(0.5, 0.65, rest.y) * (1.0 - smoothstep(0.8, 0.95, rest.y)) * saturate(rest.z * 8.0);
    }
    else if (which == MOVE_DANCE)
    {
        // Joget: the hips go from side to side, the arms wave in front, and the free foot taps along.
        float sway = CozyBeat(t, 8.0), twice = CozyBeat(t + 0.2, 16.0);
        float turns = CozyBeat(t, 2.0);
        body = float3(0.065 * sway, -0.03 + 0.022 * twice, 0.0);
        lean = float3(0.05, 0.22 * sway, -0.13 * sway);
        head = float3(0.05 * twice, 0.12 * turns, 0.13 * sway);
        foot += float3(0.02, 0.075 * saturate(-side * sway), 0.07 * saturate(-side * sway));
        hand = float3(0.25 + 0.05 * twice, 0.88 + side * 0.14 * sway + 0.05 * turns * side, 0.27 + 0.04 * side * twice);
        elbow = float3(1.0, -0.5, -0.3);
    }
    else if (which == MOVE_SING)
    {
        // One hand holds the microphone. The other goes out to the people on the long notes.
        float sway = CozyBeat(t, 4.0);
        float note = CozyHold(frac(t / 6.4) * 6.4, 1.6, 5.2, 0.9);
        body = float3(0.035 * sway, -0.01, 0.0);
        lean = float3(0.04 - 0.12 * note, 0.12 * sway, 0.07 * sway);
        head = float3(-0.1 * note, 0.06 * sway, 0.09 * sway);
        foot.x += 0.02;
        hand = right > 0.5 ? float3(0.04, 1.05, 0.33)
            : lerp(float3(0.2, 0.72, 0.2), float3(0.5, 1.0 + 0.05 * CozyBeat(t, 8.0), 0.22), note);
        elbow = float3(1.0, -0.7, -0.1);
    }
    else if (which == MOVE_EXERCISE)
    {
        // Senam. First the arms go up and out with bent knees, then the body bends to one side and the other.
        float bends = CozyHold(t, 6.4, 12.8, 0.5);
        float up = 0.5 - 0.5 * cos(t * 4.0 * 6.28318 / MOVE_SECONDS);
        float over = CozyBeat(t, 4.0) * bends;
        body = float3(-0.05 * over, -0.11 * (1.0 - up) * (1.0 - bends), 0.0);
        lean = float3(0.0, 0.0, 0.34 * over);
        head = float3(-0.08 * up * (1.0 - bends), 0.0, 0.1 * over);
        foot.x += 0.05;
        knee = float3(0.7, 0.0, 1.0);
        float3 pumps = lerp(float3(0.56, 0.86, 0.06), float3(0.34, 1.32, 0.05), up);
        // Bending over, the upper arm reaches along and the lower hand rests at the hip.
        float3 reaches = lerp(float3(0.27, 0.62, 0.06), float3(0.33, 1.32, 0.05), smoothstep(-0.6, 0.6, -side * CozyBeat(t, 4.0)));
        hand = lerp(pumps, reaches, bends);
        elbow = float3(1.0, 0.0, -0.4);
    }
    else if (which == MOVE_STRETCH)
    {
        // Both arms far up on the toes, slowly to both sides, and down again.
        float once = frac(t / 6.4) * 6.4;
        float up = CozyHold(once, 0.0, 5.6, 1.3);
        float over = CozyHold(once, 1.4, 3.3, 0.8) - CozyHold(once, 2.9, 4.8, 0.8);
        body = float3(-0.03 * over, 0.035 * up, 0.0);
        lean = float3(-0.1 * up, 0.0, 0.2 * over);
        head = float3(-0.16 * up, 0.0, 0.08 * over);
        foot.y += 0.035 * up;
        hand = lerp(float3(0.3, 0.6, 0.16), float3(0.31, 1.4, 0.0), up);
        elbow = float3(1.0, 0.2, 0.3);
    }
    else if (which == MOVE_WAVE)
    {
        float waves = CozyBeat(t, 20.0);
        lean = float3(0.02, 0.0, -0.05);
        head = float3(0.0, 0.0, 0.1 + 0.03 * CozyBeat(t, 10.0));
        if (right > 0.5) hand = float3(0.43 + 0.075 * waves, 1.22 - 0.02 * waves * waves, 0.12);
        elbow = float3(1.0, -0.8, 0.0);
    }
    else if (which == MOVE_CLAP)
    {
        float open = 0.5 + 0.5 * CozyBeat(t + 0.2, 16.0); // On every second beat of the music.
        body.y = -0.012 * open;
        lean = float3(0.04, 0.0, 0.03 * CozyBeat(t, 5.0));
        head = float3(0.04 * open, 0.0, 0.07 * CozyBeat(t, 5.0));
        hand = float3(0.05 + 0.18 * open, 0.87, 0.31 - 0.04 * open);
        elbow = float3(1.0, -0.6, 0.0);
    }
    else if (which == MOVE_SWEEP)
    {
        // Long strokes across the front, with the left hand on top of the broom. HandThings.cs has the same numbers for the broom.
        float stroke = CozyBeat(t, 8.0);
        body = float3(0.03 * stroke, -0.03 - 0.025 * stroke, 0.0);
        lean = float3(0.2, -0.1 * stroke, 0.04);
        head = float3(0.14, 0.08 * stroke, 0.0);
        foot += float3(0.03, 0.0, side * -0.05);
        hand = right > 0.5 ? float3(0.05 + 0.08 * stroke, 0.61, 0.33) : float3(0.02 + 0.03 * stroke, 0.87, 0.21);
        elbow = float3(1.0, -0.4, -0.3);
    }
    else if (which == MOVE_DRINK)
    {
        // The cup waits in front of the chest and comes to the mouth twice. HandThings.cs has the same numbers for the glass.
        float sip = CozyHold(frac(t / 6.4) * 6.4, 1.6, 4.0, 0.7);
        lean = float3(0.02 - 0.07 * sip, 0.0, 0.03 * CozyBeat(t, 2.0));
        head = float3(-0.13 * sip, 0.12 * CozyBeat(t, 1.0) * (1.0 - sip), 0.0);
        if (right > 0.5) hand = lerp(float3(0.16, 0.76, 0.29), float3(0.04, 1.08, 0.275), sip);
        elbow = float3(1.0, -0.7, 0.0);
    }
    else if (which == MOVE_LOOK)
    {
        // Looks to one side and the other, with a hand on the hip.
        float once = frac(t / 6.4) * 6.4;
        float turns = CozyHold(once, 0.2, 2.9, 0.7) - CozyHold(once, 3.1, 6.0, 0.8);
        body.x = 0.03 * turns;
        lean = float3(0.0, 0.12 * turns, 0.02 * turns);
        head = float3(-0.04, 0.55 * turns, 0.05 * turns);
        if (right > 0.5) hand = float3(0.27, 0.63, 0.06);
        elbow = float3(1.0, 0.0, -0.6);
    }
    else if (which == MOVE_GUITAR)
    {
        // The guitar of the street stands still in front of the belly, so the hands do not follow the small sway.
        // The right hand picks at the strings on each beat, and the left one goes to another place on the neck.
        float sway = CozyBeat(t, 4.0), picks = CozyBeat(t, 32.0), along = CozyBeat(t, 2.0) + 0.4 * CozyBeat(t, 6.0);
        body = float3(0.015 * sway, 0.0, 0.0);
        lean = float3(0.05, 0.0, 0.02 * sway);
        head = float3(0.1 + 0.03 * CozyBeat(t, 16.0), -0.12 + 0.14 * CozyBeat(t, 1.0), 0.09 * sway);
        foot.x += 0.015;
        hand = right > 0.5 ? float3(0.05 + 0.012 * picks, 0.71 + 0.035 * picks, 0.275) : float3(0.33 + 0.035 * along, 0.8 + 0.012 * along, 0.225);
        hand.x -= side * 0.02 * sway;
        elbow = right > 0.5 ? float3(1.0, -0.3, -0.5) : float3(0.7, -1.0, -0.1);
    }

    // Someone with a bag at the hip keeps the left hand on it.
    float holds = walk.z == WALK_BAG && side < 0.0 ? 0.0 : 1.0;
    hand = lerp(MOVE_HAND, hand, much * holds);
    foot = lerp(MOVE_FOOT, foot, much);
    body *= much;
    lean *= much;
    head *= much;

    // The same arm as in CozyWalk.
    float outside = side * rest.x;
    float edge = lerp(0.018, 0.055, smoothstep(0.7, 0.8, rest.y));
    float arm = smoothstep(-edge, edge, outside - max(0.155 + (0.82 - rest.y) * 0.34, 0.205));
    if (walk.w > 0.5)
    {
        float soft = 0.008;
        float border = max(0.155 + (0.82 - rest.y) * 0.34, 0.205) + (rest.y < (walk.w < 1.5 ? 0.665 : 0.72) ? 0.035 : 0.0);
        border = min(border, 0.27);
        if (walk.w > 2.5 && rest.y < 0.545)
        {
            border = 0.3017 - 0.2 * (rest.z - 0.045); // Just between the bag of tools and the hand.
            soft = 0.0012;
        }
        if (rest.y < 0.72) arm = smoothstep(-soft, soft, outside - border);
    }
    arm *= (1.0 - smoothstep(0.9, 0.98, rest.y)) * smoothstep(-0.14, -0.1, rest.z);

    // Everything is worked out for the right half.
    p.x *= side;
    normal.x *= side;
    CozyLimb(p, normal, MOVE_SHOULDER, MOVE_HAND, hand, elbow, arm, 1.0 - smoothstep(WALK_ELBOW - 0.07, WALK_ELBOW + 0.06, rest.y), 1.0);

    float2 away = float2(outside - 0.09, rest.z);
    float leg = rest.y < 0.085 ? 1.0 : 1.0 - smoothstep(0.012, 0.03, dot(away, away));
    leg *= (1.0 - smoothstep(0.42, 0.57, rest.y)) * (1.0 - arm);
    float3 sole = p + foot - MOVE_FOOT;
    float3 soleNormal = normal;
    float3 hips = float3(side * body.x, body.yz);
    float level = CozyLimb(p, normal, MOVE_HIP, MOVE_FOOT, foot - hips, knee, leg, 1.0 - smoothstep(0.24, 0.34, rest.y), 1.0 + tall * much);

    // Shirts and skirts lie on the legs instead of going through them.
    float hem = (1.0 - leg) * (1.0 - arm) * (1.0 - smoothstep(0.42, 0.6, rest.y)) * level * level;
    float front = smoothstep(-0.08, 0.1, rest.z);
    float hangs = 1.0 - smoothstep(0.2, 0.33, rest.y); // A long skirt still hangs down in front of the legs.
    p.y = lerp(p.y, max(p.y, lerp(0.45, 0.6, front)), hem * (1.0 - hangs));
    p.z += lerp(0.04, 0.2, hangs) * front * hem;
    p.x *= side;
    normal.x *= side;

    if (which == MOVE_SLEEP) p.z *= 1.0 - 0.5 * much * (1.0 - leg) * (1.0 - arm) * (1.0 - smoothstep(0.35, 0.62, rest.y)); // The cloth sinks.

    // The back leans over the hips, and the head over the neck.
    float top = max(smoothstep(0.42, 0.62, rest.y), arm);
    float above = smoothstep(0.96, 1.08, rest.y);
    float4 turn = CozyPart(normalize(float4(0.5 * head.x, 0.5 * head.y, -0.5 * head.z, 1.0)), above);
    p = float3(0.0, 1.0, 0.0) + CozyTurn(p - float3(0.0, 1.0, 0.0), turn);
    normal = CozyTurn(normal, turn);
    turn = CozyPart(normalize(float4(0.5 * lean.x, 0.5 * lean.y, -0.5 * lean.z, 1.0)), top);
    p = float3(0.0, 0.5, 0.0) + CozyTurn(p - float3(0.0, 0.5, 0.0), turn) + body;
    normal = CozyTurn(normal, turn);

    // Shoes stay flat.
    float shoe = leg * (1.0 - smoothstep(0.09, 0.14, rest.y));
    sole.x *= side;
    soleNormal.x *= side;
    p = lerp(p, sole, shoe);
    normal = lerp(normal, soleNormal, shoe);

    if (which == MOVE_SLEEP)
    {
        // Closes the eyes, for those whose height is known.
        float eye = rest.y - move.w;
        float2 across = float2((outside - 0.092) / 0.05, eye / 0.055);
        float lid = much * smoothstep(0.17, 0.19, rest.z) * (move.w > 0.0 && dot(across, across) < 1.6 ? 1.0 : 0.0);
        p.y -= 0.86 * eye * lid;
        // Turns around and lies down. The place of the object is under the head, and the feet are behind it, like the models that
        // end in "_Sleep". Arms and legs lie a little lower than the head on its pillow.
        float back = 0.13 + 0.11 * smoothstep(0.85, 1.1, rest.y) - 0.05 * (1.0 - smoothstep(0.1, 0.6, rest.y));
        float2 around = float2(sin(3.14159 * much), cos(3.14159 * much));
        float2 down = float2(sin(1.5708 * much), cos(1.5708 * much));
        p.xz = float2(p.x * around.y + p.z * around.x, p.z * around.y - p.x * around.x);
        normal.xz = float2(normal.x * around.y + normal.z * around.x, normal.z * around.y - normal.x * around.x);
        p.yz = float2(p.y * down.y - p.z * down.x, p.z * down.y + p.y * down.x);
        normal.yz = float2(normal.y * down.y - normal.z * down.x, normal.z * down.y + normal.y * down.x);
        p.y += back * much;
        p.z -= 1.3 * much;
    }
    p.y = max(p.y, 0.0); // The ground, or the mattress.
}

#endif
