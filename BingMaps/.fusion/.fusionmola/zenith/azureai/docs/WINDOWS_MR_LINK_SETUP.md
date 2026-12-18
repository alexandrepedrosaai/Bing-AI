# Windows 11 Mixed Reality Link: Zenith PC companion setup

## Requirements
- Windows 11 22H2 or newer on a supported PC, supported Meta Quest 3 or Quest 3S headset, Microsoft Store access and compatible headset software.
- Suitable GPU (including supported Intel, AMD, NVIDIA or Snapdragon X devices); Bluetooth LE recommended.
- For wireless use, same network/subnet, 802.11ac or later (802.11ax preferred), 5 GHz frequency (6 GHz preferred), adequate signal and gigabit LAN support. Authorized inbound ports: TCP 8264, TCP 8265, UDP 8266.
- For wired use a USB data cable rather than a charge-only cable.

## Steps
1. Update Windows 11 and the headset, confirm device compatibility and organizational policy.
2. On the PC install **Mixed Reality Link** from the Microsoft Store. Follow Microsoft's help and Meta onboarding instructions to pair the headset.
3. For Wi-Fi pairing confirm both endpoints are on the same LAN/subnet, PC is awake/unlocked, and the required firewall ports are allowed by your IT policy.
4. Start the Zenith API securely on the PC, then display the Zenith map or MOLA client in a desktop window. Do not expose development ports to untrusted networks.
5. From your headset, enter the supported Mixed Reality Link PC desktop experience and select the Windows app window.
6. Verify refresh, UI legibility, controller/keyboard usability, latency and comfort; use Windows Task Manager and supported diagnostics for CPU/GPU usage.
7. Stop app streaming and close private content when finished. Record issues without PII or precise location data.

## Troubleshooting
- Pairing fails: check headset/PC versions, same network, awake PC, firewall policies and headset app permissions.
- Blurry or delayed: improve Wi-Fi, move closer to router, use wired where supported, reduce render complexity and verify PC GPU load.
- Authentication fails: inspect Entra app registration and bearer audience/role without logging raw tokens.

**Boundary:** This is a manual PC desktop-companion workflow; not an MR Link SDK plugin, not native stereoscopic OpenXR rendering, and not a Windows 365 Cloud PC streaming integration.

Official help: https://support.microsoft.com/en-us/windows/experience/compatibility/about-windows-mixed-reality-link
