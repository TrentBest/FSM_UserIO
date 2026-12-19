<!-- The Singularity Workshop moniker -->
<p align="center"><a href="https://github.com/TrentBest"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop — animated workshop moniker" width="720" /></a></p>

# GitHub Pages Consumer Guide: Semantic Interaction and AI-Assisted Experiences

This guide helps Workshop repositories build interactive GitHub Pages experiences that use the FSM_UserIO semantic boundary without pretending that a static browser page is a trusted application host.

## The important boundary

A Pages deployment is a browser client. It can collect user gestures, render feedback, and demonstrate semantic interactions. It cannot safely hold private API credentials or become the authority for protected application actions.

FSM_UserIO is not an AI model client and does not call ChatGPT, OpenAI, or another assistant. It gives a consumer a source-neutral way to describe observations, expressions, and semantic intent. The consuming application decides what an interaction means, whether it is allowed, and what happens next.

~~~text
Keyboard / pointer / touch / voice / accessibility / assistant proposal
                              |
                       Pages source adapter
                              |
                 Semantic interaction envelope
                              |
                  Host policy and authorization
                              |
             Domain operation / assistant service
                              |
                   Feedback back to the page
~~~

## Three deployment patterns

### 1. Static teaching exhibit

Use browser-local adapters and clearly label the result as a teaching model. This is the pattern used by BLACKOUT PROTOCOL and Source Convergence Lab.

- Browser events become source observations and expressions.
- The page maps those source values to consumer-owned semantic intent names.
- The page renders a local trace showing the envelope and host decision.
- No claim is made that a .NET runtime, physical device driver, remote assistant, or production authorization service is connected.

This is ideal for Pages experiences that explain a repository's abstraction.

### 2. Browser client with a trusted host

When the experience must execute real domain operations, the page sends a validated request to a separately hosted application endpoint. The host revalidates every field, authenticates the caller where required, applies policy, and returns a result.

- Keep API keys and privileged credentials on the server.
- Treat all browser-supplied values as untrusted, including intent names, source labels, timestamps, correlation IDs, and payloads.
- Use request size limits, schema/version checks, rate limits, replay protection where appropriate, and explicit authorization.
- Do not interpret a recognized capability or semantic intent as permission.
- Return an explicit accepted, rejected, clarification-required, completed, or failed result; do not show success before the host confirms it.

### 3. .NET-capable host or WebAssembly integration

When a consumer actually runs the FSM_UserIO .NET contracts, use the published package only for the API surface it contains. The published Alpha 1 baseline is SemanticIntent-only; the expanded contracts currently live on the development source. Do not write code against development-only types while claiming package-mode compatibility.

A browser-only static page does not automatically load a .NET project reference. A consumer needs an explicit runtime/bridge (for example, a supported WebAssembly host) and must test that integration independently. Keep browser event acquisition in the browser adapter and application authority in the host.

## AI assistant integration

A Pages experience may offer an AI assistant as another participant, but keep its proposal distinct from the visitor's input and from host authorization.

1. The visitor enters a request through a page-owned text, voice, or accessible control.
2. The page represents that as a source observation/expression and a consumer-defined semantic intent such as workshop.assistant.request.
3. A trusted host validates the request and calls the configured assistant service using server-held credentials.
4. The assistant response is returned as a proposal or informational result, not an automatically authorized command.
5. The visitor can accept, reject, edit, or ask for clarification.
6. The host independently authorizes and executes any resulting domain action, then returns explicit feedback.

Never place an OpenAI API key or other secret in JavaScript, HTML, a Pages repository, build artifacts, or browser storage. Do not imply that FSM_UserIO itself provides a model connection. If an experience is a local mock, label it as a mock.

## Consumer mapping contract

Choose application-owned intent names and payload schemas. For first-person navigation, the existing sample uses:

| Meaning | Intent | Source examples |
|---|---|---|
| Move | workshop.navigation.move | keyboard, touch joystick |
| Look | workshop.navigation.look | relative pointer motion |

