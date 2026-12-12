# Blast Circuit

**Fight. Blast. Survive.**

Blast Circuit is a single-player arcade arena action game built in Unity for Windows PC. You pilot an armoured mech inside a floating cyberpunk arena, surrounded by a cheering audience. Waves of enemies arrive from four bays and push inward. You defeat them with physics: fire Chest Blasts to knock enemies off the arena, and avoid being knocked off yourself.

- **Genre:** Arcade arena action / physics-based combat
- **Mode:** PvE wave defence (PvP is planned for the future)
- **Platform:** Windows PC, keyboard and mouse, with some gamepad support
- **Engine:** Unity
- **Version:** v2.0

## How to play

1. Spawn on the Central Platform.
2. Move around the arena and position yourself.
3. Fire Chest Blasts to knock enemies off the edge.
4. Collect power-ups to boost your knockback for a short time.
5. Clear the wave to start a harder one.
6. Win by clearing the final wave. Lose if you fall off the arena.

## Controls

| Input (keyboard and mouse) | Input (gamepad) | Action |
|---|---|---|
| W / S | Left stick (up / down) | Move forward / backward (relative to the camera) |
| A / D | Left stick (left / right) | Rotate camera left / right |
| Left mouse button or Enter | West button | Fire Chest Blast |

## The arena

- **Central Platform:** your spawn point, with a hole in the middle that drops to the lower level.
- **Combat Floor (middle ring):** the main fighting space, with repair pads and power-ups.
- **Outer Gantry (outer ring):** where enemies arrive from the four bays (North, South, East, West).
- **Outposts:** four walled areas on the diagonals. In Wave Defense they are visible but not accessible, behind closed gates.
- **Recovery Ring:** a lower platform under the Combat Floor, so a fall through the gap is not always the end.
- **Audience circle and Control Rooms:** scenery that frames the arena. You cannot enter them.

## Known issues:
- Outpost doors allow player through (with some resistance) > When trying to exit outpost area it's hard to pass the doors despite this (perhaps the doors are the wrong way?)
- Enemies seem to just disappear during waves
- Enemies appear in audience temp when knocked back far enough (unlikely to happen)
- Credit required: the mech footstep sound "A_SFX_MechStep" by Artninja (Freesound) is licensed under Creative Commons Attribution 4.0 (CC BY 4.0), and the credit must appear on the in-game credits screen.

## Documents

- Game Design Document (GDD): `docs/Richard_Microgame_GDD_v2.0_FINAL.pdf` & `unity-game/Module 4/Week 4/Richard_Microgame_GDD_v2.0_FINAL.pdf`
- Itch.io Page:(https://spainybro.itch.io/mech-arena) password: cohort 2
