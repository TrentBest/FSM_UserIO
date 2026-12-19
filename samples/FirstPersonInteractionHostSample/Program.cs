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
var sourceLoss = FromTouch(0d, 0d, Guid.Parse("10000000-0000-0000-0000-000000000004"));

Require(keyboardMove.Intent.Name == "workshop.navigation.move", "Keyboard movement did not map to the move intent.");
Require(touchMove.Intent == keyboardMove.Intent, "Keyboard and touch did not converge on the same move intent.");
Require(pointerLook.Intent.Name == "workshop.navigation.look", "Pointer movement did not map to the look intent.");

var start = new PlayerState(0d, 0d, 0d, 0d);
var moved = ApplyMove(start, keyboardMove);
var looked = ApplyLook(moved, pointerLook);
Require(moved.Z < start.Z, "Forward movement did not move along the initial forward axis.");
Require(looked.YawDegrees == -90d && looked.PitchDegrees == -12d, "Unrestricted yaw or bounded pitch was not applied.");
Require(looked.X == moved.X && looked.Z == moved.Z, "Look unexpectedly changed player position.");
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
Console.WriteLine($"Move intent: {keyboardMove.Intent.Name}; source={keyboardMove.Observation?.Source}; correlation={keyboardMove.Context.CorrelationId}");
Console.WriteLine($"Look intent: {pointerLook.Intent.Name}; source={pointerLook.Observation?.Source}; yaw={observer.YawDegrees:F1}; pitch={observer.PitchDegrees:F1}");
Console.WriteLine($"Observer snapshot: x={observer.X:F2}; z={observer.Z:F2}; yaw={observer.YawDegrees:F1}; pitch={observer.PitchDegrees:F1}");
Console.WriteLine("Verified: keyboard and touch movement converge on one source-neutral semantic intent.");
Console.WriteLine("Verified: movement and look are independently applied and replayed from recorded observations.");
Console.WriteLine("Verified: non-finite input is rejected and source loss produces no continued movement.");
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
