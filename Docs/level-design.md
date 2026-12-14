# Level design

## Setting
A space base.

## Mechanic: gravity control
- The player controls the gravity of the space base with a sword that looks like the Finn sword.
- The sword has a blue orb with an arrow that shows the direction of the current gravity.
- **Left mouse button:** changes the gravity. Flip only: floor ↔ ceiling.
- **Right mouse button:** throws a light beam, maybe an electrical one. When it hits a specific object, the object freezes and won't move anymore until it gets hit with the same beam again.
- Mechanics won't actually work; we will just pretend they are there.
- The player can't control gravity at first. They gain the ability when they take the sword in S2.
- Flip limit: the sword allows 2 gravity switches, and they recharge when the player lands on any surface (floor, ceiling or platform). This stops players from flipping over and over to fly. The second switch can still save a bad flip, for example one that sends the player toward a hole.
- **Impact limit:** hitting any surface faster than 18.5 m/s kills the player. That's about an 8.5 m fall, or an 8.5 m flip from surface to surface. Big flips and long falls are lethal, so players can't fly across rooms.
  - Design rule: in rooms taller than about 9 m, a floor-to-ceiling flip kills. Tall rooms need platforms in between.
  - A second flip mid-fall slows you down, so a skilled player can survive a longer drop.
- **Air control:** in the air the player keeps the speed and direction they took off with and can only steer a little. Jumps and long jumps are committed.
- The flip changes the gravity of the whole base, so loose objects (crates, debris, the S2 obstacle) fall to the new "down" too. The player can push loose objects by walking into them.
- For testing the blockout, the first-person controller (`Assets/Scripts/FirstPersonController.cs`) does the flip on left mouse button, once the sword is taken. E presses a button you're looking at (aim with the + in the middle of the screen). Falling out of the base respawns you at the entrance, or at the hub's west door once you have the sword.

## Layout
Hub and spoke. The hub has a tall landmark pillar in the middle, visible from the entrance. Every section branches off the hub, and Twist loops back to the Antechamber as a shortcut.

```
                 [S5 Finale]
                      | boss door
                 [Antechamber] ──── [S4 Twist]
                      |                  |
 [S2 Tool] ──── [     Hub     ] ──── [S3 Develop]
                      |
                 [S1 Entrance]   ← player starts here, facing north
```

Room heights grow along the route: Entrance 8 m, Tool 10 m, Develop 12 m, Twist 16 m, Finale 20 m, Hub 24 m. Doors are 4×4 m.

## Flow

### S1 Entrance
The player arrives and looks down the corridor at the hub's landmark. Content to be decided.

### S2 Sword room (get the tool)
- The way into S2 is open at first.
- The sword sits on a pedestal. It was powering the base's gravity system.
- When the player takes it, the gravity becomes unstable. A big shake hits, like an explosion, and everything floats for a while.
- A big obstacle drifts in front of the exit and blocks the corridor back to the hub.
- The player uses the sword to change the gravity and moves the obstacle to clear the exit.
  - On the floor, two low rails hold the obstacle in place, so it can't be pushed aside.
  - The player flips gravity, and the obstacle and the player both fall to the ceiling, where there are no rails. The player pushes it along the ceiling away from the door, then flips back. The obstacle lands clear of the exit.

### Hub, second visit (parkour)
- The explosion destroyed the hub's ceiling (holes everywhere, open to space) and tore a 6 m pit through the floor. Only a small pad in front of the S3 door is left on the far side.
- On the first visit the ceiling and the floor are still intact. The scene keeps both versions: `Ceiling (intact, before sword)` / `Ceiling (destroyed)`, and `Floor (collapses with sword)`.
- From the west door the player sees the pit, the S3 door across it, and a lit button on a balcony above that door. A big block fills the space from just above the balcony up to the ceiling, and it sticks out 4 m to the north.

```
y=24  ~~~~~~ holes to space ~~~~~~~~~~~┌───────────┐
                                       │ upper     │
y=10.2                                 │ block     │──overhang (north)
y=8                          railing ▕ └─ button ──┘ balcony
y=0   ══ west floor ══╗  PIT 6 m  ╔═══ pad ═════════│S3 door
      S2 door ↑       ║           ║
```

1. **Long jump** (double flip): run at the pit, flip up, flip back down, and land on the pad. A normal sprint jump only covers about 5.7 m.
2. **Flip up** from the pad, under the balcony, and land on its underside.
3. **Edge trick:** walk off the underside's north edge. You fall up onto the overhang, walk back over the balcony and flip down onto it.
4. **Button:** look at it and press E. The button sinks, its light turns from orange to green, the S3 door slides up into the wall and the railing lowers into the balcony. It only works once. Drop off the balcony's west side to the pad (8 m, survivable) and go into S3.

What stops the skips:
- **Railing:** the 2.2 m gap above the balcony plus the 0.8 m railing on its west edge leave no room for a jump arc to land on the balcony.
- **Pad size:** the pad is only as wide as the balcony area, so you can't flip up beside the balcony.
- **Side wall:** a 5 m wall on the pad's north edge stops floor flips from drifting under the overhang.
- **Impact limit:** flipping straight from the floor to the overhang or to the high ceiling kills you.
- Falling into the pit or out through the ceiling respawns the player at the hub's west door (a checkpoint set when they take the sword).

### Maneuvers
- **Long jump:** flip up and flip back down while moving. This trades both flips for a long, high arc.
- **Edge trick:** on a double-sided platform, walk off the edge, move back over (or under) it and flip. You land on the other side of the same platform. It uses one flip. With limited air control it's easiest when there's a surface just past the edge to fall onto first, like the hub's overhang.
- **Brake flip:** while falling, flip to slow down, then flip again to land softly. This survives drops longer than the impact limit.

### S3 Develop (learn the beam)
- The player learns the sword's second function, the freeze beam (right mouse button).
- The beam does nothing until the player enters this room.
- Puzzle to be decided.

### S4 Twist
To be decided. It leads to the shortcut back to the Antechamber.

### S5 Finale
To be decided. It is behind the boss door in the Antechamber.

## Doors and locks
- Hub → S3: closed until the hub button is pressed, then slides up. Doors use the blue `Assets/Materials/Door.mat` so they read as doors in the blockout.
- Hub → Antechamber: locked, so players can't skip S3 by going round through Twist. It opens from the Antechamber side once the player comes back through the Twist shortcut.
- Antechamber → Finale: boss door. Key to be decided.
