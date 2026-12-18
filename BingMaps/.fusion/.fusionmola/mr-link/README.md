# Zenith Mixed Reality Link integration boundary

This is a **Windows PC companion** prototype. It does not claim that Microsoft's Mixed Reality Link exposes a public app streaming SDK, plugin API, or an API for arbitrary map workloads.

Design:
1. Windows 11 PC hosts a protected Zenith API and a local renderer or browser window.
2. A user starts Mixed Reality Link using its supported Windows/compatible headset workflow.
3. The PC desktop/application view is streamed using the product's supported user interface, not a private API.
4. The headset acts as a display/input surface. Actual rendering, MOLA raster processing and agent execution stay on the PC or approved Azure services.
5. XR-native input and stereoscopic scene rendering require a separate OpenXR/WebXR application and should not be represented as a Mixed Reality Link capability.

Performance metrics to collect: PC GPU frame time, encode time if exposed by supported tooling, network RTT, bitrate, dropped frames, API p95 latency, user comfort. Do not assume the Link exposes those metrics programmatically.

No direct Windows 365 Cloud PC streaming integration is implemented. A Cloud PC is a separately managed endpoint and requires licensing, support validation and policy approval.
