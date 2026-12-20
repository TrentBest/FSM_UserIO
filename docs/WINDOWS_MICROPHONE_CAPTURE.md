<!-- The Singularity Workshop moniker -->
<p align="center"><a href="https://github.com/TrentBest"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Renderer/development/docs/assets/moniker.svg" alt="The Singularity Workshop — animated workshop moniker" width="720" /></a></p>

# Windows microphone capture: manual verification

## Scope

`WindowsMicrophoneCapture` acquires one Windows capture/input endpoint through WASAPI. It is deliberately separate from `WindowsSystemAudioLoopbackCapture`, which captures system playback. The adapter reports `AudioCaptureSourceKind.Microphone` and forwards the native sample format; it does not mix, resample, store, stream, or publish audio.

The host must disclose recording and obtain any required consent before calling `Start()`. A successful build or fake-backed test is not hardware evidence.

## Endpoint selection

1. Run the Windows microphone sample/host on a Windows 10/11 machine.
2. Call `WindowsMicrophoneCapture.GetInputEndpoints()` and record the endpoint friendly name and opaque ID (do not publish the ID).
3. Confirm the default multimedia and communications flags correspond to the intended Windows input device.
4. Select the intended endpoint explicitly, or omit the ID to use the Windows default multimedia capture endpoint.

## Capture verification

1. Confirm the application has the appropriate Windows microphone privacy permission and the intended input device is enabled.
2. Start capture only after the host's explicit user action and consent flow.
3. Record the reported sample rate, channel count, bit depth, and encoding from `AudioDataAvailable`.
4. Speak a short test phrase and verify that one or more non-empty buffers arrive and contain non-zero sample data.
5. Stop, dispose, and start a fresh session. Confirm callbacks stop after disposal and no stale session remains.
6. While capturing, disconnect/disable the selected microphone if practical. Record the resulting status/error and verify the session can be cleaned up and retried.
7. Repeat with a different input endpoint and compare the reported native format.

## Evidence record

For each manual run, record:

- Windows edition/build and machine class.
- Endpoint friendly name (never publish the opaque endpoint ID).
- Whether it was the default multimedia and/or communications endpoint.
- Sample rate, channel count, bit depth, and encoding.
- Whether non-empty, non-zero buffers arrived during the spoken test.
- Stop/restart and device-removal behavior.
- Any privacy prompt or OS setting involved.

Do not mark the adapter hardware-verified until this record is captured from a real Windows microphone. The deterministic CI tests prove lifecycle behavior using fakes only.


---

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop avatar" width="200" /></p>
