<!-- The Singularity Workshop moniker -->
<p align="center"><a href="https://github.com/TrentBest"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Renderer/development/docs/assets/moniker.svg" alt="The Singularity Workshop — animated workshop moniker" width="720" /></a></p>

# Spatial interaction adapter guidance

## Decision

Camera and view manipulation does not expose a missing FSM_UserIO core abstraction. Orbit, pan, zoom, and reset-view are normally presentation/host-local operations. The host already owns the camera or view state, and the source adapter already owns the native mouse, wheel, keyboard, pointer, or touch mechanics.

Do not add a universal gesture enum, camera controller, pointer event API, renderer dependency, or device-specific type to FSM_UserIO for these operations.

This decision is based on the current development contracts: `SemanticIntent` names application-owned meaning; `SemanticObservation` and `SemanticExpression` carry source-neutral evidence/proposals; `SemanticInteraction` groups an interpreted intent with correlation context and optional evidence/payload; `InteractionCapability` describes a capability but does not detect devices or grant permission. None of these contracts subscribes to native input or owns presentation state.

## Adapter pattern

1. The platform adapter acquires a real source event and handles its lifecycle: pointer capture, multi-touch identity, cancellation, lost capture, focus loss, and disposal.
2. The presentation host interprets the gesture as a camera operation and updates its own view state.
3. Keep continuous drag/wheel/pinch deltas local to the view controller unless the application has a concrete need to audit, replay, share, or authorize them as semantic interactions.
4. If such a need exists, the consuming application may define its own intent names (for example, `minekeeper.view.reset`) and payload schema, then carry the interpreted interaction through the existing `SemanticInteraction` envelope. Source labels and correlation IDs remain descriptive; they are not authentication, deduplication, or replay protection.
5. A discrete application action (reveal, flag, chord, submit, purchase, etc.) follows the application's existing validation and authorization path. It must not be inferred from or dispatched through camera manipulation.

## Mine Keeper mapping

| Physical source | Host/presentation interpretation | Game-domain effect |
|---|---|---|
| Mouse drag / one-finger drag | Orbit or pan the camera | None |
| Wheel / pinch | Zoom the camera | None |
| Keyboard view shortcut | Reset or select a view | None |
| Pointer/touch activation on a cell | Resolve the intended cell target | Separate authorized reveal/flag/chord request |
| Keyboard game command | Application-owned game intent | Existing Core/dispatcher authorization |

The camera may move while the board's authoritative state remains unchanged. Hit testing must resolve against the transformed presentation, but the resulting cell action still goes through the existing game dispatcher. This keeps camera-only input out of the reveal/flag/chord path.

## Conformance checks for a consumer adapter

- Mouse, wheel, keyboard, one-finger, and multi-touch gestures update only view state.
- Pointer identity and capture are tracked per active contact; cancellation, lost capture, blur, visibility loss, and adapter disposal leave no stuck gesture.
- Reset-view is deterministic and does not mutate the board/session.
- Camera gestures never call the game-action dispatcher.
- Cell hit testing remains aligned at representative orbit/zoom angles; only a separately authorized cell action changes game state.
- If the application elects to record semantic view actions, its intent names and payload schema remain application-owned and are not promoted into a universal FSM_UserIO vocabulary.

## First-person source lifecycle

A real first-person adapter must treat input as a lifecycle, not a stream of unrelated deltas. The consumer host should retain an active-source lease (or equivalent identity) and invalidate it when the source ends. At minimum, verify:

- Keyboard key-up releases the corresponding held movement source.
- Touch cancellation and lost pointer capture release the corresponding contact.
- Window blur, document visibility loss, host pause, and adapter disposal clear all active movement/look sources.
- A delayed event from a released or superseded source cannot reactivate movement.
- A new source session receives a fresh identity; stale events from an earlier session are rejected.
- No movement is applied while the source is inactive, even if the last nonzero delta remains in memory.

The [first-person consumer sample](../samples/FirstPersonInteractionHostSample/README.md) exercises key-up, touch cancellation, focus loss, and stale-lease rejection with a host-owned lifecycle fixture. This verifies the host boundary deterministically; it does not claim browser pointer-capture or physical-device acceptance. Those must be tested by the actual browser/VR adapter.

## Consumer and release boundary

GitHackforFun owns Mine Keeper's camera, board presentation, hit testing, game rules, and authorization. FSM_UserIO owns the reusable semantic value carriers only. This is adapter guidance, not a new package API.

The published NuGet `0.1.0-alpha.1` package remains unchanged. This document describes the expanded development-source contracts where referenced; it does not authorize package publication, `master` promotion, or a new package dependency.

## Related work

- [FSM_UserIO issue #16: spatial camera gesture assessment](https://github.com/TrentBest/FSM_UserIO/issues/16)
- [GitHackforFun issue #7: Mine Keeper 3D board](https://github.com/TrentBest/GitHackforFun/issues/7)
- [API contracts](API_CONTRACTS.md)
- [Interaction lifecycle](INTERACTION_LIFECYCLE.md)

---

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop avatar" width="200" /></p>
