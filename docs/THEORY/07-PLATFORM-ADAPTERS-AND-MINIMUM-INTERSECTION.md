<!-- The Singularity Workshop moniker -->
<p align="center"><a href="https://github.com/TrentBest"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Renderer/development/docs/assets/moniker.svg" alt="The Singularity Workshop — animated workshop moniker" width="720" /></a></p>

# 07 — Platform Adapters and the Minimum-Intersection Principle

## 1. Intuition: share the meaning, not every device API

A keyboard, browser microphone, Windows audio endpoint, game controller, gaze tracker, and accessibility switch expose very different APIs. A portable interaction library should not import all of them merely because each can participate in an interaction.

The reusable part is the semantic boundary that remains after a platform-specific adapter has translated its native details.

## 2. Theory: core, adapter, host

- **Core** carries the smallest stable source-neutral values shared by consumers.
- **Adapter** owns native APIs, acquisition, callbacks, device lifecycle, and conversion from platform events to source-neutral values.
- **Host** owns application vocabulary, context, validation, authorization, policy, execution, and presentation choice.

The minimum-intersection principle says that a shared core should contain only the semantics genuinely common to its consumers. A feature shared by one platform belongs in its adapter until independent consumers demonstrate a stable common contract.

## 3. Model: keep platform mechanics at the edge

```text
Browser APIs ---- browser adapter ----+
                                      |
Windows APIs ---- Windows adapter ----+--> FSM_UserIO core values
                                      |             |
Controller SDK -- controller adapter-+             v
                                               host interpretation
                                               policy / authorization
                                               execution
```

The arrows describe a possible data flow. They do not assert that every adapter exists or that UserIO automatically discovers or binds devices.

## 4. Implementation: the current separation

The core project targets the portable .NET target and has no runtime package dependencies. It does not reference browser APIs, WPF, WinUI, Unity, or NAudio.

The separate `FSM_UserIO.WindowsAudio` project targets Windows and uses NAudio for system-output WASAPI loopback. Its job is to acquire and manage the native capture source and expose the source lifecycle at the platform edge. The core's `AudioCaptureSourceStatus` remains free of Windows types.

The Windows adapter has its own tests and runnable sample. Those tests use an injected fake capture source to exercise lifecycle, callbacks, concurrency, disposal, and failure handling. This is useful deterministic evidence about adapter logic, but it is not proof that a physical output endpoint works on a particular Windows machine.

Browser audio capture remains browser-owned and subject to secure-context, browser-picker, and operating-system permission behavior. The Audio Capture Lab is an interactive browser exhibit; it is not a compiled .NET consumer or a substitute for device acceptance.

## 5. Evidence and limits

- [Core project](../../TheSingularityWorkshop.FSM_UserIO.csproj) is the portable contract assembly.
- [Windows adapter project](../../src/FSM_UserIO.WindowsAudio/FSM_UserIO.WindowsAudio.csproj) is the platform-specific boundary.
- [Windows adapter tests](../../tests/FSM_UserIO.WindowsAudio.Tests/WindowsSystemAudioLoopbackCaptureTests.cs) exercise adapter behavior with a fake source.
- [Windows loopback sample](../../samples/WindowsLoopbackSample/README.md) documents how to run the adapter and verify a real endpoint.
- [Architecture](../ARCHITECTURE.md) and [Ownership Matrix](../OWNERSHIP_MATRIX.md) record the dependency direction.

The Windows adapter workflow has passed its fake-based CI tests, but real-device output capture, endpoint removal/reselection, and hardware-specific format behavior remain manual verification gates. Do not claim a physical Windows device test from a green CI run.

## 6. Apply it

A second platform wants to capture system audio.

1. Should it add its native SDK to the core? No.
2. Should it implement the source acquisition and resource lifecycle in its adapter? Yes.
3. Which contract should both adapters report through if their source semantics match? The source-neutral audio status contract.
4. Should a second platform-specific behavior become a core type automatically? No; first establish a shared consumer need and stable semantics.

**Design rule:** put native mechanics at the edge and keep the core to the minimum intersection.

---

**Next:** [08 — Trace an Interaction from Source to Host Decision](08-TRACE-INTERACTION-END-TO-END.md) follows the actual development-source consumer sample and separates it from the published Alpha 1 package.

---

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop avatar" width="200" /></p>
