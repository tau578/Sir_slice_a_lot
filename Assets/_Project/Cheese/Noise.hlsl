#ifndef SLICE_A_LOT_NOISE
#define SLICE_A_LOT_NOISE

// Smooth random bumps for the clay and the cheese. The slope comes from the formula together with the value:
// taking it from three more points cost a browser on integrated graphics most of the frame.

// The random values in the corners of a cell: four below, four above; in each x goes first, then y.
void NoiseCorners(float3 cell, out float4 below, out float4 above)
{
    float3 p0 = frac(cell * 0.3183099 + 0.1) * 17.0, p1 = frac((cell + 1.0) * 0.3183099 + 0.1) * 17.0;
    float4 x = float4(p0.x, p1.x, p0.x, p1.x), y = float4(p0.y, p0.y, p1.y, p1.y), xy = x * y, sum = x + y;
    below = frac(xy * p0.z * (sum + p0.z));
    above = frac(xy * p1.z * (sum + p1.z));
}

/// The value, from 0 to 1.
float Noise(float3 x)
{
    float3 f = frac(x);
    f = f * f * (3.0 - 2.0 * f);
    float4 below, above;
    NoiseCorners(floor(x), below, above);
    float4 level = lerp(below, above, f.z);
    float2 row = lerp(level.xz, level.yw, f.x);
    return lerp(row.x, row.y, f.y);
}

/// xyz: the slope, w: the value.
float4 NoiseSlope(float3 x)
{
    float3 f = frac(x), u = f * f * (3.0 - 2.0 * f), rise = 6.0 * f * (1.0 - f);
    float4 below, above;
    NoiseCorners(floor(x), below, above);
    float4 level = lerp(below, above, u.z), up = above - below;
    float2 row = lerp(level.xz, level.yw, u.x), along = level.yw - level.xz, upRow = lerp(up.xz, up.yw, u.x);
    return float4(rise * float3(lerp(along.x, along.y, u.y), row.y - row.x, lerp(upRow.x, upRow.y, u.y)), lerp(row.x, row.y, u.y));
}

#endif