Movement and look are separate channels. A source adapter describes what happened; the consumer host validates the payload and applies it to its own authoritative player/camera state. The simulation receives an explicit observer snapshot from that host.

See the [First-person semantic navigation host sample](../samples/FirstPersonInteractionHostSample/README.md) for the compile-verified .NET consumer example. Its JSON payload is a sample-owned schema, not a universal UserIO protocol.

## VR consumer: MyVR

[MyVR](https://github.com/TrentBest/TheSingularityWorkshop.MyVR) is a direct VR-host consumer candidate. Its [VR semantic-input work item](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/issues/6) is the coordination point; the cross-platform first-person movement/look proof is tracked in [FSM_UserIO #15](https://github.com/TrentBest/FSM_UserIO/issues/15).

Keep the integration split explicit:

- MyVR owns OpenXR/Android/headset/controller/hand acquisition, device lifecycle, coordinate-frame conversion, tracking confidence/loss, and VR presentation.
- FSM_UserIO owns the platform-neutral semantic interaction envelope. It must not acquire headset poses, poll controllers, own a camera, or reference MyVR.
- MyVR maps a supported device observation to an application-owned semantic action only when the action has a real consumer meaning. For example, a deliberate controller select/confirm gesture may map to a consumer-owned selection intent; movement and look remain distinct channels.
- MyVR's timestamped, named-frame spatial pose observations remain MyVR-owned device context. A raw pose is not automatically a domain intent, and a tracking-loss observation must not become a successful action.
- The Experience/host validates, authorizes, and applies the intent, then returns an explicit outcome. Capability declaration and recognized intent are not permission.

The current MyVR core has a portable spatial-pose observation contract and deterministic tests, while live native controller/hand acquisition and semantic mapping remain unimplemented. Its current core project has no FSM_UserIO reference. Do not add a package reference until the exact-commit dependency-policy gate in [CiAi #21](https://github.com/TrentBest/TheSingularityWorkshop.CiAi/issues/21) is implemented and passes with explicit approval. Until then, MyVR can develop and test a host-side adapter seam without adding the dependency.

## Pages deployment checklist

- [ ] The page explains the repository's domain in its own vocabulary and gives the visitor a meaningful first interaction.
- [ ] Keyboard, pointer, touch, and accessibility paths are independently usable where supported.
- [ ] Source adapters are separate from semantic intent mapping.
- [ ] Movement, look, selection, speech, and assistant proposals are not conflated into one generic event.
- [ ] Pointer/touch cancellation, focus loss, visibility loss, and source loss clear held state.
- [ ] Invalid, non-finite, stale, oversized, or unsupported values fail closed.
- [ ] A local teaching model is labelled as such; production host integration is evidenced separately.
- [ ] Assistant proposals require explicit visitor acceptance before any consequential action.
- [ ] No secret or privileged credential is shipped to the browser.
- [ ] The host owns validation, authorization, domain mutation, and execution.
- [ ] The Pages build validates required assets, routes, accessibility affordances, and local scripts.
- [ ] Device/browser acceptance is recorded separately from source-level CI checks.

## Workshop ownership

FSM_UserIO owns the semantic interaction contracts. The page-owning repository owns its visitor journey and source adapters. GUI owns reusable presentation/control surfaces where a shared UI dependency is warranted. StoryBuilder coordinates the narrative, scene progression, and memorable visitor experience. The consuming host owns domain policy, authorization, and execution. Renderer/Visualize and Physics retain their respective rendering and physical simulation responsibilities.

Do not add a dependency on FSM_UserIO just to wrap commands that are already semantic and correctly owned by another domain. Adopt it when the consumer has a real source-to-semantic-interaction boundary to represent.

## Evidence and release truth

A successful Pages build proves that a static site artifact was built and its configured checks passed. It does not prove physical-device compatibility, production AI connectivity, .NET runtime integration, or application authorization.

The published NuGet package remains 0.1.0-alpha.1. Pages work, development-source samples, and successful CI do not authorize package publication or promotion of master.

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop avatar" width="200" /></p>
