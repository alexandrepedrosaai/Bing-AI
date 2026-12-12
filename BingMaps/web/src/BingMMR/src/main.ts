const canvas = document.querySelector<HTMLCanvasElement>("#galactic-map");
if (!canvas) throw new Error("Canvas was not found.");
const gl = canvas.getContext("webgl2");
if (!gl) throw new Error("WebGL 2 is required.");
gl.clearColor(0.01, 0.02, 0.08, 1); gl.clear(gl.COLOR_BUFFER_BIT);
