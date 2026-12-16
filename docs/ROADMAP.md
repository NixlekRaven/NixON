# NixON Roadmap

This roadmap describes intended work, not completed functionality. Every published release must use the next sequential version number.

## Product experience standard

NixON should feel like a premium, original desktop command center. The intended visual language is deep graphite, electric-violet light, crisp typography, layered surfaces, a distinctive angular NixON identity, fluid transitions, expressive but purposeful motion graphics, and refined micro-interactions. The interface should be cohesive across every module, not a collection of unrelated screens.

Every function, setting, status, and option should provide the useful context available: what it does, why it exists, what data it reads or changes, its source and freshness, required permissions or dependencies, expected results, limitations, and potential risks. Actions should explain their effect before execution and report the actual result afterward. Unavailable data must be labelled unavailable, never guessed.

Motion should be meaningful, performant, and accessible. Respect Windows reduced-motion preferences where practical; provide a calm mode in settings when animation controls are introduced. Never let decorative effects obscure information or delay essential actions.

## v0.1.0 — First feature milestone
- Three-second animated brand intro and opening sequence
- Compact hover-expanding left navigation rail with version at the bottom
- Complete cohesive redesign of dashboard, buttons, panels, page surfaces, and interactions
- Motion-design system for page transitions, hover feedback, and state changes
- Application shell, navigation, and command-deck layout\n- Read-only local snapshots across the core module set\n- Windows system inventory, network adapters, storage, process list, and installed-app registry view\n- Explicit data-source, permission, and safety disclosures on module pages\n- Contextual hand-off to relevant Windows utilities
- Distinctive NixON Windows executable and installer identity
- Branded installer, Start Menu shortcuts, and tested uninstall path
- Dashboard and basic system snapshot
- Smooth interaction states and a scalable motion-design foundation
- Settings, diagnostics, and application lifecycle
- CI build validation, installer smoke tests, and uninstall verification

## Follow-up feature tracks
1. System information and hardware telemetry
2. Network diagnostics and security integrations
3. File management and storage analysis
4. Universal launcher and game library
5. Application and startup management
6. Local utility toolbox
7. Accessibility, localization, and performance
8. Rich module-specific visualizations, guided workflows, and contextual help

## Release policy
- First release: v0.0.1
- Increment the patch number sequentially: v0.0.2, v0.0.3, ...
- After v0.0.99, continue with v0.1.0.
- Do not skip published version numbers or reuse tags.
- A GitHub Release and Git tag are created only after the corresponding build and checks have passed.
