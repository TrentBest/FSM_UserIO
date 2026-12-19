using System.Text.Json;
using TheSingularityWorkshop.FSM_UserIO;

if (args.Length > 0 && (args.Length != 1 || args[0] != "--self-test"))
{
    Console.Error.WriteLine("Usage: FirstPersonInteractionHostSample [--self-test]");
    Environment.ExitCode = 64;
    return;
}

var keyboardMove = FromKeyboard("w", Guid.Parse("10000000-0000-0000-0000-000000000001"));
var touchMove = FromTouch(1d, 0d, Guid.Parse("10000000-0000-0000-0000-000000000002"));
var pointerLook = FromPointer(270d, -12d, Guid.Parse("10000000-0000-0000-0000-000000000003"));
var inspect = FromInspect("define", Guid.Parse("10000000-0000-0000-0000-000000000006"));
var moveCapability = new InteractionCapability("navigation.move", InteractionMode.Express);
var lookCapability = new InteractionCapability("navigation.look", InteractionMode.Express);
var inspectCapability = new InteractionCapability("station.inspect", InteractionMode.Act);
var sourceLoss = FromTouch(0d, 0d, Guid.Parse("10000000-0000-0000-0000-000000000004"));

Require(keyboardMove.Intent.Name == "workshop.navigation.move", "Keyboard movement did not map to the move intent.");
Require(touchMove.Intent == keyboardMove.Intent, "Keyboard and touch did not converge on the same move intent.");
Require(pointerLook.Intent.Name == "workshop.navigation.look", "Pointer movement did not map to the look intent.");
Require(inspect.Intent.Name == "workshop.navigation.inspect", "Inspection was not kept distinct from movement and look.");

var start = new PlayerState(0d, 0d, 0d, 0d);
var moved = ApplyMove(start, keyboardMove);
var looked = ApplyLook(moved, pointerLook);
Require(moved.Z < start.Z, "Forward movement did not move along the initial forward axis.");
Require(looked.YawDegrees == -90d && looked.PitchDegrees == -12d, "Unrestricted yaw or bounded pitch was not applied.");
Require(looked.X == moved.X && looked.Z == moved.Z, "Look unexpectedly changed player position.");
var inspectAccepted = HostInspectPolicy(inspect, withinRange: true);
var inspectRejected = HostInspectPolicy(inspect, withinRange: false);
Require(inspectAccepted.Kind == FeedbackKind.Accepted && inspectRejected.Kind == FeedbackKind.Rejected, "Inspection was not gated by host proximity policy.");
var afterSourceLoss = ApplyMove(looked, sourceLoss);
Require(afterSourceLoss.X == looked.X && afterSourceLoss.Z == looked.Z, "A lost/released source continued moving the player.");
try
{
    _ = FromTouch(double.NaN, 0d, Guid.Parse("10000000-0000-0000-0000-000000000005"));
    throw new InvalidOperationException("Non-finite input was not rejected.");
}
catch (ArgumentOutOfRangeException)
{
    // Invalid adapter values are rejected before they enter the semantic envelope.
}

var replayA = Replay([keyboardMove, pointerLook]);
var replayB = Replay([keyboardMove, pointerLook]);
Require(replayA == replayB, "Recorded source observations did not replay deterministically.");

var observer = new ObserverSnapshot(looked.X, looked.Z, looked.YawDegrees, looked.PitchDegrees);
Console.WriteLine("FSM_UserIO first-person semantic interaction consumer");
Console.WriteLine($"Capability: {moveCapability.Name} ({moveCapability.Mode}); {lookCapability.Name} ({lookCapability.Mode}); {inspectCapability.Name} ({inspectCapability.Mode})");
Console.WriteLine($"Move intent: {keyboardMove.Intent.Name}; source={keyboardMove.Observation?.Source}; correlation={keyboardMove.Context.CorrelationId}");
Console.WriteLine($"Look intent: {pointerLook.Intent.Name}; source={pointerLook.Observation?.Source}; yaw={observer.YawDegrees:F1}; pitch={observer.PitchDegrees:F1}");
Console.WriteLine($"Inspect intent: {inspect.Intent.Name}; host feedback={inspectAccepted.Kind}/{inspectRejected.Kind}");
Console.WriteLine($"Observer snapshot: x={observer.X:F2}; z={observer.Z:F2}; yaw={observer.YawDegrees:F1}; pitch={observer.PitchDegrees:F1}");
Console.WriteLine("Verified: keyboard and touch movement converge on one source-neutral semantic intent.");
Console.WriteLine("Verified: movement and look are independently applied and replayed from recorded observations.");
Console.WriteLine("Verified: non-finite input is rejected and source loss produces no continued movement.");
Console.WriteLine("Verified: inspection is a distinct host-gated semantic intent.");
Console.WriteLine("Boundary: the host owns player/camera state; the simulation receives an explicit observer snapshot.");

static SemanticInteraction FromKeyboard(string key, Guid correlationId)
{
    var (forward, strafe) = key.ToLowerInvariant() switch
    {
        "w" or "arrowup" => (1d, 0d),
        "s" or "arrowdown" => (-1d, 0d),
        "a" or "arrowleft" => (0d, -1d),
        "d" or "arrowright" => (0d, 1d),
        _ => throw new ArgumentOutOfRangeException(nameof(key), "Unsupported navigation key.")
    };
    return Create("keyboard", "keyboard.key-down", "move.axis", "workshop.navigation.move",
        new NavigationDelta(forward, strafe, 0d, 0d), correlationId);
}

static SemanticInteraction FromTouch(double forward, double strafe, Guid correlationId) =>
    Create("touch", "touch.control-change", "move.axis", "workshop.navigation.move",
        new NavigationDelta(forward, strafe, 0d, 0d), correlationId);

