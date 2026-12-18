# NixON Roadmap

NixON is now focused exclusively on live PC performance monitoring, hardware telemetry, and local diagnostics. Every published release must use the next sequential version number.

## Product standard

- One-second target for live telemetry and automatic analysis.
- Clear source, unit, timestamp, and availability state for every metric.
- Never invent sensor readings or treat unsupported values as zero.
- Local-first processing, no account, cloud dependency, telemetry upload, or paid API.
- Read-only operation: no overclocking, undervolting, fan-curve changes, or network configuration changes.
- Premium graphite/purple UI with useful motion that does not obstruct monitoring.

## Monitoring scope

1. CPU utilization, temperature, clock, power, identity, and relevant sensors.
2. GPU utilization, temperature, clock, power, identity, and VRAM/sensor details where supported.
3. RAM capacity, use, pressure, and trends.
4. Motherboard, BIOS, chipset, and board sensors.
5. Driver versions and device inventory.
6. Connected displays and their available properties.
7. Playback and microphone endpoint details without recording audio.
8. Wi-Fi and Ethernet state, adapter details, link speed, IP, gateway, and DNS.
9. Live network throughput, ping, and DNS resolution status.
10. Automatic analysis, trend detection, and understandable diagnostic hints.

## Validation priorities

- Test on AMD, Intel, and NVIDIA hardware combinations where available.
- Validate sensor names, units, and availability across motherboard vendors.
- Measure one-second sampling overhead and ensure slow WMI/network calls do not stall the UI.
- Distinguish unavailable sensors from genuine zero values.
- Validate Wi-Fi, Ethernet, VPN, disconnected, and ICMP-blocked network states.
- Test audio endpoint changes and multiple displays while the app is running.

## Release policy

- First release: v0.0.1
- Increment patch versions sequentially through v0.0.99, then continue with v0.1.0.
- Do not skip published version numbers or reuse tags.
- A GitHub Release and Git tag are created only after the corresponding build and checks have passed.
