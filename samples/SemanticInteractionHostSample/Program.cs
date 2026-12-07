if (args.Length > 1 || (args.Length == 1 && args[0] != "--self-test"))
{
    Console.Error.WriteLine("Usage: SemanticInteractionHostSample [--self-test]");
    Environment.ExitCode = 64;
    return;
}

using System.Text;
using TheSingularityWorkshop.FSM_UserIO;

var keyboardCapability = new InteractionCapability("keyboard.confirm", InteractionMode.Express);
var voiceCapability = new InteractionCapability("voice.transcript", InteractionMode.Express);

var keyboardInteraction = FromKeyboard("Enter");
var voiceInteraction = FromVoice("confirm order");
var destructiveInteraction = FromKeyboard("Delete");

var keyboardFeedback = HostPolicy(keyboardInteraction);
var voiceFeedback = HostPolicy(voiceInteraction);
var destructiveFeedback = HostPolicy(destructiveInteraction);

if (keyboardInteraction.Intent != voiceInteraction.Intent)
{
    throw new InvalidOperationException("Different source adapters did not converge on the same semantic intent.");
}

if (keyboardFeedback.Kind != FeedbackKind.Accepted
    || voiceFeedback.Kind != FeedbackKind.Accepted
    || destructiveFeedback.Kind != FeedbackKind.Rejected)
{
    throw new InvalidOperationException("The host policy did not produce the expected feedback.");
}

Console.WriteLine("FSM_UserIO development-source semantic interaction sample");
Console.WriteLine($"Capability: {keyboardCapability.Name} ({keyboardCapability.Mode})");
Console.WriteLine($"Capability: {voiceCapability.Name} ({voiceCapability.Mode})");
Print(keyboardInteraction, keyboardFeedback);
Print(voiceInteraction, voiceFeedback);
Print(destructiveInteraction, destructiveFeedback);
Console.WriteLine("Verified: keyboard and voice inputs converge on the same intent.");
Console.WriteLine("Boundary: host feedback reports a decision; no operation was executed.");

static SemanticInteraction FromKeyboard(string key) =>
    CreateInteraction(
        source: "keyboard",
        observation: $"key.{key.ToLowerInvariant()}",
        expression: key == "Delete" ? "delete-order" : "confirm-order",
        intent: key == "Delete" ? "delete-order" : "confirm-order");

static SemanticInteraction FromVoice(string transcript)
{
    var normalized = transcript.Trim().ToLowerInvariant();
    var intent = normalized == "confirm order" ? "confirm-order" : "unrecognized-expression";
    return CreateInteraction(
        source: "voice-transcript",
        observation: "speech.transcript-available",
        expression: normalized,
        intent: intent);
}

static SemanticInteraction CreateInteraction(
    string source,
    string observation,
    string expression,
    string intent) =>
    new(
        new SemanticIntent(intent),
        new InteractionContext(Guid.NewGuid(), ParticipantId: "sample-operator"),
        new SemanticObservation(observation, DateTimeOffset.UtcNow, source, Confidence: 1d),
        new SemanticExpression(expression, DateTimeOffset.UtcNow, source),
        new SemanticPayload(
            "text/plain",
            "fsm-userio.sample-expression.v1",
            Encoding.UTF8.GetBytes(expression)));

static SemanticFeedback HostPolicy(SemanticInteraction interaction)
{
    // This policy belongs to the host application, not to FSM_UserIO.
    var accepted = interaction.Intent.Name == "confirm-order";
    return new SemanticFeedback(
        interaction.Context.CorrelationId,
        accepted ? FeedbackKind.Accepted : FeedbackKind.Rejected,
        accepted
            ? "Host accepted the request for further handling."
            : "Host rejected the request; no operation was performed.");
}

static void Print(SemanticInteraction interaction, SemanticFeedback feedback)
{
    Console.WriteLine(
        $"{interaction.Observation?.Source,-16} -> {interaction.Intent.Name,-24} -> {feedback.Kind}");
}
