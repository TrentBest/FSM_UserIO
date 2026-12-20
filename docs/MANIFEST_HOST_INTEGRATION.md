<!-- The Singularity Workshop moniker -->
<p align="center"><a href="https://github.com/TrentBest"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Renderer/development/docs/assets/moniker.svg" alt="The Singularity Workshop — animated workshop moniker" width="720" /></a></p>

# Manifest-loaded host integration contract

## Purpose

The Workshop is converging on manifest-loaded application hosts: AnyApp, WebApp, MyVR, ServerApp, and ConsoleApp. This document defines the stable FSM_UserIO boundary those hosts can share. It is an integration contract and review checklist—not a claim that all five hosts already load this repository or that a universal manifest schema has been implemented here.

**The host chooses and composes capabilities. The source adapter observes a real event. The application maps it to semantic meaning. FSM_UserIO carries that meaning. The host retains authority.**

## Shared flow

```text
manifest / host composition
          |
          v
selected platform + source adapters
          |
          v
source-specific observation
          |
          v
host-owned semantic mapping
          |
          v
FSM_UserIO interaction envelope
          |
          v
host policy / validation / authorization
          |
          v
domain operation / runtime execution
          |
          v
semantic feedback to the active surface
```

This is a responsibility flow, not a mandatory package-reference graph. A manifest may select an adapter or capability, but its presence does not prove that a device is connected, permissioned, trusted, or currently available.

## Host responsibilities

| Host | Source and presentation responsibilities | FSM_UserIO boundary |
|---|---|---|
| AnyApp | Compose the selected application/runtime from its manifest and available host capabilities. | Map a real application interaction into semantic values; do not make the core responsible for manifest parsing or composition. |
| WebApp | Own browser event acquisition, browser permission prompts, page lifecycle, and web presentation. | Convert supported browser events into application-owned semantic intent; browser values remain untrusted. |
| MyVR | Own OpenXR/device acquisition, controller and hand lifecycle, coordinate frames, tracking confidence/loss, and VR presentation. | Map deliberate, meaningful device interactions; raw pose and tracking telemetry remain MyVR-owned context. |
| ServerApp | Own authenticated service endpoints, secrets, transport, host policy, and server-side execution. | Validate all incoming interaction data independently; never treat a client-supplied intent as authorization. |
| ConsoleApp | Own terminal input/output, process lifecycle, and command-line presentation. | Map explicit user commands or selected application events to the same semantic vocabulary where meaning is shared. |

A host may not support every source. It must advertise or expose only capabilities it can actually provide in the current session. Capability description is not a permission grant.

## Stable semantic envelope

Use the development-source contracts documented in [API Contracts](API_CONTRACTS.md):

- `InteractionCapability` describes a form's capability and mode.
- `SemanticObservation` carries source-supplied evidence.
- `SemanticExpression` carries a proposal or communicated value.
- `SemanticIntent` names application-owned meaning.
- `InteractionContext` carries correlation context.
- `SemanticInteraction` groups the intent and optional context/evidence/expression/payload.
- `SemanticFeedback` reports a producer's outcome category.

Do not invent a universal device enum, actor hierarchy, manifest schema, transport protocol, identity system, or authorization model in FSM_UserIO. Payload schemas and intent names belong to the consuming application/domain. Correlation is not authentication, deduplication, or replay protection.

## Manifest and dependency rules

1. The manifest/host composition layer selects and configures available components; FSM_UserIO does not parse manifests or load assemblies.
2. Platform-specific acquisition stays in the host or a platform adapter. Keep framework, browser, Android, OpenXR, and device SDK types out of the platform-neutral core.
3. The adapter reports what happened. The consumer maps it to an application-owned intent. Do not infer domain meaning from a raw source label.
4. The host independently validates schema/version, caller/session, domain state, authorization, freshness, and replay policy as appropriate.
5. Only the owning host/runtime performs effects. Return feedback only after the host has a real result to report.
6. Keep optional adapters outside the core dependency graph. A consumer package reference must follow the Workshop's exact-commit dependency-policy gate and explicit owner approval.

## Package truth

The published `0.1.0-alpha.1` package exposes the earlier `SemanticIntent` baseline. The expanded envelope above is present on `development` and is not available to package consumers until a separately authorized release. A successful Pages deployment or development build does not authorize NuGet publication or `master` promotion.

MyVR's current integration coordination remains in [MyVR issue #6](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/issues/6), [FSM_UserIO issue #15](https://github.com/TrentBest/FSM_UserIO/issues/15), and the [CiAi dependency-policy gate #21](https://github.com/TrentBest/TheSingularityWorkshop.CiAi/issues/21). Do not add a MyVR package reference until that exact-commit gate is implemented, green, and explicitly approved.

## Consumer acceptance checklist

- [ ] The host documents which manifest-selected adapters/capabilities are actually available at runtime.
- [ ] Source acquisition and semantic mapping are separate, testable responsibilities.
- [ ] Two different sources can express the same application-owned intent without leaking device types into the domain.
- [ ] Raw pose, telemetry, timestamps, and source labels are not mistaken for identity, trust, or authorization.
- [ ] Host policy rejects malformed, stale, unauthorized, or unsupported requests before effects.
- [ ] Correlation IDs are not treated as replay protection or deduplication.
- [ ] Feedback reflects a real host decision and is not emitted as proof of execution prematurely.
- [ ] Tests cover source loss, cancellation, invalid values, and host denial.
- [ ] Package references are pinned to approved commits/releases and pass the dependency-policy gate.
- [ ] The visitor-facing Pages exhibit labels simulations and unimplemented integrations honestly.

## Current evidence and limits

FSM_UserIO already has a browser Interaction Observatory, a Source Convergence Lab, a compile-verified first-person navigation consumer, and a compile-verified visitor-generated starter. These demonstrate the semantic boundary and development-source contracts. They do not demonstrate that AnyApp, WebApp, MyVR, ServerApp, or ConsoleApp currently load a shared manifest or all consume this package.

The next integration proof should be a single real host path: manifest-selected source adapter → semantic mapping → host validation → observable result. Add other hosts only when their concrete source and runtime requirements are evidenced.

---

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop avatar" width="200" /></p>
