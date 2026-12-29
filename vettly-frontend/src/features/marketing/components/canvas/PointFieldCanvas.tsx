import { useEffect, useRef, useState } from "react";
import {
  BufferAttribute,
  BufferGeometry,
  NormalBlending,
  PerspectiveCamera,
  Points,
  Scene,
  ShaderMaterial,
  Vector2,
  WebGLRenderer
} from "three";

import { usePrefersReducedMotion } from "@/features/marketing/components/primitives";
import { scrollBus } from "@/features/marketing/lib/scrollBus";
import {
  ACT_FRAMING,
  FIELD_ACCENT,
  FIELD_INK,
  FIELD_SLATE
} from "@/features/marketing/webgl/palette";
import {
  pointFieldFragmentShader,
  pointFieldVertexShader
} from "@/features/marketing/webgl/shaders";
import { buildSeeds, buildShapes } from "@/features/marketing/webgl/shapes";

const MAX_ACT = ACT_FRAMING.length - 1;
const NARROW = 1024;

function clamp(value: number, min: number, max: number): number {
  return Math.min(max, Math.max(min, value));
}

/** Frame-rate independent exponential smoothing. */
function damp(current: number, target: number, smoothing: number, delta: number): number {
  return current + (target - current) * (1 - Math.exp(-smoothing * delta));
}

/** Ink on paper wants fewer, larger points than light on black. */
function resolvePointCount(): number {
  const cores = navigator.hardwareConcurrency ?? 4;
  if (window.innerWidth < 768) return cores <= 4 ? 7000 : 9000;
  if (window.innerWidth < NARROW) return 12000;
  return cores <= 4 ? 16000 : 22000;
}

type Framing = { offset: [number, number]; scale: number; density: number };

function framingAt(index: number, narrow: boolean): Framing {
  const clamped = clamp(index, 0, MAX_ACT);
  const lower = Math.floor(clamped);
  const upper = Math.min(lower + 1, MAX_ACT);
  const t = clamped - lower;
  const a = ACT_FRAMING[lower]!;
  const b = ACT_FRAMING[upper]!;
  const ao = narrow ? a.offsetNarrow : a.offset;
  const bo = narrow ? b.offsetNarrow : b.offset;
  const as = narrow ? a.scaleNarrow : a.scale;
  const bs = narrow ? b.scaleNarrow : b.scale;
  const ad = narrow ? a.densityNarrow : a.density;
  const bd = narrow ? b.densityNarrow : b.density;

  return {
    offset: [ao[0] + (bo[0] - ao[0]) * t, ao[1] + (bo[1] - ao[1]) * t],
    scale: as + (bs - as) * t,
    density: ad + (bd - ad) * t
  };
}

/**
 * The one WebGL layer on the page: a field of ink-coloured points behind the
 * paper that gathers into a different form for each act of the scroll. It
 * reads the scroll bus every frame and never touches React state.
 *
 * Under reduced motion the field is still built, but it holds still: no
 * breathing, no scroll energy, and it only redraws when the act coordinate
 * has actually moved.
 */
