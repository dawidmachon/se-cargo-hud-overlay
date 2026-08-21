# Cargo HUD Overlay

Pulsar client plugin for Space Engineers 1. Shows a compact overlay on the HUD with the cargo of the grid you are seated in.

![screenshot](docs/screenshot.png)

## What it does

Reads the inventory of your current grid (local grid only, no subgrids) and renders ore / ingot / component / ammo totals straight on the HUD. Hidden on foot, in spectator, and in minimal HUD. Updates only when cargo changes.

## Configuration

Open the plugin settings from the Pulsar plugin list.

- **Enabled** — master toggle.
- **Anchor X / Y** — HUD position (0 to 1, top-left origin).
- **Text Scale** — 0.4 to 2.5.
- **Text Color** — RGBA picker.
- **Show Ore / Ingot / Components / Ammo / Mass / Volume** — per-category toggles.
- **Top Per Category** — limit items listed before folding into `+ N more`.
- **Poll Hz** — fallback polling rate (event-driven refresh is the primary path).
- **Min Redraw Interval (ms)** — throttle floor.
- **Reset Position** — button to restore the default anchor.

## Build

```bash
dotnet build CargoHudOverlay.sln
```

DLL + descriptor auto-deploy to both Pulsar Legacy and Pulsar Interim. The game must be closed.

## License

MIT.
