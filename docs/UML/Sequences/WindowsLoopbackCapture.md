<!-- The Singularity Workshop moniker -->
<p align="center"><a href="https://github.com/TrentBest"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop animated moniker" width="720" /></a></p>

# Windows loopback capture — source-traced sequences

**Evidence class:** source-derived sequence views, manually authored against `development`; deterministic lifecycle behavior is cross-checked by the fake-backed Windows adapter tests. These are not runtime traces or physical-device acceptance.

**Source:** [WindowsSystemAudioLoopbackCapture.cs](../../src/FSM_UserIO.WindowsAudio/WindowsSystemAudioLoopbackCapture.cs)  
**Tests:** [WindowsSystemAudioLoopbackCaptureTests.cs](../../tests/FSM_UserIO.WindowsAudio.Tests/WindowsSystemAudioLoopbackCaptureTests.cs)

## Start and capture callback

The public `Start()` operation enters the serialized lifecycle boundary. It creates one native capture session, attaches callbacks, advances the source-neutral status, and starts capture. The callback can race with the return from `StartRecording()`; the session callback gate prevents the caller from overwriting an already-confirmed stop with a stale `Capturing` status.

```mermaid
sequenceDiagram
    participant Host
    participant Adapter as WindowsSystemAudioLoopbackCapture
    participant Factory as Capture factory / NAudio
    participant Session
    participant Status as Status queue
    participant Consumer

    Host->>Adapter: Start()
    Adapter->>Adapter: ExecuteLifecycle / lifecycle gate
    Adapter->>Factory: Create(endpointId)
    Factory-->>Adapter: capture
    Adapter->>Session: Attach DataAvailable + RecordingStopped
    Adapter->>Status: RequestPending -> Ready
    Adapter->>Factory: StartRecording()
    Factory-->>Session: DataAvailable(buffer, bytesRecorded)
    Session->>Session: CallbackGate; reject if Closing
    Session->>Session: Copy exactly bytesRecorded; record native format
    Session-->>Consumer: AudioDataAvailable(copied event args)
    Factory-->>Session: RecordingStopped(exception?)
    Session->>Session: Complete StopSignal
    Session->>Status: Ready or Failed (unless Closing/stale session)
    Adapter->>Session: Check StopSignal under CallbackGate
    Adapter->>Status: Capturing only if stop not already confirmed
    Adapter-->>Host: Current Status
    Adapter->>Status: Drain queued StatusChanged after lifecycle gate
```

**Important ordering:** data is copied while holding the session callback gate, but consumer handlers run after that gate is released. A callback never takes the lifecycle gate because `Stop()` waits for the callback's stop signal. Public status notifications are drained after the lifecycle gate is released, so a subscriber can coordinate with another thread that calls `Stop()`.

## Stop, timeout, and retry

```mermaid
sequenceDiagram
    participant Host
    participant Adapter
    participant Native as NAudio capture
    participant Callback as RecordingStopped callback
    participant Session

    Host->>Adapter: Stop()
    Adapter->>Adapter: ExecuteLifecycle / lifecycle gate
    alt stop not already confirmed and status is Capturing
        Adapter->>Native: StopRecording()
        Native-->>Callback: RecordingStopped
        Callback->>Session: Complete StopSignal
        Callback-->>Adapter: Return without lifecycle lock
    else callback already confirmed
        Note over Adapter,Callback: No second native stop request
    end
    Adapter->>Session: Wait(StopSignal, stopTimeout)
    alt callback confirms before timeout
        Session-->>Adapter: StopSignal completed
        Adapter->>Session: ReleaseSession
        Adapter->>Native: Unsubscribe handlers; wait active copies; Dispose
        Adapter-->>Host: Stop returns
    else timeout expires
        Adapter->>Adapter: Set Failed / capture-stop-failed
        Note over Adapter,Session: Keep native session owned; do not dispose
        Adapter-->>Host: TimeoutException
        Callback-->>Session: Delayed stop confirmation
        Host->>Adapter: Retry Stop()
        Adapter->>Session: Observe completed StopSignal
        Adapter->>Native: ReleaseSession / Dispose
        Adapter-->>Host: Stop returns
    end
```

A timeout is not permission to abandon the native resource. The adapter retains the session and blocks replacement by another start until shutdown is confirmed and cleanup completes. The test `Stop_timeout_retains_session_until_callback_confirms_shutdown` exercises this rule.

## Dispose and callback quiescence

