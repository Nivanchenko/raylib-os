#version 330

in vec2 screenPosition;

uniform vec3 uViewDirection;
uniform vec2 uProjectionScale;
uniform vec3 uLightDirection;

out vec4 finalColor;

void main()
{
    // The projection matches the perspective camera with world Y as up.
    vec3 forward = normalize(uViewDirection);
    vec3 right = normalize(cross(forward, vec3(0.0, 1.0, 0.0)));
    vec3 up = cross(right, forward);
    vec2 lens = screenPosition * uProjectionScale;
    vec3 direction = normalize(forward + lens.x * right + lens.y * up);

    vec3 horizon = vec3(0.76, 0.87, 0.96);
    vec3 zenith = vec3(0.20, 0.48, 0.80);
    vec3 belowHorizon = vec3(0.34, 0.51, 0.65);
    vec3 sky = mix(horizon, zenith, smoothstep(0.0, 0.85, direction.y));
    sky = mix(sky, belowHorizon, smoothstep(0.0, 0.70, -direction.y));

    vec3 sunDirection = normalize(uLightDirection);
    float sunAlignment = dot(direction, sunDirection);
    float halo = 0.32 * smoothstep(0.94, 1.0, sunAlignment);
    float disc = 0.0;
    float sunDepth = dot(sunDirection, forward);
    if (sunDepth > 0.1)
    {
        // Project the disc center like a world direction, then draw a circle in lens space.
        vec2 sunCenter = vec2(dot(sunDirection, right), dot(sunDirection, up)) / sunDepth;
        disc = 1.0 - smoothstep(0.031, 0.034, length(lens - sunCenter));
    }
    sky = mix(sky, vec3(1.0, 0.84, 0.59), halo);
    sky = mix(sky, vec3(1.0, 0.97, 0.81), disc);
    finalColor = vec4(sky, 1.0);
}
