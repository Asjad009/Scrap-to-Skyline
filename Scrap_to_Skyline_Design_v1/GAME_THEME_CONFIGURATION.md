# Theme and initial configuration

Version 0.1 · All values proposed and tunable

## Content IDs

Keep IDs stable across renames and visual changes. They appear in saves and events. Retire or migrate them instead of reusing them for unrelated content.

| Kind | ID | Definition |
|---|---|---|
| Theme | scrap_to_skyline | Restoration yard |
| Yard | yard_001 | First three-job yard |
| Material | mat_wood | Orange plank icon and rectangular shape |
| Material | mat_metal | Blue ingot icon and angular shape |
| Job | job_001_bench | 6 wood; no metal |
| Job | job_002_awning | 8 wood + 4 metal; opens gate_shortcut_001 |
| Job | job_003_pavilion | 8 wood + 12 metal; completes yard |
| Unlock | palette_yard001 | First-clear choice of cart accent |
| P1 reward table | economy_v001 | 40/60/80 first clear; 20/30/40 replay |

## Initial tuning

Cart capacity 12. Pickup radius 0.8 world units. Delivery dwell 0.3 seconds. Delivery cadence one unit per 0.12 seconds. Supply respawn delay starts at two seconds. Worker speed starts at four world units/second, with acceleration/deceleration tuned on touch. Yard blockout approximately 18 × 22 units. These are starting values, not validated design results.

## Layout rules

Wood supply close to the spawn and bench; metal supply visible before the awning job starts. Return pad reachable with full cargo and usable during every job. Gate shortcut opens only after the awning completes and must measurably shorten travel to the pavilion. Build sites never permanently block their own supply route. Boundaries keep all needed pickups reachable. Paths must accommodate the collision footprint and comfortable turning space.

Each repair has a list of visual part thresholds based on accepted material counts, plus an explicit complete pose. View state derives from objective progress on load; material objects never own completion rewards. First bench has fewer and bigger parts for clear feedback. No tiny screws or simulation-dependent assembly.

## Configuration validation

Require unique IDs, valid prefab/icon references, nonnegative recipe counts, total recipe >0, positive capacity, reachable supplies for required types, valid next job, acyclic job sequence and valid gate/unlock references. A material-specific recipe can exceed capacity only when multiple trips are supported. Validate complete runs and content migrations before changing released IDs. Record configVersion on telemetry and in saves.

## Art and audio register

Record asset path, author/source, license, permission proof, modifications and attribution needs before importing external assets. Initial geometry may be original Unity primitives. Generated visual concepts provide reference only; a model still needs construction and validation. Do not extract assets from competitor games.