```mermaid
sequenceDiagram
    participant Host
    participant Adapter
    participant Session
    participant Native
    participant Consumer

    Host->>Adapter: Dispose()
    Adapter->>Adapter: ExecuteLifecycle / lifecycle gate
    Adapter->>Adapter: StopCore()
    Adapter->>Session: Wait for StopSignal
    Session-->>Adapter: Stop confirmed
    Adapter->>Session: ReleaseSession()
    Adapter->>Session: Set Closing = true
    Adapter->>Native: Unsubscribe data and stop handlers
    Adapter->>Session: Wait while ActiveCopies != 0
    Note over Session,Consumer: Wait covers only native-buffer copy, not consumer handlers
    Adapter->>Native: Dispose()
    Adapter->>Adapter: _session = null; _disposed = true
    Adapter-->>Host: Dispose returns
```

If stop confirmation times out, `Dispose()` throws before setting `_disposed`; the adapter retains its session and can be disposed again after the delayed callback arrives. During release, the adapter prevents new buffer copies, detaches native handlers, waits only for any in-progress copy section, and then disposes the native capture object. User subscriber code is deliberately outside the copy gate, allowing a subscriber to call `Stop()` reentrantly.

## Activity: data callback and subscriber isolation

```mermaid
flowchart TD
    A[Native DataAvailable] --> B{BytesRecorded > 0?}
    B -->|No| Z[Return]
    B -->|Yes| C[Enter session CallbackGate]
    C --> D{Session Closing?}
    D -->|Yes| Z
    D -->|No| E[Increment ActiveCopies]
    E --> F[Copy exactly BytesRecorded bytes and format]
    F --> G[Decrement ActiveCopies; pulse when zero]
    G --> H[Release CallbackGate]
    H --> I[Invoke each AudioDataAvailable subscriber]
    I --> J{Subscriber throws?}
    J -->|No| K[Continue to next subscriber]
    J -->|Yes| L[Notify SubscriberFaulted handlers]
    L --> K
    K --> M[Return from callback]
```

Each event invocation receives one copied array shared among that event's subscribers. The array is mutable; subscribers are instructed to treat it as read-only during dispatch. The implementation does not normalize the sample format or promise queueing/backpressure.

## Activity: lifecycle status notification drain

```mermaid
flowchart TD
    A[SetStatus] --> B[Lock status gate; update snapshot and enqueue]
    B --> C{Lifecycle gate held by current thread?}
    C -->|Yes| D[Defer notification drain]
    C -->|No| E[Become queue drainer if none active]
    E --> F[Dequeue one status under status gate]
    F --> G[Invoke StatusChanged handlers without queue lock]
    G --> H{More queued statuses?}
    H -->|Yes| F
    H -->|No| I[Release drainer ownership]
    I --> J{Producer raced with empty-queue check?}
    J -->|Yes| E
    J -->|No| K[Return]
    D --> L[Public lifecycle operation exits lifecycle gate]
    L --> E
```

The queue preserves publication order for status values enqueued through `SetStatus`. Subscriber exceptions are isolated and forwarded to `SubscriberFaulted`; exceptions from the diagnostic event itself are swallowed so diagnostics cannot destabilize capture or cleanup.

## Verification map

| Behavior | Source location / test evidence |
|---|---|
| One session for concurrent starts | `ExecuteLifecycle`, `StartCore`; `Concurrent_start_calls_create_only_one_capture_session` |
| Stop callback racing with start completion | `StartCore` callback-gate check; `Start_does_not_overwrite_a_stop_that_occurs_during_start` |
| Callback copy and subscriber fault isolation | `OnDataAvailable`, `NotifySubscribers`; `Data_subscriber_failure_is_reported_without_blocking_later_subscribers` |
| No deadlock when a status subscriber waits for another thread | `ExecuteLifecycle`, `DrainStatusNotifications`; `Status_changed_subscriber_can_wait_for_another_thread_to_stop_without_deadlock` |
| Stop timeout retains native session | `StopCore`, `ReleaseSession`; `Stop_timeout_retains_session_until_callback_confirms_shutdown` |
| Dispose timeout is retryable | `DisposeCore`; `Dispose_timeout_retains_session_and_can_be_retried_after_stop_confirmation` |
| Concurrent stop/dispose and reentrant stop | lifecycle gate and callback dispatch; `Concurrent_stop_and_dispose_release_capture_exactly_once`, `Data_subscriber_can_stop_capture_reentrantly` |

All listed adapter tests use an injected fake capture source. Physical WASAPI capture, real endpoint enumeration, real endpoint-removal behavior, and device-specific audio fidelity remain separate acceptance work.

## Related documentation

- [Adapter type reference](../Types/WindowsSystemAudioLoopbackCapture.md)
- [Adapter class neighborhood](../Neighborhoods/WindowsSystemAudioLoopbackCapture.md)
- [Audio capture source contract](../../AUDIO_CAPTURE_CONTRACT.md)
- [Windows loopback decision and verification gate](../../WINDOWS_SYSTEM_AUDIO_LOOPBACK.md)
- [Test traceability](../../TEST_TRACEABILITY.md)

---
<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop avatar" width="200" /></p>
