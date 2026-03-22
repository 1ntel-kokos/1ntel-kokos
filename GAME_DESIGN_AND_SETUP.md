# NullSector: Underground Desktop (Unity PC)

This repository now includes a **fully playable Unity C# gameplay framework** for a desktop-style hacker simulator with story branching, suspicion management, economy, upgrades, mini-games, cheats, achievements, save/load, and endless mode.

## Unity setup (5-10 min)
1. Create a new Unity 2022+ URP or Built-In 2D project.
2. Copy `Assets/Scripts/HackerSim` into your project's `Assets/Scripts/` folder.
3. Install TextMeshPro (Window → TextMeshPro → Import TMP Essentials).
4. Create a scene `MainDesktop.unity` with:
   - `HackerGameManager` on an empty object.
   - `DesktopUIController` on Canvas root.
   - UI labels/sliders/buttons bound to controller fields and button callbacks.
5. Map app buttons to controller methods (`OnUseChattr`, `OnUseFindIt`, etc.).
6. Add toggles for cheats and story choices (kingpin/whistleblower/lay low).
7. Press Play.

## Included systems
- **14-day story loop** (06:00–21:00 active window), with alarm wake/snooze and boot inbox events.
- **Desktop app simulation**: Email, Hacking Terminal, Chattr, InstaPic, QuickTok, FindIt, FacePage, music, security tools, fun apps, shop upgrades.
- **Suspicion core meter** (0–100), influenced by missions, behavior, social presence, and security habits.
- **Police AI escalation**:
  - Days 1–4: Passive
  - Days 5–9: Tracking
  - Days 10–14: Aggressive
- **Mission framework** with risk/reward and multi-step mini-game checks.
- **Economy + upgrades** with anti-greed consequences (rapid money/spending can raise suspicion).
- **Story choices** enabling kingpin, whistleblower, lay-low, and betrayal arcs.
- **Endings**:
  - Good: Clean Escape, Ghost
  - Neutral: Burnout, Small Fish, Double Life
  - Bad: Arrested, Tracked Down, Betrayed, Digital Trace
  - Secret: Kingpin, Whistleblower, Paranoia
- **Achievements** (standard + hidden), automatically disabled while cheats are enabled.
- **Cheat mode banner**: `CHEAT MODE ENABLED - Achievements Disabled`.
- **Save/load JSON** via `Application.persistentDataPath`.
- **Endless mode** unlock path: launch `StartNewGame(true)` from UI after first completion.

## Gameplay balancing notes
- Overusing social apps is suspicious; zero social activity also increases suspicion.
- Music lowers stress (better hack performance indirectly) and softly lowers suspicion.
- Security tools (VPN/log cleaner) are essential to avoid Digital Trace and high police pressure.
- Failing risky missions can trigger `majorMistakeTriggered`, leading to Tracked Down ending.

## Visual style guidance
- Use a dark desktop aesthetic with app icons and fake social feed panels.
- Add brief alarm and boot animations before desktop interactions.
- Keep transitions smooth (crossfade/slide) to match “hacker workstation” fantasy.

## Optional extension ideas
- Add interactive terminal typing mini-game UI per mission stage.
- Add animated social feed cards and fake comments to deepen immersion.
- Expand mission definitions with chain prerequisites and unique evidence trails.
- Add localization and mod support via JSON mission packs.
