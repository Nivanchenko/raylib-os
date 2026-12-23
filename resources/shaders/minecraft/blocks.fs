#version 330

in vec3 worldPosition;
in vec4 baseColor;

uniform vec3 uLightDirection;
uniform vec3 uCameraPosition;
uniform int uMaterial;
uniform float uTime;

out vec4 finalColor;

float hashCell(vec3 cell)
{
    vec3 p = fract(cell * 0.1031);
    p += dot(p, p.yxz + 33.33);
    return fract((p.x + p.y) * p.z);
}

float soilGrain(vec3 position)
{
    // Deterministic world-space grain stays attached to the voxel.
    float fineGrain = hashCell(floor(position * 12.0));
    float broadGrain = hashCell(floor(position * 3.0));
    return 0.88 + 0.20 * fineGrain + 0.06 * broadGrain;
}

vec3 waterSurface(vec3 base, vec3 lighting, vec3 sun)
{
    // Both phases span the entire surface, including joints between blocks.
    vec2 primary = vec2(0.94, 0.34);
    vec2 crossing = vec2(-0.50, 0.87);
    float longWave = dot(worldPosition.xz, primary) * 3.8 - uTime * 1.55;
    float shortWave = dot(worldPosition.xz, crossing) * 7.6 + uTime * 2.25;
    float brightness = 0.99 + 0.10 * sin(longWave) + 0.05 * sin(shortWave);

    vec2 slope = 0.09 * cos(longWave) * primary + 0.04 * cos(shortWave) * crossing;
    vec3 rippleNormal = normalize(vec3(-slope.x, 1.0, -slope.y));
    vec3 view = normalize(uCameraPosition - worldPosition);
    float grazing = pow(1.0 - clamp(dot(view, rippleNormal), 0.0, 1.0), 4.0);
    vec3 waterColor = mix(base * lighting * brightness, vec3(0.37, 0.57, 0.70), 0.38 * grazing);

    float alignment = max(dot(reflect(-sun, rippleNormal), view), 0.0);
    float glint = 0.10 * pow(alignment, 14.0) + 0.48 * pow(alignment, 85.0);
    return waterColor + vec3(1.0, 0.86, 0.56) * glint;
}

void main()
{
    vec3 normal = normalize(cross(dFdx(worldPosition), dFdy(worldPosition)));
    if (!gl_FrontFacing) normal = -normal;

    vec3 sunDirection = normalize(uLightDirection);
    float diffuse = max(dot(normal, sunDirection), 0.0);
    float skyExposure = 0.5 + 0.5 * normal.y;
    vec3 lighting = vec3(0.45, 0.47, 0.53)
        + vec3(0.15, 0.18, 0.23) * skyExposure
        + vec3(0.52, 0.43, 0.31) * diffuse;
    vec3 materialColor = baseColor.rgb;
    float detail = 1.0;

    if (uMaterial == 1)
    {
        detail = soilGrain(worldPosition);
    }
    else if (uMaterial == 2)
    {
        if (normal.y > 0.5)
        {
            finalColor = vec4(waterSurface(materialColor, lighting, sunDirection), 1.0);
            return;
        }
        detail = 0.90;
    }
    else if (uMaterial == 3)
    {
        // Long fibers run along Y; X/Z affect their phase and local variation.
        vec2 fiberCell = floor(worldPosition.xz * 2.0);
        float fiberOffset = (hashCell(vec3(fiberCell.x, 0.0, fiberCell.y)) - 0.5) * 1.2;
        float fibers = 0.5 + 0.5 * sin(worldPosition.y * 8.0 + fiberOffset);
        float knots = hashCell(floor(worldPosition * 5.0));
        detail = 0.82 + 0.21 * fibers + 0.05 * knots;
    }
    else if (uMaterial == 4)
    {
        float edge = 0.78 + 0.13 * hashCell(floor(worldPosition * 15.0 * vec3(1.0, 0.0, 1.0)));
        bool grass = normal.y > 0.5 || (abs(normal.y) < 0.5 && fract(worldPosition.y) > edge);
        if (grass)
        {
            float blades = hashCell(floor(worldPosition * 18.0));
            float patches = hashCell(floor(worldPosition * 4.0));
            detail = 0.82 + 0.18 * blades + 0.20 * patches;
        }
        else
        {
            materialColor = vec3(134.0, 91.0, 55.0) / 255.0;
            detail = soilGrain(worldPosition);
        }
    }
    else if (uMaterial == 5)
    {
        // Offset toward the voxel so exact face coordinates sample its interior.
        vec3 leafPosition = worldPosition - 0.001 * normal;
        float clusters = hashCell(floor(leafPosition * 6.0));
        float veins = hashCell(floor(leafPosition * 17.0));
        materialColor = mix(baseColor.rgb * 0.72, baseColor.rgb * vec3(1.35, 1.25, 0.86), clusters);
        detail = 0.88 + 0.20 * veins;
    }
    else
    {
        discard;
    }

    finalColor = vec4(materialColor * detail * lighting, 1.0);
}
