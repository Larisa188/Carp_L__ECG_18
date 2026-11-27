#version 330 core

in vec3 vColor;
in vec2 vUV;
in vec3 vLocalPos;

uniform bool uShowUV;
uniform float uTime;

uniform float uSeaLevel;
uniform float uNoiseScale;
uniform float uCloudOpacity;
uniform float uCloudSpeed;
uniform float uPolarCap;
uniform vec3 uSeed;
uniform int uOctaves;

out vec4 FragColor;

float hash31(vec3 p)
{
    p = fract(p * vec3(443.897, 441.423, 437.195));
    p += dot(p, p.yzx + 19.19);
    return fract((p.x + p.y) * p.z);
}

float noise3D(vec3 p)
{
    vec3 i = floor(p);
    vec3 f = fract(p);
    vec3 u = f * f * (3.0 - 2.0 * f);

    float c000 = hash31(i + vec3(0.0, 0.0, 0.0));
    float c100 = hash31(i + vec3(1.0, 0.0, 0.0));
    float c010 = hash31(i + vec3(0.0, 1.0, 0.0));
    float c110 = hash31(i + vec3(1.0, 1.0, 0.0));

    float c001 = hash31(i + vec3(0.0, 0.0, 1.0));
    float c101 = hash31(i + vec3(1.0, 0.0, 1.0));
    float c011 = hash31(i + vec3(0.0, 1.0, 1.0));
    float c111 = hash31(i + vec3(1.0, 1.0, 1.0));

    float x00 = mix(c000, c100, u.x);
    float x10 = mix(c010, c110, u.x);
    float x01 = mix(c001, c101, u.x);
    float x11 = mix(c011, c111, u.x);

    float y0 = mix(x00, x10, u.y);
    float y1 = mix(x01, x11, u.y);

    return mix(y0, y1, u.z);
}

float fbm3D(vec3 p, int octaves)
{
    float value = 0.0;
    float amp = 0.5;
    float freq = 1.0;
    for (int i = 0; i < 8; i++)
    {
        if (i >= octaves) break;
        value += amp * noise3D(p * freq);
        freq *= 2.02;
        amp *= 0.5;
    }
    return value;
}

void main()
{
    if (uShowUV)
    {
        FragColor = vec4(vUV, 0.0, 1.0);
        return;
    }

    vec3 pos = normalize(vLocalPos);

    float h = fbm3D(pos * uNoiseScale + uSeed, uOctaves);

    vec3 deepOcean    = vec3(0.03, 0.14, 0.36);
    vec3 shallowOcean = vec3(0.10, 0.42, 0.68);
    vec3 beach        = vec3(0.86, 0.80, 0.58);
    vec3 plains       = vec3(0.24, 0.52, 0.20);
    vec3 forest       = vec3(0.11, 0.33, 0.14);
    vec3 mountain     = vec3(0.42, 0.40, 0.38);
    vec3 snow         = vec3(0.95, 0.97, 1.00);

    float shoreBlend = smoothstep(uSeaLevel - 0.08, uSeaLevel, h);
    vec3 oceanCol = mix(deepOcean, shallowOcean, shoreBlend);

    vec3 landCol = beach;
    landCol = mix(landCol, plains,   smoothstep(uSeaLevel + 0.015, uSeaLevel + 0.045, h));
    landCol = mix(landCol, forest,   smoothstep(uSeaLevel + 0.08,  uSeaLevel + 0.15,  h));
    landCol = mix(landCol, mountain, smoothstep(uSeaLevel + 0.18,  uSeaLevel + 0.25,  h));
    landCol = mix(landCol, snow,     smoothstep(uSeaLevel + 0.27,  uSeaLevel + 0.33,  h));

    float isLand = smoothstep(uSeaLevel - 0.005, uSeaLevel + 0.005, h);
    vec3 surface = mix(oceanCol, landCol, isLand);

    float poleNoise = (fbm3D(pos * 4.5 + uSeed * 0.5, 3) - 0.5) * 0.14;
    float lat = abs(pos.y) + poleNoise;
    float iceMask = smoothstep(uPolarCap - 0.03, uPolarCap + 0.03, lat);
    surface = mix(surface, snow, iceMask);

    vec3 cloudCoord = pos * (uNoiseScale * 1.35) + vec3(uTime * uCloudSpeed, uTime * uCloudSpeed * 0.35, -uTime * uCloudSpeed * 0.5);
    float clouds = fbm3D(cloudCoord + uSeed * 1.7, 4);
    float cloudMask = smoothstep(0.50, 0.68, clouds) * uCloudOpacity;
    surface = mix(surface, vec3(1.0, 1.0, 1.0), cloudMask * 0.85);

    FragColor = vec4(surface * vColor, 1.0);
}