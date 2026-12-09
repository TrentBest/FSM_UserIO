using System;
using TheSingularityWorkshop.FSM_UserIO;

// Generated from the FSM_UserIO Interaction Observatory's default creator values.
// The host remains responsible for interpretation, validation, authorization, and execution.
var capability = new InteractionCapability("manual-control", InteractionMode.Act);
var observation = new SemanticObservation("switch.activated", DateTimeOffset.UtcNow, Source: "workshop-console");
var expression = new SemanticExpression("request.open-airlock", DateTimeOffset.UtcNow, Source: "workshop-console");
var intent = new SemanticIntent("open.airlock");
var context = new InteractionContext(Guid.NewGuid());
var interaction = new SemanticInteraction(intent, context, observation, expression);

Console.WriteLine($"Capability: {capability.Name} ({capability.Mode})");
Console.WriteLine($"Intent: {interaction.Intent.Name}");
Console.WriteLine($"Correlation: {interaction.Context.CorrelationId}");
Console.WriteLine("UserIO carried the interaction; the host must decide what happens next.");
