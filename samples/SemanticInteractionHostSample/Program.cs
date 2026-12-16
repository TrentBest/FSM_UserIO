using System.Text;
using TheSingularityWorkshop.FSM_UserIO;

if (args.Length > 1 || (args.Length == 1 && args[0] != "--self-test"))
{
    Console.Error.WriteLine("Usage: SemanticInteractionHostSample [--self-test]");
    Environment.ExitCode = 64;
    return;
}

var keyboardCapability = new InteractionCapability("keyboard.confirm", InteractionMode.Express);
var voiceCapability = new InteractionCapability("voice.transcript", InteractionMode.Express);
var agentCapability = new InteractionCapability("planning-agent.propose", InteractionMode.Express);

var keyboardInteraction = FromKeyboard("Enter");
var voiceInteraction = FromVoice("confirm order");
var destructiveInteraction = FromKeyboard("Delete");
var agentProposal = FromAgentProposal("confirm order");

var keyboardFeedback = HostPolicy(keyboardInteraction);
var voiceFeedback = HostPolicy(voiceInteraction);
var destructiveFeedback = HostPolicy(destructiveInteraction);
var agentFeedback = HostPolicy(agentProposal);

if (keyboardInteraction.Intent != voiceInteraction.Intent)
{
    throw new InvalidOperationException("Different source adapters did not converge on the same semantic intent.");
}

if (keyboardFeedback.Kind != FeedbackKind.Accepted
    || voiceFeedback.Kind != FeedbackKind.Accepted
    || destructiveFeedback.Kind != FeedbackKind.Rejected
    || agentFeedback.Kind != FeedbackKind.ClarificationRequired)
{
    throw new InvalidOperationException("The host policy did not produce the expected feedback.");
}

Console.WriteLine("FSM_UserIO development-source semantic interaction sample");
Console.WriteLine($"Capability: {keyboardCapability.Name} ({keyboardCapability.Mode})");
Console.WriteLine($"Capability: {voiceCapability.Name} ({voiceCapability.Mode})");
Console.WriteLine($"Capability: {agentCapability.Name} ({agentCapability.Mode})");
Print(keyboardInteraction, keyboardFeedback);
Print(voiceInteraction, voiceFeedback);
Print(destructiveInteraction, destructiveFeedback);
Print(agentProposal, agentFeedback);
Console.WriteLine("Verified: keyboard and voice inputs converge on the same intent.");
Console.WriteLine("Verified: a software-agent proposal remains distinct and requires host clarification.");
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

static SemanticInteraction FromAgentProposal(string proposal)
{
    var normalized = proposal.Trim().ToLowerInvariant();
    return CreateInteraction(
        source: "planning-agent",
        observation: "agent.proposal-created",
        expression: $"proposal:{normalized.Replace(' ', '-')}",
        intent: normalized == "confirm order" ? "confirm-order" : "unrecognized-expression",
        participantId: "planning-agent");
}

static SemanticInteraction CreateInteraction(
    string source,
    string observation,
    string expression,
    string intent,
    string participantId = "sample-operator") =>
    new(
        new SemanticIntent(intent),
        new InteractionContext(Guid.NewGuid(), ParticipantId: participantId),
        new SemanticObservation(observation, DateTimeOffset.UtcNow, source, Confidence: 1d),
        new SemanticExpression(expression, DateTimeOffset.UtcNow, source),
        new SemanticPayload(
            "text/plain",
            "fsm-userio.sample-expression.v1",
            Encoding.UTF8.GetBytes(expression)));

static SemanticFeedback HostPolicy(SemanticInteraction interaction)
{
    // A proposal fixture is not silently promoted to an accepted human request.
    // This is host-owned review policy; the source label is not authentication.
    var requiresReview = interaction.Expression?.Name.StartsWith("proposal:", StringComparison.Ordinal) == true;
    var accepted = interaction.Intent.Name == "confirm-order" && !requiresReview;
    var kind = requiresReview
        ? FeedbackKind.ClarificationRequired
        : accepted ? FeedbackKind.Accepted : FeedbackKind.Rejected;
    var message = kind switch
    {
        FeedbackKind.Accepted => "Host accepted the request for further handling.",
        FeedbackKind.ClarificationRequired => "Host requires review before accepting this agent proposal.",
        _ => "Host rejected the request; no operation was performed."
    };
    return new SemanticFeedback(interaction.Context.CorrelationId, kind, message);
}

static void Print(SemanticInteraction interaction, SemanticFeedback feedback)
{
    Console.WriteLine(
        $"{interaction.Observation?.Source,-16} -> {interaction.Intent.Name,-24} -> {feedback.Kind}");
}
