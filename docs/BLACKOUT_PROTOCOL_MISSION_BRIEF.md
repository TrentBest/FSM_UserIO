<!-- The Singularity Workshop moniker -->
<p align="center"><a href="https://github.com/TrentBest"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Renderer/development/docs/assets/moniker.svg" alt="The Singularity Workshop — animated workshop moniker" width="720" /></a></p>

# BLACKOUT PROTOCOL — mission and interaction brief

## Canon

The vessel is travelling toward a remote, classified military outpost on the frontier between human space and territory controlled by a hostile alien power. The aliens are overrunning human settlements. Their reproductive cycle uses living hosts: eggs lodge behind the eyes, larvae emerge, and the host is consumed. The player is a marine aboard the vessel, tasked with defending every life on board.

An attack strikes Engineering. The ship loses lighting and parts of its security network. The player is briefly shown the actual room from a first-person view, then the sector blacks out. The marine's internal reaction is deliberately mundane: “Great. This sector just lost lighting again. Classic.” The mundane line contrasts with the scale of the emergency.

The ship carries a colossal experimental harmonic array. The field is intended to disrupt the cellular bonds that allow alien tissue to function. It is an untested last-resort weapon. If the player is the last marine standing, orders are to activate and test the array; if that cannot be achieved, self-destruct the ship rather than let the device or vessel fall into hostile hands.

## Opening and first minutes

1. **Frontier cinematic:** establish location, destination, hostile territory, and the ship's mission.
2. **Marine briefing:** make the player's responsibility clear—protect every life aboard.
3. **Alien threat:** explain the parasitic lifecycle as fictional threat intelligence.
4. **Engineering strike:** communicate the systems failure and the importance of the harmonic array.
5. **Last-resort order:** explain the array and self-destruct contingency.
6. **Room reveal:** hand control to the player in a readable first-person room for roughly 2.4 seconds.
7. **Blackout:** abruptly remove ambient visibility while movement and input continue. Deliver the internal narration.
8. **Handheld flashlight:** show a desktop button and F shortcut. The beam is a focused, player-directed inspection light.
9. **Optional headlamp:** place a discoverable wearable light in the environment. It gives broad forward illumination; the handheld flashlight remains useful for focused clues.
10. **Alien contact:** use environmental evidence and distant movement before escalating to actual enemy behavior. The initial silhouette is only a visual cue.

The player must never be told that restoring ship power is the required first task. Lighting is an affordance, not a mandatory objective. The player can proceed in darkness, use the flashlight, find the headlamp, or do both.

## Interaction design: make complicated things simple

The long-term signature mechanic is constrained intent authoring. The player should not need to write a program, understand a programming language, or have access to arbitrary execution.

A sector exposes a finite set of validated nodes:
- **Triggers:** motion detected, door opened, pressure changed, relay activated, bio-signature observed.
- **Conditions:** unknown/known signature, crew present/absent, pressure safe/unsafe, power available/unavailable.
- **Actions:** warn crew, lock/unlock a permitted door, isolate a sector, route auxiliary power, open/close a valve, activate a relay, request a scan.
- **Guards:** prerequisites, resource availability, access level, sector safety, and explicit host approval.

A player assembles a short plain-language chain, such as:

`WHEN motion is detected` → `AND bio-signature is unknown` → `WARN crew` → `ISOLATE this bulkhead`.

The player is authoring a proposal, not writing arbitrary code. The host validates the graph against the nodes and rules available in the current sector. It may accept, reject, or ask for correction. Only accepted instructions become a sequence of avatar actions. The avatar physically travels to panels, operates switches, turns wheels, opens valves, and checks indicators. This makes the player's simplified intent visible as embodied work.

Do not let a node imply authority it does not have. No arbitrary scripting, shell access, unrestricted commands, or invisible bypasses. A node is a bounded domain capability, not a general code execution primitive. Failed or rejected proposals must have no side effects.

## The harmonic array

The array is a massive installation, not a single glowing button. Its interior should feel like navigating a small industrial labyrinth:
- multiple sectors and vertical service routes;
- visible but inaccessible subsystems that teach the player the scale of the machine;
- physical relays, valves, hand wheels, breaker banks, and interlocks;
- security boundaries that require local, sector-scoped protocols;
- clear cause-and-effect feedback when an accepted protocol changes the machine;
- alien interference that creates urgency without making the controls arbitrary.

The intended commissioning complexity is comparable in presentation to bringing a nuclear reactor online. That is a scale and atmosphere target, not a claim that this browser exhibit models a real reactor or a validated physical process.

## Ownership and evidence

- **FSM_UserIO:** source-neutral human interaction values and the technical truth of their contract. It does not own the ship, combat, device engineering, policy, or execution.
- **Host / FSM_Execution:** owns interpretation, validation, authorization, orchestration, execution lifecycle, and run state where applicable.
- **SingularityShipBuilder:** owns revisioned ship designs, hull and interior records, component compatibility, buildability, and provenance. This repository is requesting designs for the marine's vessel and hostile alien vessels.
- **StoryBuilder:** owns shared narrative canon, chronology, destination placement, and cross-repository continuity.
- **Renderer / Visualize:** own their respective rendering and visualization domains; do not claim integration until source and test evidence exists.
- **Physics:** owns physical simulation. Ship design and scene presentation must not imply solver evidence that does not exist.

The current Pages scene is a browser teaching model. Its geometry, interaction policy, security nodes, lighting, and alien silhouette do not load the compiled .NET assembly. The planned protocol composer, avatar-performed execution, combat, and harmonic array remain future work until implemented and tested.

## Current first-slice status

Implemented in the current BLACKOUT PROTOCOL exhibit:
- five-beat cinematic establishing the frontier, marine orders, alien threat, Engineering strike, and last resort;
- temporary procedural human-vessel and hostile-vessel silhouettes in the opening; these are not Ship Builder assets;
- brief first-person room reveal followed by a timed blackout;
- internal narration and desktop flashlight button / F shortcut;
- optional headlamp pickup with broader forward lighting;
- static alien silhouette / motion warning;
- existing security-node corridor and optional repository projection chamber.

Not yet implemented:
- enemy AI, combat, damage, crew rescue, or companion marines;
- a complete player ship or alien vessel model imported from SingularityShipBuilder;
- the harmonic array's labyrinth interior or operating subsystems;
- node-based pseudo-code authoring and avatar-performed protocol execution;
- any claim that the harmonic field is physically validated.

## Next acceptance sequence

1. Verify Pages build and exhibit validation against the exact development commit.
2. Manually inspect desktop and mobile: room reveal, blackout timing, flashlight toggle, headlamp pickup, keyboard/touch navigation, reduced motion, and focus.
3. Coordinate the player vessel and alien vessel design briefs with SingularityShipBuilder.
4. Ask StoryBuilder to place the experience in shared canon and refresh the destination record only after the owner accepts the new narrative.
5. Add the first bounded node-composer vertical slice only after the host action vocabulary and acceptance/rejection boundary are source-backed.
<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop avatar" width="200" /></p>
