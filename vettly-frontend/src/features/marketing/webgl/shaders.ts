/**
 * Four morph targets, one per act. `position` is act 0; `aPos1..3` follow.
 * Every point runs slightly ahead of or behind the scroll, so the mass arrives
 * out of phase instead of snapping as one rigid body.
 *
 * Two things answer the reader directly. The pointer pushes points away from
 * itself, so the cloud parts around the cursor and copy under it clears. A
 * click sends a ring out from where it landed.
 */
export const pointFieldVertexShader = /* glsl */ `
  attribute vec3 aPos1;
  attribute vec3 aPos2;
  attribute vec3 aPos3;
  attribute vec2 aSeed;

  uniform float uChapter;    // 0..3, one unit per act
  uniform float uTime;
  uniform float uVelocity;   // scroll energy, loosens the cloud
  uniform float uScale;
  uniform float uPixelRatio;
  uniform float uSize;
  uniform vec2 uOffset;      // where the form sits in the frame, in shape units
  uniform vec2 uPointer;     // pointer in world units, on the z = 0 plane
  uniform float uPointerStrength;
  uniform vec2 uPulseOrigin; // last click, world units
  uniform float uPulseAge;   // seconds since the click; large when idle
  uniform float uAssemble;   // 0 on arrival, 1 once the first form has gathered

  varying float vWeight;
  varying float vDepth;
  varying float vBurst;
  varying float vNear;

  void main() {
    // The envelope peaks mid-morph and is zero while an act is held, so the
    // cloud flows during a transition and lands exactly on form at rest.
    float transition = fract(uChapter);
    float envelope = sin(transition * 3.14159265);

    float phase = (aSeed.y - 0.5) * 0.5 * envelope;
    float c = clamp(uChapter + phase, 0.0, 3.0);
    float base = floor(c);
    float t = c - base;
    t = t * t * (3.0 - 2.0 * t);
    float ce = min(base + t, 3.0);

    vec3 p = position;
    p = mix(p, aPos1, clamp(ce, 0.0, 1.0));
    p = mix(p, aPos2, clamp(ce - 1.0, 0.0, 1.0));
    p = mix(p, aPos3, clamp(ce - 2.0, 0.0, 1.0));

    // Mid-morph the cloud loosens, then reassembles. Kept small: a large
    // burst reads as noise, not as travel.
    vec3 dir = normalize(p + vec3(0.0001));
    p += dir * envelope * (0.08 + aSeed.y * 0.22);

    // Ambient breathing at a rate no two points share.
    float drift = sin(uTime * 0.6 * (0.4 + aSeed.y) + aSeed.x);
    p.x += drift * 0.022 * (0.5 + aSeed.y);
    p.y += cos(uTime * 0.45 * (0.4 + aSeed.y) + aSeed.x) * 0.022 * (0.5 + aSeed.y);
    p.z += drift * 0.09;
    // A slow wave rolls through the form so it never reads as a still.
    float wave = sin(p.y * 3.2 - uTime * 1.1 + aSeed.x * 0.4);
    p.x += wave * 0.012;
    p.z += wave * 0.06;

    // On arrival the points fall in from a wide scatter and settle on form.
    float settle = uAssemble;
    settle = settle * settle * (3.0 - 2.0 * settle);
    float lag = clamp((settle - aSeed.y * 0.35) / 0.65, 0.0, 1.0);
    vec3 scatter = vec3(
      sin(aSeed.x) * (1.4 + aSeed.y * 1.2),
      cos(aSeed.x * 1.7) * (1.1 + aSeed.y),
      (aSeed.y - 0.5) * 2.4
    );
    p = mix(scatter, p, lag);

    // Scroll energy blows the cloud outward along its own radial.
    p += dir * uVelocity * (0.06 + aSeed.y * 0.18);

    p.xy += uOffset;
    vec3 world = p * uScale;

    // The pointer parts the cloud. Falls off over about a fifth of the frame,
    // and the push is per point so the edge of the hole stays ragged.
    vec2 away = world.xy - uPointer;
    float dist = length(away);
    float reach = 0.2;
    float near = smoothstep(reach, 0.0, dist);
    world.xy += normalize(away + vec2(0.0001)) * near * uPointerStrength * (0.05 + aSeed.y * 0.07);
    world.z += near * uPointerStrength * 0.08 * aSeed.y;

    // A click rings outward: a band of displacement that widens and fades.
    float ringRadius = uPulseAge * 1.9;
    float ringDist = abs(length(world.xy - uPulseOrigin) - ringRadius);
    float ring = smoothstep(0.22, 0.0, ringDist) * exp(-uPulseAge * 1.6);
    world.xy += normalize(world.xy - uPulseOrigin + vec2(0.0001)) * ring * 0.14;
    world.z += ring * 0.25;

    vec4 mv = modelViewMatrix * vec4(world, 1.0);
    gl_Position = projectionMatrix * mv;

    vWeight = aSeed.y;
    vDepth = -mv.z;
    vBurst = envelope + ring;
    vNear = near;

    float size = uSize * (0.7 + aSeed.y * 0.9) * uPixelRatio * (2.9 / max(-mv.z, 0.5));
    size *= 1.0 + uVelocity * 0.6 + near * 0.25 + ring * 0.8;
    gl_PointSize = clamp(size, 0.8, 10.0 * uPixelRatio);
  }
`;

/**
 * Ink on paper. Normal blending, not additive: additive on a pale ground
 * bleaches every overlap towards white. The colour runs from ink to slate by
 * per-point weight, with a tenth of the points picked out in the brand green;
 * those twinkle, and every point near the pointer warms to green.
 */
export const pointFieldFragmentShader = /* glsl */ `
  precision mediump float;

  uniform vec3 uInk;
  uniform vec3 uSlate;
  uniform vec3 uAccent;
  uniform float uOpacity;
  uniform float uFogNear;
  uniform float uFogFar;
  // Declared at the vertex stage's precision; a mismatch fails to link.
  uniform highp float uTime;

  varying float vWeight;
  varying float vDepth;
  varying float vBurst;
  varying float vNear;

  void main() {
    vec2 uv = gl_PointCoord - 0.5;
    float d = dot(uv, uv);
    if (d > 0.25) discard;
    float alpha = smoothstep(0.25, 0.04, d);

    vec3 color = mix(uSlate, uInk, vWeight);
    float twinkle = 0.45 + 0.55 * sin(uTime * (1.8 + vWeight * 2.6) + vWeight * 60.0);
    float accent = smoothstep(0.88, 0.96, vWeight) * twinkle;
    accent = max(accent, vNear * 0.35);
    accent = clamp(accent + vBurst * 0.15, 0.0, 1.0);
    color = mix(color, uAccent, accent);

    float fog = 1.0 - smoothstep(uFogNear, uFogFar, vDepth);
    alpha *= fog * uOpacity * (0.62 + vWeight * 0.38);
    alpha *= 1.0 + vNear * 0.15;

    gl_FragColor = vec4(color, min(alpha, 1.0));
  }
`;