static SemanticInteraction FromPointer(double yawDeltaDegrees, double pitchDeltaDegrees, Guid correlationId) =>
    Create("pointer", "pointer.relative-motion", "look.delta", "workshop.navigation.look",
        new NavigationDelta(0d, 0d, yawDeltaDegrees, pitchDeltaDegrees), correlationId);

static SemanticInteraction Create(
    string source,
    string observationName,
    string expressionName,
    string intentName,
    NavigationDelta delta,
    Guid correlationId)
{
    Validate(delta);
    var bytes = JsonSerializer.SerializeToUtf8Bytes(delta);
    return new SemanticInteraction(
        new SemanticIntent(intentName),
        new InteractionContext(correlationId, ParticipantId: "sample-visitor"),
        new SemanticObservation(observationName, DateTimeOffset.UnixEpoch, source, Confidence: 1d),
        new SemanticExpression(expressionName, DateTimeOffset.UnixEpoch, source),
        new SemanticPayload("application/json", "fsm-userio.first-person-navigation.v1", bytes));
}

static PlayerState ApplyMove(PlayerState state, SemanticInteraction interaction)
{
    Require(interaction.Intent.Name == "workshop.navigation.move", "Expected a movement intent.");
    var delta = Read(interaction);
    var radians = state.YawDegrees * Math.PI / 180d;
    var forwardX = Math.Sin(radians);
    var forwardZ = -Math.Cos(radians);
    var rightX = Math.Cos(radians);
    var rightZ = Math.Sin(radians);
    return state with
    {
        X = state.X + (forwardX * delta.Forward + rightX * delta.Strafe) * 0.35d,
        Z = state.Z + (forwardZ * delta.Forward + rightZ * delta.Strafe) * 0.35d
    };
}

static SemanticInteraction FromInspect(string stationId, Guid correlationId) =>
    new(
        new SemanticIntent("workshop.navigation.inspect"),
        new InteractionContext(correlationId, ParticipantId: "sample-visitor"),
        new SemanticObservation("pointer-or-keyboard.activate", DateTimeOffset.UnixEpoch, "consumer-adapter", Confidence: 1d),
        new SemanticExpression("station.inspect", DateTimeOffset.UnixEpoch, "consumer-adapter"),
        new SemanticPayload("text/plain", "fsm-userio.station-reference.v1", System.Text.Encoding.UTF8.GetBytes(stationId)));

static PlayerState ApplyLook(PlayerState state, SemanticInteraction interaction)
{
    Require(interaction.Intent.Name == "workshop.navigation.look", "Expected a look intent.");
    var delta = Read(interaction);
    return state with
    {
        YawDegrees = WrapDegrees(state.YawDegrees + delta.YawDegrees),
        PitchDegrees = Math.Clamp(state.PitchDegrees + delta.PitchDegrees, -80d, 80d)
    };
}

static SemanticFeedback HostInspectPolicy(SemanticInteraction interaction, bool withinRange)
{
    Require(interaction.Intent.Name == "workshop.navigation.inspect", "Expected a station inspection intent.");
    var accepted = withinRange
        && interaction.Payload?.MediaType == "text/plain"
        && interaction.Payload.Schema == "fsm-userio.station-reference.v1";
    return new SemanticFeedback(
        interaction.Context.CorrelationId,
        accepted ? FeedbackKind.Accepted : FeedbackKind.Rejected,
        accepted ? "Host accepted station inspection." : "Host rejected inspection; no operation was performed.");
}

static PlayerState Replay(IReadOnlyList<SemanticInteraction> interactions)
{
    var state = new PlayerState(0d, 0d, 0d, 0d);
    foreach (var interaction in interactions)
    {
        state = interaction.Intent.Name switch
        {
            "workshop.navigation.move" => ApplyMove(state, interaction),
            "workshop.navigation.look" => ApplyLook(state, interaction),
            _ => throw new InvalidOperationException("Unsupported semantic navigation intent.")
        };
    }
    return state;
}

static NavigationDelta Read(SemanticInteraction interaction)
{
    if (interaction.Payload is null
        || interaction.Payload.MediaType != "application/json"
        || interaction.Payload.Schema != "fsm-userio.first-person-navigation.v1")
    {
        throw new InvalidOperationException("The host rejected an unknown navigation payload contract.");
    }

    var delta = JsonSerializer.Deserialize<NavigationDelta>(interaction.Payload.Data.Span)
        ?? throw new InvalidOperationException("The navigation payload was empty.");
    Validate(delta);
    return delta;
}

static void Validate(NavigationDelta delta)
{
    if (!double.IsFinite(delta.Forward) || !double.IsFinite(delta.Strafe)
        || !double.IsFinite(delta.YawDegrees) || !double.IsFinite(delta.PitchDegrees)
        || Math.Abs(delta.Forward) > 1d || Math.Abs(delta.Strafe) > 1d
        || Math.Abs(delta.YawDegrees) > 360d || Math.Abs(delta.PitchDegrees) > 180d)
    {
        throw new ArgumentOutOfRangeException(nameof(delta), "Navigation input must be finite and within declared adapter limits.");
    }
}

static double WrapDegrees(double value) => ((value + 180d) % 360d + 360d) % 360d - 180d;

static void Require(bool condition, string message)
{
    if (!condition)
    {
        throw new InvalidOperationException(message);
    }
}

internal sealed record NavigationDelta(double Forward, double Strafe, double YawDegrees, double PitchDegrees);
internal sealed record PlayerState(double X, double Z, double YawDegrees, double PitchDegrees);
internal sealed record ObserverSnapshot(double X, double Z, double YawDegrees, double PitchDegrees);