export function PointFieldCanvas() {
  const canvasRef = useRef<HTMLCanvasElement | null>(null);
  const reduced = usePrefersReducedMotion();
  const [generation, setGeneration] = useState(0);

  useEffect(() => {
    const canvas = canvasRef.current;
    if (!canvas) return;

    let renderer: WebGLRenderer;

    try {
      renderer = new WebGLRenderer({
        canvas,
        antialias: false,
        alpha: true,
        powerPreference: "high-performance",
        failIfMajorPerformanceCaveat: false
      });
    } catch {
      // No WebGL. The paper simply stays paper.
      return;
    }

    const count = resolvePointCount();
    const shapes = buildShapes(count);
    const seeds = buildSeeds(count);

    const geometry = new BufferGeometry();
    geometry.setAttribute("position", new BufferAttribute(shapes[0]!, 3));
    for (let i = 1; i < shapes.length; i += 1) {
      geometry.setAttribute(`aPos${i}`, new BufferAttribute(shapes[i]!, 3));
    }
    geometry.setAttribute("aSeed", new BufferAttribute(seeds, 2));

    const pixelRatio = Math.min(window.devicePixelRatio || 1, window.innerWidth < 768 ? 1.5 : 1.75);

    const material = new ShaderMaterial({
      vertexShader: pointFieldVertexShader,
      fragmentShader: pointFieldFragmentShader,
      transparent: true,
      depthWrite: false,
      depthTest: false,
      blending: NormalBlending,
      uniforms: {
        uChapter: { value: 0 },
        uTime: { value: 0 },
        uVelocity: { value: 0 },
        uScale: { value: 1 },
        uPixelRatio: { value: pixelRatio },
        uSize: { value: window.innerWidth < 768 ? 3.2 : 3.0 },
        uOffset: { value: new Vector2(0, 0) },
        uPointer: { value: new Vector2(99, 99) },
        uPointerStrength: { value: 0 },
        uPulseOrigin: { value: new Vector2(99, 99) },
        uPulseAge: { value: 100 },
        uAssemble: { value: 0 },
        uOpacity: { value: 0 },
        uFogNear: { value: 2.2 },
        uFogFar: { value: 4.6 },
        uInk: { value: FIELD_INK.clone() },
        uSlate: { value: FIELD_SLATE.clone() },
        uAccent: { value: FIELD_ACCENT.clone() }
      }
    });

    const points = new Points(geometry, material);
    points.frustumCulled = false;

    const scene = new Scene();
    scene.add(points);

    const camera = new PerspectiveCamera(42, 1, 0.1, 20);
    camera.position.set(0, 0, 3.2);
    camera.lookAt(0, 0, 0);

    renderer.setPixelRatio(pixelRatio);
    renderer.setClearAlpha(0);

    // Fit against the -1..1 shape box, not the raw viewport: a portrait phone
    // has a small world width and a naive min() collapses the cloud to a smudge.
    let worldHeight = 1;
    let worldWidth = 1;
    let narrow = false;

    function resize(): void {
      const width = window.innerWidth;
      const height = window.innerHeight;
      renderer.setSize(width, height, false);
      camera.aspect = width / height;
      camera.updateProjectionMatrix();
      worldHeight = 2 * Math.tan((camera.fov * Math.PI) / 360) * camera.position.z;
      worldWidth = worldHeight * camera.aspect;
      narrow = width < NARROW;
      material.uniforms.uSize!.value = width < 768 ? 3.2 : 3.0;
    }

    resize();

    // Pointer, in world units on the z = 0 plane, smoothed so the hole in the
    // cloud follows the cursor rather than jumping with it.
    const finePointer = window.matchMedia("(hover: hover) and (pointer: fine)").matches;
    let pointerX = 99;
    let pointerY = 99;
    let smoothPointerX = 99;
    let smoothPointerY = 99;
    let pointerStrength = 0;
    let pointerTarget = 0;
    let pulseAge = 100;
    let assemble = reduced ? 1 : 0;
    const pulseOrigin = new Vector2(99, 99);

    function toWorld(clientX: number, clientY: number): [number, number] {
      return [
        (clientX / window.innerWidth - 0.5) * worldWidth,
        (0.5 - clientY / window.innerHeight) * worldHeight
      ];
    }

    function handlePointerMove(event: PointerEvent): void {
      if (reduced) return;
      const [x, y] = toWorld(event.clientX, event.clientY);
      // First contact snaps rather than gliding in from off-screen.
      if (pointerTarget === 0) {
        smoothPointerX = x;
        smoothPointerY = y;
      }
      pointerX = x;
      pointerY = y;
      pointerTarget = 1;
    }

    function handlePointerLeave(): void {
      pointerTarget = 0;
    }

    function handlePointerDown(event: PointerEvent): void {
      if (reduced) return;
      const [x, y] = toWorld(event.clientX, event.clientY);
      pulseOrigin.set(x, y);
      pulseAge = 0;
    }

    let chapter = 0;
    let velocity = 0;
    let opacity = 0;
    let elapsed = 0;
    let last = performance.now();
    let frame = 0;
    let running = true;
    let dirty = true;
    const offset = new Vector2();

    function tick(now: number): void {
      frame = requestAnimationFrame(tick);
      const delta = Math.min((now - last) / 1000, 0.05);
      last = now;
      if (!running) return;

      const snapshot = scrollBus.get();
      const targetChapter = clamp(snapshot.chapter, 0, MAX_ACT);

      if (reduced) {
        // Hold still. Land on the act, and only redraw when it has moved.
        if (Math.abs(chapter - targetChapter) < 1e-4 && !dirty) return;
        chapter = targetChapter;
        dirty = false;
      } else {
        elapsed += delta;
        chapter = damp(chapter, targetChapter, 7, delta);
        const energy = Math.min(Math.abs(snapshot.velocity) * 2.4, 1);
        velocity = damp(velocity, energy, 5, delta);
        smoothPointerX = damp(smoothPointerX, pointerX, 9, delta);
        smoothPointerY = damp(smoothPointerY, pointerY, 9, delta);
        pointerStrength = damp(pointerStrength, pointerTarget, 4, delta);
        pulseAge = Math.min(pulseAge + delta, 100);
        // Two and a half seconds from first frame to settled form.
        assemble = Math.min(assemble + delta / 2.5, 1);
      }

      const framing = framingAt(chapter, narrow);
      opacity = reduced ? framing.density : damp(opacity, framing.density, 2.4, delta);

      // The form spans about 1.7 units on its longer side.
      const fit = Math.min(worldWidth, worldHeight) / 1.7;
      const scale = fit * framing.scale;
      offset.set(
        (framing.offset[0] * worldWidth) / 2 / scale,
        (framing.offset[1] * worldHeight) / 2 / scale
      );

      material.uniforms.uChapter!.value = chapter;
      material.uniforms.uTime!.value = elapsed;
      material.uniforms.uVelocity!.value = velocity;
      material.uniforms.uOpacity!.value = opacity;
      material.uniforms.uScale!.value = scale;
      (material.uniforms.uOffset!.value as Vector2).copy(offset);
      (material.uniforms.uPointer!.value as Vector2).set(smoothPointerX, smoothPointerY);
      material.uniforms.uPointerStrength!.value = pointerStrength;
      (material.uniforms.uPulseOrigin!.value as Vector2).copy(pulseOrigin);
      material.uniforms.uPulseAge!.value = pulseAge;
      material.uniforms.uAssemble!.value = assemble;

      // The whole cloud leans a little towards the pointer: depth, not a ride.
      const leanX = pointerStrength * (smoothPointerX / Math.max(worldWidth, 1)) * 0.16;
      const leanY = pointerStrength * (smoothPointerY / Math.max(worldHeight, 1)) * 0.1;
      points.rotation.y = reduced ? 0 : Math.sin(elapsed * 0.18) * 0.2 + leanX;
      points.rotation.x = reduced ? 0 : Math.cos(elapsed * 0.13) * 0.07 - leanY;

      renderer.render(scene, camera);
    }

    function handleVisibility(): void {
      running = document.visibilityState === "visible";
      last = performance.now();
    }

    function handleContextLost(event: Event): void {
      event.preventDefault();
      running = false;
      setGeneration((value) => value + 1);
    }

    function handleResize(): void {
      resize();
      dirty = true;
    }

    frame = requestAnimationFrame(tick);
    if (finePointer) {
      window.addEventListener("pointermove", handlePointerMove, { passive: true });
      window.addEventListener("pointerdown", handlePointerDown, { passive: true });
      document.documentElement.addEventListener("pointerleave", handlePointerLeave);
    }
    window.addEventListener("resize", handleResize, { passive: true });
    window.addEventListener("orientationchange", handleResize);
    document.addEventListener("visibilitychange", handleVisibility);
    canvas.addEventListener("webglcontextlost", handleContextLost);

    return () => {
      cancelAnimationFrame(frame);
      window.removeEventListener("pointermove", handlePointerMove);
      window.removeEventListener("pointerdown", handlePointerDown);
      document.documentElement.removeEventListener("pointerleave", handlePointerLeave);
      window.removeEventListener("resize", handleResize);
      window.removeEventListener("orientationchange", handleResize);
      document.removeEventListener("visibilitychange", handleVisibility);
      canvas.removeEventListener("webglcontextlost", handleContextLost);
      geometry.dispose();
      material.dispose();
      renderer.dispose();
    };
  }, [generation, reduced]);

  return (
    <canvas
      aria-hidden="true"
      // `inset-0` sizes it; `w-screen` would be 100vw and overflow by the
      // scrollbar width on platforms that reserve one.
      className="pointer-events-none fixed inset-0 z-0 h-full w-full"
      data-point-field
      ref={canvasRef}
    />
  );
}
